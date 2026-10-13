using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Board;
using Purintify_Backend.Api.Services.Extension;
using Purintify_Backend.Api.Services.Projects;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ProjectsController(PurintifyContext dbContext, IBoardService boards) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var userId = User.GetUserId();

            var projects = await dbContext.projects.AsNoTracking()
                .Include(p => p.Boards)
                .Where(p => dbContext.projectMembers.Any(m => m.ProjectId == p.Id && m.UserId == userId))
                .Select(p => new ProjectDto(
                    p.Id,
                    p.ProjectKey,
                    p.Name,
                    p.Boards.Select(b => new BoardSummaryDto(b.Id, b.Name)).ToList(),
                    dbContext.projectMembers
                    .Where(m => m.ProjectId == p.Id && m.UserId == userId)
                    .Select(m => m.Role)
                    .First()

                ))
                .ToListAsync();

            return Ok(projects);
        }

        [HttpGet("{projectId}")]
        public async Task<IActionResult> GetSpecificProject(int projectId, IProjectAccessService access) {
            if (await access.GetRoleAsync(projectId, User.GetUserId()) is null) return Forbid();

            var project = await dbContext.projects.AsNoTracking()
                .Where(p => p.Id == projectId)
                .Select(p => new ShowProjectDto(
                    p.Id,
                    p.ProjectKey,
                    p.Name,
                    p.Description,
                    p.ProjectType,
                    p.LeadId,
                    p.OwnerId,
                    p.CreatedAt
                )).FirstOrDefaultAsync();

            return project is null ? NotFound($"Project {projectId} not found.") : Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProjectDto newProject)
        {
            var project = new Project
            {
                ProjectKey = newProject.ProjectKey,
                Name = newProject.Name,
                Description = newProject.Description,
                ProjectType = newProject.ProjectType,
                LeadId = newProject.LeadId,
                OwnerId = User.GetUserId(),
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            dbContext.projects.Add(project);
            await dbContext.SaveChangesAsync();

            dbContext.projectMembers.Add(new ProjectMember
            {
                ProjectId = project.Id,
                UserId = User.GetUserId(),
                TeamId = null,
                Role = ProjectRole.Admin
            });
            await dbContext.SaveChangesAsync();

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
        public async Task<IActionResult> UpdateSpecificProject(int projectId, UpdateProjectDto updateProject)
        {
            var project = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);

            if (project is null)
            {
                return NotFound($"Project {projectId} is not exists in the database");
            }

            project.Name = updateProject.Name;
            project.Description = updateProject.Description;
            project.ProjectType = updateProject.ProjectType;
            project.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        // Maybe put something a safety net if deleted.
        [HttpDelete("{projectId}")]
        public async Task<IActionResult> DeleteSpecificProject(int projectId, IProjectAccessService access)
        {
            var role = await access.GetRoleAsync(projectId, User.GetUserId());
            if (role != ProjectRole.Admin)
            {
                return Forbid();
            }

            var project = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);

            if (project is null)
            {
                return NotFound($"Project {projectId} is not exists in the database");
            }

            dbContext.projects.Remove(project);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
