using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProjectController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> GetProjects(PurintifyContext dbContext)
        {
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

        [HttpGet("user")]
        public async Task<IActionResult> GetUsers(PurintifyContext dbContext)
        {
            var users = await dbContext.users.Select(u => new AllUsersDtos(
                u.Id,
                u.DisplayName,
                u.AvatarColor
            )).ToListAsync();

            return Ok(users);
        }

        [HttpGet("sprint")]
        public async Task<IActionResult> GetSprints(PurintifyContext dbContext)
        {
            var sprints = await dbContext.sprints.Select(s => new AllSprintDtos(
                s.Id,
                s.Name
            )).ToListAsync();

            return Ok(sprints);
        }

        [HttpGet("team")]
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
