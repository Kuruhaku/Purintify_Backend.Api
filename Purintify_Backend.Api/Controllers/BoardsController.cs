using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Board;
using Purintify_Backend.Api.Services.Issues;
namespace Purintify_Backend.Api.Endpoints
{
    [ApiController]
    [Authorize]
    [Route("api/projects/{projectId}/[Controller]")]
    public class BoardsController(PurintifyContext dbContext, IBoardService boards) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllBoard(int projectId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = dbContext.boards.AsNoTracking().Where(b => b.ProjectId == projectId);
            var total = await query.CountAsync();
            var result = await query
                .OrderBy(b => b.Id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(b => new ShowBoardDto(b.Id, b.BoardType, b.Name, b.ProjectId, b.CreatedAt))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = total.ToString();
            return Ok(result);
        }


        [HttpGet("{boardId}")]
        public async Task<IActionResult> GetSpecificBoard(int projectId, int boardId)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId))
                return NotFound($"Board {boardId} not found in project {projectId}.");

            if (await boards.GetActiveSprintAsync(boardId) is not { } sprint)
                return Ok(Array.Empty<IssueBoardDto>());

            return Ok(await boards.GetBoardIssuesAsync(boardId, sprint));
        }

        [HttpPost]
        public async Task<IActionResult> CreateBoard(int projectId, CreateBoardDto newBoard)
        {
            if (!await dbContext.projects.AnyAsync(p => p.Id == projectId))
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
        public async Task<IActionResult> UpdateSpecificBoard(int projectId, int boardId, UpdateBoardDto updateBoard)
        {
            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.ProjectId == projectId && b.Id == boardId);
            if (board is null) return NotFound($"Board {boardId} not found in project {projectId}.");

            board.Name = updateBoard.Name;
            board.BoardType = updateBoard.BoardType;
            await dbContext.SaveChangesAsync();
            await boards.InvalidateBoardAsync(boardId);
            return NoContent();
        }

        [HttpDelete("{boardId}")]
        public async Task<IActionResult> DeleteSpecificBoard(int projectId, int boardId)
        {
            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.ProjectId == projectId && b.Id == boardId);
            if (board is null) return NotFound($"Board {boardId} not found in project {projectId}.");

            dbContext.boards.Remove(board);
            await dbContext.SaveChangesAsync();
            await boards.InvalidateBoardAsync(boardId);
            return NoContent();
        }

        // ISSUE
        [HttpGet("{boardId}/issues/{issueId}")]
        public async Task<IActionResult> GetSpecificIssue(int projectId, int boardId, int issueId)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }
            
            var issue = await dbContext.issues
                .AsNoTracking()
                .Where(i => i.Id == issueId && i.ProjectId == projectId)
                .Select(i => new IssueDetailsDto(
                    i.Id,
                    i.IssueKey,
                    i.IssueType,
                    i.Title,
                    i.Description,
                    i.Status,
                    i.Priority,
                    i.Reporter!.DisplayName,
                    i.ReporterId,
                    i.Assignee!.DisplayName,
                    i.AssigneeId,
                    i.Team!.Name,
                    i.Team!.Id,
                    i.Sprint != null ? i.Sprint.Name : "Backlog",
                    i.Sprint.Id,
                    i.ParentId,
                    i.Parent!.IssueKey,
                    i.Parent!.Title,
                    i.Children.Select(s => new IssueSubTaskDto(
                        s.Id,
                        s.IssueKey,
                        s.Title,
                        s.Status,
                        s.Priority,
                        s.Assignee!.DisplayName,
                        s.Assignee!.Initials,
                        s.Assignee!.AvatarColor 
                        )).ToList(),
                    i.StoryPoints,
                    i.StartDate,
                    i.DueDate
                )).FirstOrDefaultAsync();


            return issue is null ? NotFound($"Issue {issueId} not found in board {boardId}.") : Ok(issue);
        }

        // ParentId form populate and validation. 
        [HttpGet("{boardId}/issues")]
        public async Task<IActionResult> GetIssuesByType(int projectId, int boardId, [FromQuery] List<IssueType> types)
        {
            if (await boards.GetActiveSprintAsync(boardId) is not { } sprint) return Ok(Array.Empty<IssueBoardDto>());

            var issues = await dbContext.issues
                .AsNoTracking()
                .Where(i => i.ProjectId == projectId && i.SprintId == sprint.Id && types.Contains(i.IssueType))
                .OrderBy(i => i.Id)
                .Take(200)
                .Select(i => new { i.Id, i.IssueKey, i.Title, i.IssueType, i.SprintId })
                .ToListAsync();

            return Ok(issues);
        }

        [HttpPost("{boardId}/issues")]
        public async Task<IActionResult> CreateIssue(int projectId, int boardId, CreateIssueDto newIssue)
        {
            var project = await dbContext.projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == projectId);
            if (project is null) return NotFound($"Project {projectId} not found.");

            if (!await boards.BoardExistsAsync(projectId, boardId))
                return NotFound($"Board {boardId} not found in project {projectId}.");

            if (await ValidateIssueAsync(projectId, boardId, newIssue.IssueType, newIssue.ParentId, newIssue.SprintId, null) is { } error)
                return error;

            var issue = new Issue
            {
                ProjectId = projectId,
                IssueKey = await GenerateKeyAsync(project),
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

            for (var attempt = 0; ; attempt++)
            {
                issue.IssueKey = await GenerateKeyAsync(project);
                try
                {
                    dbContext.issues.Add(issue);
                    await dbContext.SaveChangesAsync();
                    break;
                }
                catch (DbUpdateException) when (attempt < 4)
                {
                    dbContext.Entry(issue).State = EntityState.Detached;
                }
            }

            await boards.InvalidateBoardAsync(boardId);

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

        [HttpPut("{boardId}/issues/{issueId}")]
        public async Task<IActionResult> UpdateSpecificIssue(int projectId, int boardId, int issueId, UpdateIssueDto updateIssue)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId))
                return NotFound($"Board {boardId} not found in project {projectId}.");

            var issue = await dbContext.issues.FirstOrDefaultAsync(i => i.Id == issueId && i.ProjectId == projectId); // no Include
            if (issue is null) return NotFound($"Issue {issueId} not found in project {projectId}.");

            if (await ValidateIssueAsync(projectId, boardId, updateIssue.IssueType, updateIssue.ParentId, updateIssue.SprintId, issueId) is { } error)
                return error;

            var sprintChanged = issue.SprintId != updateIssue.SprintId;
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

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

            await using var tx = await dbContext.Database.BeginTransactionAsync();
            await dbContext.SaveChangesAsync();

            if (sprintChanged)
            {
                await dbContext.issues
                    .Where(c => c.ParentId == issueId && c.IssueType == IssueType.Subtask)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(c => c.SprintId, updateIssue.SprintId)
                        .SetProperty(c => c.UpdateAt, today));
            }

            await tx.CommitAsync();
            await boards.InvalidateBoardAsync(boardId);
            return NoContent();
        }

        [HttpPatch("{boardId}/issues/{issueId}")]
        public async Task<IActionResult> PatchSpecificIssue(int projectId, int boardId, int issueId, PatchIssueDto patchIssue)
        {

            if (!await boards.BoardExistsAsync(projectId, boardId))
                return NotFound($"Board {boardId} not found in project {projectId}.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var rows = await dbContext.issues
                .Where(i => i.Id == issueId && i.ProjectId == projectId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(i => i.Status, patchIssue.Status)
                    .SetProperty(i => i.UpdateAt, today));

            if (rows == 0) return NotFound($"Issue {issueId} not found in project {projectId}.");

            await boards.InvalidateBoardAsync(boardId);
            return NoContent();
        }

        [HttpPatch("{boardId}/issues/{issueId}/sprint")]
        public async Task<IActionResult> MoveIssueToSprint(int projectId, int boardId, int issueId, MoveIssueSprintDto moveIssue)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId))
                return NotFound($"Board {boardId} not found in project {projectId}.");

            var issue = await dbContext.issues.AsNoTracking()
                .Where(i => i.Id == issueId && i.ProjectId == projectId)
                .Select(i => new { i.IssueType, i.ParentId })
                .FirstOrDefaultAsync();
            if (issue is null) return NotFound($"Issue {issueId} not found in project {projectId}.");

            if (issue.IssueType == IssueType.Subtask && issue.ParentId is not null)
                return BadRequest("A subtask follows its parent's sprint. Move the parent issue instead.");

            if (moveIssue.SprintId is int sid && !await boards.SprintBelongsToBoardAsync(sid, boardId))
                return BadRequest($"Sprint {sid} does not belong to board {boardId}.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            await dbContext.issues
             .Where(i => i.Id == issueId || (i.ParentId == issueId && i.IssueType == IssueType.Subtask))
             .ExecuteUpdateAsync(s => s
                 .SetProperty(i => i.SprintId, moveIssue.SprintId)
                 .SetProperty(i => i.UpdateAt, today));

            await boards.InvalidateBoardAsync(boardId);
            return NoContent();
        }

        [HttpDelete("{boardId}/issues/{issueId}")]
        public async Task<IActionResult> RemoveSpecificIssue(int projectId, int boardId, int issueId)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId))
                return NotFound($"Board {boardId} not found in project {projectId}.");

            var issue = await dbContext.issues.FirstOrDefaultAsync(i => i.Id == issueId && i.ProjectId == projectId);
            if (issue is null) return NotFound($"Issue {issueId} not found in project {projectId}.");

            dbContext.issues.Remove(issue);
            await dbContext.SaveChangesAsync();
            await boards.InvalidateBoardAsync(boardId);
            return NoContent();
        }

        private async Task<IActionResult?> ValidateIssueAsync(int projectId, int boardId, IssueType type, int? parentId, int? sprintId, int? issueId)
        {
            if (parentId is int pid)
            {
                if (pid == issueId) return BadRequest("An issue cannot be its own parent.");

                var parent = await dbContext.issues.AsNoTracking()
                    .Where(i => i.Id == pid && i.ProjectId == projectId)
                    .Select(i => new { i.IssueType, i.SprintId })
                    .FirstOrDefaultAsync();

                if (parent is null) return BadRequest("Parent issue not found.");

                if (!IssueRules.IsValidParent(type, parent.IssueType))
                    return BadRequest($"A {type} cannot have a parent of type {parent.IssueType}."); 

                if (type == IssueType.Subtask && sprintId != parent.SprintId)
                    return BadRequest("A subtask must be in the same sprint as its parent.");
            }

            if (sprintId is int sid && !await boards.SprintBelongsToBoardAsync(sid, boardId))
                return BadRequest($"Sprint {sid} does not belong to board {boardId}.");

            return null;
        }

        private async Task<string> GenerateKeyAsync(Project project)
        {
            var lastKey = await dbContext.issues
                .AsNoTracking()
                .Where(i => i.ProjectId == project.Id)
                .OrderByDescending(i => i.Id)
                .Select(i => i.IssueKey)
                .FirstOrDefaultAsync();

            var next = 1;

            if (lastKey is not null)
            {
                var parts = lastKey.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[1], out var last))
                    next = last + 1;
            }

            return $"{project.ProjectKey}-{next}";
          
        }
    }
}
