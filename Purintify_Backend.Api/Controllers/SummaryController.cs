using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Board;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Projects/{projectId}/[Controller]")]
    public class SummaryController(PurintifyContext dbContext, IBoardService boards) : ControllerBase
    {
        [HttpGet("{boardId}")]
        public async Task<IActionResult> GetSummary(int projectId, int boardId) {
            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.Id == boardId && b.ProjectId == projectId);

            if (await boards.GetBoardAsync(projectId, boardId) == null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            if (await boards.GetActiveSprint(boardId) is not { } sprint)
            {
                return NotFound($"No active sprint for board {boardId}");
            }

            var issues = await dbContext.issues.AsNoTracking().Where(i => i.SprintId == sprint.Id).Include(i => i.Assignee).ToListAsync();
            
            var total = issues.Count;

            string[] color = {"#378ADD", "#6FCF97", "#B48CE0", "#8B5CF6"};

            var priorityBreakdown = new List<PriorityDtos> {
                new("None", issues.Count(i => i.Priority == null))
            };

            priorityBreakdown.AddRange(Enum.GetValues<IssuePriority>()
                .Select(p => new PriorityDtos(p.ToString(), issues.Count(i => i.Priority == p))
            ));

            var statusOverview = issues.GroupBy(i => i.Status).Select((g, index) => new StatusDtos(
                g.Key.ToString(),
                total == 0 ? 0 : (int)Math.Round(g.Count() * 100.0 / total),
                color[index % color.Length]
            )).ToList();

            var workType = issues.GroupBy(i => i.IssueType).Select(g => new WorkTypeDtos(
                g.Key.ToString(),
                total == 0 ? 0 : (int)Math.Round(g.Count() * 100.0 / total)
             )).ToList();

            var teamWorkLoad = issues.Where(i => i.Assignee != null).GroupBy(i => i.Assignee!.DisplayName)
                .Select(g => new TeamPercentageDtos(
                    g.Key,
                    g.First().Assignee.Initials,
                    total == 0 ? 0 : (int)Math.Round(g.Count() * 100.0 / total),
                    g.First().Assignee?.AvatarColor
                )).ToList();

            var summary = new ProjectSummaryDtos(priorityBreakdown, statusOverview, workType, teamWorkLoad);
            return Ok(summary);
        }

        //https://localhost:7043/api/Projects/1/Summary/1/issue/priority?value=High
        [HttpGet("{boardId}/issue/{filterType}")]
        public async Task<IActionResult> GetIssueSummary(int projectId, int boardId, string filterType, [FromQuery] string value)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            if (await boards.GetActiveSprint(boardId) is not { } sprint)
            {
                return NotFound($"No active sprint for board {boardId}");
            }

            var query = dbContext.issues.Where(i => i.SprintId == sprint.Id).Include(i => i.Assignee).Include(i => i.Reporter).AsQueryable();

            query = filterType.ToLower() switch
            {
                "priority" => value == "None"
                    ? query.Where(i => i.Priority == null)
                    : query.Where(i => i.Priority.HasValue && i.Priority.Value.ToString() == value),

                "type" => query.Where(i => i.IssueType.ToString() == value),

                "assignee" => value == "Unassigned"
                    ? query.Where(i => i.Assignee == null)
                    : query.Where(i => i.Assignee != null && i.Assignee.DisplayName == value),

                _ => query.Where(i => false)
            };

            var issues = await query.ToListAsync();

            var result = issues.Select(i => new IssueSpecificDto(
                i.Id, 
                i.IssueKey,
                i.Title,
                i.Priority,
                i.Status,
                i.IssueType,
                i.ReporterId,
                i.Reporter != null ? i.Reporter.DisplayName : null,
                i.Reporter != null ? i.Reporter.Initials : null,
                i.Reporter != null ? i.Reporter.AvatarColor : null,
                i.AssigneeId,
                i.Assignee != null ? i.Assignee.DisplayName : null,
                i.Assignee != null ? i.Assignee.Initials : null,
                i.Assignee != null ? i.Assignee.AvatarColor : null,
                i.StartDate,
                i.DueDate,
                i.ResolvedAt
            ));

            return Ok(result);

        }
    }
}
