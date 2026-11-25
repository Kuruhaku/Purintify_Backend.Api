using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Common;
using Purintify_Backend.Api.Services.Extension;
using Purintify_Backend.Api.Services.Projects;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ProjectsController(PurintifyContext dbContext, IProjectQueries queries) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProjects([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            var (p, size) = Paging.Normalize(page, pageSize);
            var result = await queries.GetUserProjectsAsync(User.GetUserId(), p, size);

            Response.Headers["X-Total-Count"] = result.Total.ToString();
            return Ok(result.Items);
        }

        [HttpGet("{projectId}")]
        [RequireProjectRole(ProjectRole.Viewer)]
        public async Task<IActionResult> GetSpecificProject(int projectId)
        {
            var project = await queries.GetProjectAsync(projectId);
            return project is null ? NotFound($"Project {projectId} not found.") : Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProjectDto newProject)
        {
            if (await dbContext.projects.AnyAsync(p => p.ProjectKey == newProject.ProjectKey))
                return Conflict("Project key is already in use.");

            var userId = User.GetUserId();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var project = new Project
            {
                ProjectKey = newProject.ProjectKey,
                Name = newProject.Name,
                Description = newProject.Description,
                ProjectType = newProject.ProjectType,
                LeadId = newProject.LeadId,
                OwnerId = userId,
                CreatedAt = today,
                Members = { new ProjectMember { UserId = userId, TeamId = null, Role = ProjectRole.Admin, JoinedAt = today } }
            };

            try
            {
                dbContext.projects.Add(project);
                await dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict("Project could not be created. The key may already be in use.");
            }

            await queries.InvalidateProjectListsAsync();

            var response = new ShowProjectDto(
                project.Id, 
                project.ProjectKey, 
                project.Name, 
                project.Description,
                project.ProjectType, 
                project.LeadId, 
                project.OwnerId, 
                project.CreatedAt
            );

            return CreatedAtAction(nameof(GetSpecificProject), new { projectId = project.Id }, response);
        }

        [HttpPut("{projectId}")]
        [RequireProjectRole(ProjectRole.Admin)]
        public async Task<IActionResult> UpdateSpecificProject(int projectId, UpdateProjectDto updateProject)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var rows = await dbContext.projects
                .Where(p => p.Id == projectId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.Name, updateProject.Name)
                    .SetProperty(p => p.Description, updateProject.Description)
                    .SetProperty(p => p.ProjectType, updateProject.ProjectType)
                    .SetProperty(p => p.UpdatedAt, today));

            if (rows == 0) return NotFound($"Project {projectId} does not exist.");

            await queries.InvalidateProjectAsync(projectId);
            await queries.InvalidateProjectListsAsync();
            return NoContent();
        }

        // Maybe put something a safety net if deleted.
        [HttpDelete("{projectId}")]
        [RequireProjectRole(ProjectRole.Admin)]
        public async Task<IActionResult> DeleteSpecificProject(int projectId)
        {
            var rows = await dbContext.projects.Where(p => p.Id == projectId).ExecuteDeleteAsync();
            if (rows == 0) return NotFound($"Project {projectId} does not exist.");

            await queries.InvalidateProjectAsync(projectId);
            await queries.InvalidateProjectListsAsync();
            return NoContent();
        }
    }
}
