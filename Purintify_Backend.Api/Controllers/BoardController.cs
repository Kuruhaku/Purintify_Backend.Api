using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Connections.Features;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Endpoints
{
    [ApiController]
    [Authorize]
    [Route("api/Projects/{projectId}/[Controller]")]
    public class BoardController : Controller
    {

        [HttpGet]
        public async Task<IActionResult> GetAllBoard(int projectId, PurintifyContext dbContext)
        {
            var board = await dbContext.boards.Where(b => b.ProjectId == projectId)
                .Select(b => new ShowBoardDto(
                    b.Id,
                    b.BoardType,
                    b.Name,
                    b.ProjectId,
                    b.CreatedAt
                )).ToListAsync();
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
                return Ok($"No active sprint for board {boardId}");
            }

            var issues = await dbContext.issues.Where(i => i.SprintId == activeSprint.Id)
                .Select(i => new IssueBoardDto(
                    i.Id,
                    i.IssueKey,
                    i.IssueType,
                    i.Title,
                    i.Status,
                    i.Priority,
                    i.AssigneeId,
                    i.Assignee != null ? i.Assignee.DisplayName : null,
                    i.Assignee != null ? i.Assignee.Initials : null,
                    i.Assignee != null ? i.Assignee.AvatarColor : null,
                    activeSprint.Name,
                    i.StoryPoints,
                    i.StartDate,
                    i.DueDate
                )).ToListAsync();

            return Ok(issues);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBoard(int projectId, CreateBoardDto newBoard, PurintifyContext dbContext)
        {
            var project = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
            {
                return NotFound($"Project {projectId} does not exists");
            }

            var board = new Boards
            {
                BoardType = newBoard.BoardType,
                Name = newBoard.Name,
                ProjectId = projectId,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            dbContext.boards.Add(board);
            await dbContext.SaveChangesAsync();

            var respose = new ShowBoardDto
            (
                board.Id,
                board.BoardType,
                board.Name,
                board.ProjectId,
                board.CreatedAt
            );

            return CreatedAtAction(nameof(GetSpecificBoard), new { projectId, boardId = board.Id }, respose);
        }

        [HttpPut("{boardId}")]
        public async Task<IActionResult> UpdateSpecificBoard(int projectId, int boardId, UpdateBoardDto updateBoard, PurintifyContext dbContext)
        {
            var project = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
            {
                return NotFound($"Project {projectId} does not exists");
            }

            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.ProjectId == projectId && b.Id == boardId);

            if (board == null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            board.Name = updateBoard.Name;
            board.BoardType = updateBoard.BoardType;

            await dbContext.SaveChangesAsync();
            return NoContent();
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
                .Select(i => new IssueDetailsDto(
                    i.Id,
                    i.IssueKey,
                    i.IssueType,
                    i.Title,
                    i.Description,
                    i.Status,
                    i.Priority,
                    i.Reporter != null ? i.Reporter.DisplayName : null,
                    i.ReporterId,
                    i.Assignee != null ? i.Assignee.DisplayName : null,
                    i.AssigneeId,
                    i.Team != null ? i.Team.Name : null,
                    i.Team != null ? i.Team.Id : null,
                    activeSprint.Name,
                    activeSprint.Id,
                    i.ParentId,
                    i.Parent != null ? i.Parent.IssueKey : null,
                    i.Parent != null ? i.Parent.Title : null,
                    i.Children.Select(s => new IssueSubTaskDto(
                        s.IssueKey,
                        s.Title,
                        s.Status,
                        s.Priority,
                        s.Assignee != null ? s.Assignee.DisplayName : null,
                        s.Assignee != null ? s.Assignee.Initials : null,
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

        [HttpPost("{boardId}")]
        public async Task<IActionResult> CreateIssue(int projectId, int boardId, CreateIssueDto newIssue, PurintifyContext dbContext)
        {
            var project = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);
            if (project == null)
            {
                return NotFound($"Project {projectId} not found.");
            }

            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.Id == boardId && b.ProjectId == projectId);
            if (board == null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var lastIssue = await dbContext.issues.Where(i => i.ProjectId == projectId).OrderByDescending(i => i.Id).FirstOrDefaultAsync();
            int nextNumber = 1;
            if (lastIssue != null)
            {
                var parts = lastIssue.IssueKey.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[1], out var lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }


            var issue = new Issue
            {
                ProjectId = projectId,
                IssueKey = $"{project.ProjectKey}-{nextNumber}",
                IssueType = newIssue.IssueType,
                ParentId = newIssue.ParentId,
                Title = newIssue.Title,
                Description = newIssue.Description,
                Status = newIssue.Status,
                Priority = newIssue.Priority,
                ReporterId = newIssue.ReporterId,
                AssigneeId = newIssue.AssigneeId,
                TeamId = newIssue.TeamId,
                StoryPoints = newIssue.StoryPoints,
                SprintId = newIssue.SprintId,
                StartDate = newIssue.StartDate,
                DueDate = newIssue.DueDate,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
            };

           dbContext.issues.Add(issue);
           await dbContext.SaveChangesAsync();

            var response = new ShowIssueDto(
                issue.Id,
                issue.IssueKey,
                issue.IssueType,
                issue.ParentId,
                issue.Title,
                issue.Description,
                issue.Status,
                issue.Priority,
                issue.ReporterId,
                issue.AssigneeId,
                issue.TeamId,
                issue.SprintId,
                issue.StoryPoints,
                issue.StartDate,
                issue.DueDate,
                issue.CreatedAt
            );

        return CreatedAtAction(nameof(GetSpecificIssue), new { projectId, boardId, issueId = issue.Id }, response);
        }

        [HttpPut("{boardId}/{issueId}")]
        public async Task<IActionResult> UpdateSpecificIssue(int projectId, int boardId, int issueId, UpdateIssueDto updateIssue, PurintifyContext dbContext)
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

            Console.WriteLine(updateIssue); 

            var issue = await dbContext.issues.FirstOrDefaultAsync(i => i.Id == issueId && i.ProjectId == projectId);

            if (issue == null)
            {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            if (updateIssue.ParentId.HasValue)
            {
                if (updateIssue.ParentId == issueId)
                    return BadRequest("An issue cannot be its own parent.");

                var parent = await dbContext.issues.FirstOrDefaultAsync(i => i.Id == updateIssue.ParentId);
                if (parent == null)
                    return BadRequest("Parent issue not found.");

                bool valid = updateIssue.IssueType switch
                {
                    IssueType.Epic => false,
                    IssueType.Story or IssueType.Task or IssueType.Bug => parent.IssueType == IssueType.Epic,
                    IssueType.Subtask => parent.IssueType is IssueType.Story or IssueType.Task or IssueType.Bug,
                    _ => false
                };

                if (!valid)
                    return BadRequest($"A {updateIssue.IssueType} cannot have a parent of type {parent.IssueType}.");
            }
            // Currently Having a problem when user set it from unassigned.

            issue.IssueType = updateIssue.IssueType;
            issue.ParentId = updateIssue.ParentId;
            issue.Title = updateIssue.Title;
            issue.Description = updateIssue.Description;
            issue.Status = updateIssue.Status;
            issue.Priority = updateIssue.Priority;
            issue.ReporterId = updateIssue.ReporterId;
            issue.AssigneeId = updateIssue.AssigneeId;
            issue.TeamId = updateIssue.TeamId;
            issue.SprintId = updateIssue.SprintId;
            issue.StoryPoints = updateIssue.StoryPoints;
            issue.StartDate = updateIssue.StartDate;
            issue.DueDate = updateIssue.DueDate;
            issue.UpdateAt = DateOnly.FromDateTime(DateTime.UtcNow);

            await dbContext.SaveChangesAsync();

            return NoContent();
        }

        // ParentId form populate and validation. 
        [HttpGet("{boardId}/issues")]
        public async Task<IActionResult> GetIssuesByType(int projectId, int boardId, [FromQuery] List<IssueType> types, PurintifyContext dbContext)
        {
            var issues = await dbContext.issues
                .Where(i => i.ProjectId == projectId && i.Sprint != null && i.Sprint.BoardId == boardId && i.Sprint.State == "active" && types.Contains(i.IssueType))
                .Select(i => new { i.Id, i.IssueKey, i.Title, i.IssueType })
                .ToListAsync();

            return Ok(issues);
        }

    }
}
