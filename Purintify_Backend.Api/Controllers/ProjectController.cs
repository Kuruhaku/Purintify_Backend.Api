using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Board;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ProjectController(PurintifyContext dbContext, IBoardService boards) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            // I think it need to check if the user is the owner or part of the project
            var projects = await dbContext.projects.AsNoTracking()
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
        public async Task<IActionResult> GetSpecificProject(int projectId) {
            var project = await dbContext.projects.AsNoTracking().Where(p => p.Id == projectId)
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
            var OwnerId = int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

            var project = new Project
            {
                ProjectKey = newProject.ProjectKey,
                Name = newProject.Name,
                Description = newProject.Description,
                ProjectType = newProject.ProjectType,
                LeadId = newProject.LeadId,
                OwnerId = OwnerId,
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
        public async Task<IActionResult> UpdateSpecificProject(int projectId, UpdateProjectDto updateProject)
        {
            var project = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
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


        [HttpGet("User")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await dbContext.users.AsNoTracking()
            .Select(u => new AllUsersDtos(
                u.Id,
                u.DisplayName,
                u.AvatarColor
            )).ToListAsync();

            return users is null ? NotFound("No users present in the database") : Ok(users);
        }

        [HttpGet("{projectId}/Board/{boardId}/Sprint")]
        public async Task<IActionResult> GetSprints(int projectId, int boardId)
        {
            if (await boards.GetBoardAsync(projectId, boardId) == null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprints = await dbContext.sprints.AsNoTracking()
               .Where(s => s.BoardId == boardId)
               .Select(s => new AllSprintDtos(
                   s.Id,
                   s.Name
               )).ToListAsync();

            return Ok(sprints);
        }

        [HttpGet("Team")]
        public async Task<IActionResult> GetTeams(PurintifyContext dbContext)
        {
            var teams = await dbContext.teams.AsNoTracking()
            .Select(t => new AllTeamDtos(
                t.Id,
                t.Name
            )).ToListAsync();

            return Ok(teams);
        }
    }
}
