using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[Controller]")]
    public class ProjectController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> GetProjects(PurintifyContext dbContext)
        {
            // I think it need to check if the user is the owner or part of the project
            var projects = await dbContext.projects.Include(p => p.Boards)
                .Select(p => new ProjectDtos(
                    p.Id,
                    p.ProjectKey,
                    p.Name,
                    p.Boards.Select(b => new BoardSummaryDtos(b.Id, b.Name)).ToList()
                ))
                .ToListAsync();
            return Ok(projects);
        }

        [HttpGet("{projectId}")]
        public async Task<IActionResult> GetSpecificProject(int projectId, PurintifyContext dbContext) {
            var isProject = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);

            if (isProject == null)
            {
                return NotFound($"Project {projectId} is not exists in the database");
            }

            var project = await dbContext.projects.Where(p => p.Id == projectId).Select(p => new ShowProjectDto(
                p.Id, 
                p.ProjectKey, 
                p.Name, 
                p.Description, 
                p.ProjectType, 
                p.LeadId, 
                p.OwnerId, 
                p.CreatedAt
            )).FirstOrDefaultAsync();

            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProjectDto newProject, PurintifyContext dbContext)
        {
            var project = new Project
            {
                ProjectKey = newProject.ProjectKey,
                Name = newProject.Name,
                Description = newProject.Description,
                ProjectType = newProject.ProjectType,
                LeadId = newProject.LeadId,
                OwnerId = newProject.OwnerId,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            dbContext.projects.Add(project);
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
        public async Task<IActionResult> UpdateSpecificProject(int projectId, UpdateProjectDto updateProject, PurintifyContext dbContext)
        {
            var isProject = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);

            if (isProject == null)
            {
                return NotFound($"Project {projectId} is not exists in the database");
            }

            isProject.Name = updateProject.Name;
            isProject.Description = updateProject.Description;
            isProject.ProjectType = updateProject.ProjectType;
            isProject.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

            await dbContext.SaveChangesAsync();

            return NoContent();
        }


        [HttpGet("User")]
        public async Task<IActionResult> GetUsers(PurintifyContext dbContext)
        {
            var users = await dbContext.users.Select(u => new AllUsersDtos(
                u.Id,
                u.DisplayName,
                u.AvatarColor
            )).ToListAsync();

            return Ok(users);
        }

        [HttpGet("{projectId}/Board/{boardId}/Sprint")]
        public async Task<IActionResult> GetSprints(int projectId, int boardId, PurintifyContext dbContext)
        {
            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.Id == boardId && b.ProjectId == projectId);
            if (board == null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprints = await dbContext.sprints.Where(s => s.BoardId == boardId).Select(s => new AllSprintDtos(
                s.Id,
                s.Name
            )).ToListAsync();

            return Ok(sprints);
        }

        [HttpGet("Team")]
        public async Task<IActionResult> GetTeams(PurintifyContext dbContext)
        {
            var teams = await dbContext.teams.Select(s => new AllSprintDtos(
                s.Id,
                s.Name
            )).ToListAsync();

            return Ok(teams);
        }
    }
}
