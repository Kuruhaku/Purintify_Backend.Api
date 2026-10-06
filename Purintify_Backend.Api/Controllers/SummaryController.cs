using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Board;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/projects/{projectId}/boards/{boardId}/[controller]")]
    public class SummaryController(PurintifyContext dbContext, IBoardService boards) : ControllerBase
    {
        private static readonly Dictionary<string, string> StatusColors = new()
        {
            ["ToDo"] = "#378ADD",
            ["InProgress"] = "#6FCF97",
            ["Done"] = "#B48CE0",
            ["InReview"] = "8B5CF6"
        };
        private const string defaultColor = "#8B5CF6";

        [HttpGet]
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

            var issues = dbContext.issues.AsNoTracking().Where(i => i.SprintId == sprint.Id);

            var total = await issues.CountAsync();

            int Pct(int count) => total == 0 ? 0 : (int)Math.Round(count * 100.0 / total);

            var priorityGroups = await issues
                .GroupBy(i => i.Priority)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync();

            var noPriorityCount = priorityGroups.FirstOrDefault(x => x.Key is null)?.Count ?? 0;

            var priorityCounts = priorityGroups
                .Where(x => x.Key is not null)
                .ToDictionary(x => x.Key!.Value, x => x.Count);

            var priorityBreakdown = new List<PriorityDto> { new("None", noPriorityCount) };

            priorityBreakdown.AddRange(Enum.GetValues<IssuePriority>()
                .Select(p => new PriorityDto(p.ToString(), priorityCounts.GetValueOrDefault(p))));

            var statusOverview = (await issues
                .GroupBy(i => i.Status)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync())
                .Select(x => new StatusDto(
                    x.Key.ToString(), Pct(x.Count),
                    StatusColors.GetValueOrDefault(x.Key.ToString(), defaultColor)))
                .ToList();

            var workType = (await issues
               .GroupBy(i => i.IssueType)
               .Select(g => new { g.Key, Count = g.Count() })
               .ToListAsync())
               .Select(x => new WorkTypeDto(x.Key.ToString(), Pct(x.Count)))
               .ToList();

            var workLoad = await issues
                .Where(i => i.AssigneeId != null)
                .GroupBy(i => i.AssigneeId!.Value)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToListAsync();

            var userIds = workLoad.Select(w => w.UserId).ToList();
            var users = await dbContext.users.AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            var teamWorkload = workLoad.Where(w => users.ContainsKey(w.UserId))
                .Select(w =>
                {
                    var u = users[w.UserId];
                    return new TeamPercentageDto(u.DisplayName, u.Initials, Pct(w.Count), u.AvatarColor);
                })
                .ToList();

            var summary = new ProjectSummaryDto(priorityBreakdown, statusOverview, workType, teamWorkload);
            return Ok(summary);
        }

        //https://localhost:7043/api/Projects/1/Summary/1/issue/priority?value=High
        [HttpGet("issues/{filterType}")]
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

            var query = dbContext.issues.AsNoTracking().Where(i => i.SprintId == sprint.Id);

            switch (filterType.ToLowerInvariant())
            {
                case "priority" when value == "None":
                    query = query.Where(i => i.Priority == null);
                    break;

                case "priority":
                    if (!TryParseEnum<IssuePriority>(value, out var priority))
                        return BadRequest($"Unknown priority '{value}'.");
                    query = query.Where(i => i.Priority == priority);
                    break;

                case "type":
                    if (!TryParseEnum<IssueType>(value, out var type))
                        return BadRequest($"Unknown issue type '{value}'.");
                    query = query.Where(i => i.IssueType == type);
                    break;

                case "assignee" when value == "Unassigned":
                    query = query.Where(i => i.AssigneeId == null);
                    break;

                case "assignee":
                    query = query.Where(i => i.Assignee != null && i.Assignee.DisplayName == value);
                    break;

                default:
                    return BadRequest($"Unknown filter '{filterType}'. Use priority, type or assignee.");
            }

            var result = await query
                .Select(i => new IssueSpecificDto(
                    i.Id,
                    i.IssueKey,
                    i.Title,
                    i.Priority,
                    i.Status,
                    i.IssueType,
                    i.ReporterId,
                    i.Reporter!.DisplayName,
                    i.Reporter!.Initials,
                    i.Reporter!.AvatarColor,
                    i.AssigneeId,
                    i.Assignee!.DisplayName,
                    i.Assignee!.Initials,
                    i.Assignee!.AvatarColor,
                    i.StartDate,
                    i.DueDate,
                    i.ResolvedAt
                )).ToListAsync();

            return Ok(result);

        }

        private static bool TryParseEnum<T>(string value, out T result) where T : struct, Enum =>
            Enum.TryParse(value, ignoreCase: true, out result) && Enum.IsDefined(result);
    }
}
