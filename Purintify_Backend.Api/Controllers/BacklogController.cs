using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Route("api/Projects/{ProjectId}/[Controller]")]
    public class BacklogController : Controller
    {
        [HttpGet("{boardId}")]
        public async Task<IActionResult> GetBoard(int projectId, int boardId, PurintifyContext dbContext) {
            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.Id == boardId && b.ProjectId == projectId);

            if (board == null) {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprint = await dbContext.sprints.Where(s => s.BoardId == boardId)
                .Include(s => s.Issues).ThenInclude(i => i.Reporter)
                .Include(s => s.Issues).ThenInclude(i => i.Assignee)
                .Include(s => s.Issues).ThenInclude(i => i.Team)
                .AsSplitQuery()
                .ToListAsync();

            var allSprint = sprint.Select(s => new BacklogDtos(
                s.Id,
                s.Name,
                s.State,
                s.Issues.Select(i => new BackIssuesDtos(
                    i.IssueKey,
                    i.IssueType,
                    i.Title,
                    i.Status,
                    i.Priority,
                    i.Reporter != null ? i.Reporter.DisplayName : null,
                    i.Assignee != null ? i.Assignee.DisplayName : null,
                    i.Assignee != null ? i.Assignee.AvatarColor : null,
                    i.Team != null ? i.Team.Name : null,
                    s.Name,
                    i.StoryPoints,
                    i.StartDate,
                    i.DueDate
                )).ToList(),
                s.StartDate,
                s.EndDate
             )).ToList();


            return Ok(allSprint);
        }
    }
}
