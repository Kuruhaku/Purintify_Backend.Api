using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using System.Net.NetworkInformation;

namespace Purintify_Backend.Api.Endpoints
{
    [ApiController]
    [Route("api/Projects/{projectId}/[Controller]")]
    public class BoardController : Controller 
    {

        [HttpGet]
        public async Task<IActionResult> GetAllBoard(int projectId, PurintifyContext dbContext)
        {
            var board = await dbContext.boards.Where(b => b.ProjectId == projectId).ToListAsync();
            return Ok(board);
        }


        [HttpGet("{boardId}")]
        public async Task<IActionResult> GetSpecificBoard(int projectId, int boardId, PurintifyContext dbContext)
        {
            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.Id == boardId && b.ProjectId == projectId);

            if (board == null) { 
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var activeSprint = await dbContext.sprints.Where(s => s.BoardId == boardId && s.State == "active").FirstOrDefaultAsync();

            if (activeSprint == null) {
                return NotFound($"No active sprint for board {boardId}");
            }

            var issues = await dbContext.issues.Where(i => i.SprintId == activeSprint.Id)
                .Select(i => new IssueBoardDtos(
                    i.Id,
                    i.IssueKey,
                    i.IssueType,
                    i.Title,
                    i.Status,
                    i.Priority,
                    i.Assignee != null ? i.Assignee.DisplayName : null, 
                    i.Assignee != null ? i.Assignee.AvatarColor : null,
                    activeSprint.Name,
                    i.StoryPoints,
                    i.StartDate,
                    i.DueDate
                )).ToListAsync();

            return Ok(issues);
        }

        [HttpGet("{boardId}/{issueId}")]
        public async Task<IActionResult> GetSpecificIssue(int projectId, int boardId, int issueId, PurintifyContext dbContext)
        {
            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.Id == boardId && b.ProjectId == projectId);

            if (board == null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var activeSprint = await dbContext.sprints.Where(s => s.BoardId == boardId && s.State == "active").FirstOrDefaultAsync();

            if (activeSprint == null)
            {
                return NotFound($"No active sprint for board {boardId}");
            }

            var issue = await dbContext.issues.Where(i => i.SprintId == activeSprint.Id && i.Id == issueId)
                .Select(i => new IssueTaskDtos(
                    i.Id,
                    i.IssueKey,
                    i.IssueType,
                    i.Title,
                    i.Description,
                    i.Status,
                    i.Priority,
                    i.Reporter != null ? i.Reporter.DisplayName : null,
                    i.Assignee != null ? i.Assignee.DisplayName : null,
                    i.Team != null ? i.Team.Name : null,
                    activeSprint.Name,
                    i.Children.Select(s => new IssueSubTaskDtos(
                        s.IssueKey,
                        s.Title,
                        s.Status,
                        s.Priority,
                        s.Assignee != null ? s.Assignee.DisplayName : null,
                        s.Assignee != null ? s.Assignee.AvatarColor : null
                        )).ToList(),
                    i.StoryPoints,
                    i.StartDate,
                    i.DueDate
                )).FirstOrDefaultAsync();

            if (issue == null)
            {
                return NotFound($"Issue {issueId} not found in board {boardId}.");
            }

            return Ok(issue);
        }
    }
}
