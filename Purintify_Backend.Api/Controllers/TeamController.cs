using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[Controller]")]
    public class TeamController(PurintifyContext dbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetTeam()
        {
            var teams = await dbContext.teams.AsNoTracking()
                .Select(t => new TeamSummaryDto(
                    t.Id,
                    t.Name
                )).ToListAsync();

            return Ok(teams);
        }

        
    }
}
