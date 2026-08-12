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
    }
}
