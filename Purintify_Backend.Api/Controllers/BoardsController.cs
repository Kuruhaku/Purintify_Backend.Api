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
        public async Task<IActionResult> GetAllBoard(int projectId)
        {
            var result = await dbContext.boards
                .AsNoTracking()
                .Where(b => b.ProjectId == projectId)
                .Select(b => new ShowBoardDto(
                    b.Id,
                    b.BoardType,
                    b.Name,
                    b.ProjectId,
                    b.CreatedAt
                )).ToListAsync();

            return Ok(result);
        }


        [HttpGet("{boardId}")]
        public async Task<IActionResult> GetSpecificBoard(int projectId, int boardId)
        {
            if (await boards.GetBoardAsync(projectId, boardId) == null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            if (await boards.GetActiveSprint(boardId) is not { } sprint)
            {
                return Ok(Array.Empty<IssueBoardDto>());
            }

            var issues = await dbContext.issues
                .AsNoTracking()
                .Where(i => i.SprintId == sprint.Id)
                .Select(i => new IssueBoardDto(
                    i.Id,
                    i.IssueKey,
                    i.IssueType,
                    i.Title,
                    i.Status,
                    i.Priority,
                    i.AssigneeId,
                    i.Assignee!.DisplayName,
                    i.Assignee!.Initials,
                    i.Assignee!.AvatarColor,
                    sprint.Name,
                    i.StoryPoints,
                    i.StartDate,
                    i.DueDate
                )).ToListAsync();

            return Ok(issues);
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

            if (board is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            board.Name = updateBoard.Name;
            board.BoardType = updateBoard.BoardType;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{boardId}")]
        public async Task<IActionResult> DeleteSpecificBoard(int projectId, int boardId)
        {
            var board = await dbContext.boards.FirstOrDefaultAsync(b => b.ProjectId == projectId && b.Id == boardId);

            if (board is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            dbContext.boards.Remove(board);
            await dbContext.SaveChangesAsync();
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
            if (await boards.GetActiveSprint(boardId) is not { } sprint)
            {
                return Ok(Array.Empty<IssueBoardDto>());
            }

            var issues = await dbContext.issues
                .AsNoTracking()
                .Where(i => i.ProjectId == projectId && types.Contains(i.IssueType) && sprint.Id == i.SprintId)
                .Select(i => new { i.Id, i.IssueKey, i.Title, i.IssueType, i.SprintId })
                .ToListAsync();

            return Ok(issues);
        }

        [HttpPost("{boardId}/issues")]
        public async Task<IActionResult> CreateIssue(int projectId, int boardId, CreateIssueDto newIssue)
        {
            var project = await dbContext.projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == projectId);

            if (project is null)
            {
                return NotFound($"Project {projectId} not found.");
            }

            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            if (await ValidateIssueAsync(projectId, boardId, newIssue.IssueType, newIssue.ParentId, newIssue.SprintId, issueId: null) is { } error)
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

        [HttpPut("{boardId}/issues/{issueId}")]
        public async Task<IActionResult> UpdateSpecificIssue(int projectId, int boardId, int issueId, UpdateIssueDto updateIssue)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var issue = await dbContext.issues.Include(i => i.Children).FirstOrDefaultAsync(i => i.Id == issueId && i.ProjectId == projectId);
            if (issue is null)
            {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            if (await ValidateIssueAsync(projectId, boardId, updateIssue.IssueType, updateIssue.ParentId, updateIssue.SprintId, issueId) is { } error)
                return error;

            bool sprintChanged = issue.SprintId != updateIssue.SprintId;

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

            if (sprintChanged && issue.Children.Count > 0)
            {
                foreach (var child in issue.Children.Where(c => c.IssueType == IssueType.Subtask))
                {
                    child.SprintId = updateIssue.SprintId;
                    child.UpdateAt = DateOnly.FromDateTime(DateTime.UtcNow);
                }
            }

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpPatch("{boardId}/issues/{issueId}")]
        public async Task<IActionResult> PatchSpecificIssue(int projectId, int boardId, int issueId, PatchIssueDto patchIssue)
        {

            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var issue = await dbContext.issues.Include(i => i.Children).FirstOrDefaultAsync(i => i.Id == issueId && i.ProjectId == projectId);
            if (issue is null)
            {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            issue.Status = patchIssue.Status;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpPatch("{boardId}/issues/{issueId}/sprint")]
        public async Task<IActionResult> MoveIssueToSprint(int projectId, int boardId, int issueId, MoveIssueSprintDto moveIssue)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var issue = await dbContext.issues.Include(i => i.Children).FirstOrDefaultAsync(i => i.Id == issueId && i.ProjectId == projectId);
            if (issue is null)
            {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            if (issue.IssueType == IssueType.Subtask && issue.ParentId is not null)
            {
                return BadRequest("A subtask follows its parent's sprint. Move the parent issue instead.");
            }

            if (moveIssue.SprintId is int sid && !await dbContext.sprints.AnyAsync(s => s.Id == sid && s.BoardId == boardId))
            {
                return BadRequest($"Sprint {sid} does not belong to board {boardId}.");
            }

            issue.SprintId = moveIssue.SprintId;
            issue.UpdateAt = DateOnly.FromDateTime(DateTime.UtcNow);

            if (issue.Children.Count > 0)
            {
                foreach (var child in issue.Children.Where(c => c.IssueType == IssueType.Subtask))
                {
                    child.SprintId = moveIssue.SprintId;
                    child.UpdateAt = DateOnly.FromDateTime(DateTime.UtcNow);
                }
            }

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{boardId}/issues/{issueId}")]
        public async Task<IActionResult> RemoveSpecificIssue(int projectId, int boardId, int issueId)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var issue = await dbContext.issues.FirstOrDefaultAsync(i => i.Id == issueId && i.ProjectId == projectId);
            if (issue is null) {
                return NotFound($"Issue {issueId} not found in project {projectId}.");
            }

            dbContext.issues.Remove(issue);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        private async Task<IActionResult?> ValidateIssueAsync(int projectId, int boardId, IssueType type, int? parentId, int? sprintId, int? issueId)
        {
            if (parentId is int pid)
            {
                if (pid == issueId) return BadRequest("An issue cannot be its own parent.");

                var parent = await dbContext.issues
                    .AsNoTracking()
                    .Where(i => i.Id == pid && i.ProjectId == projectId)
                    .Select(i => new {i.IssueType, i.SprintId})
                    .FirstOrDefaultAsync();

                if (parent is null) return BadRequest("Parent issue not found.");

                if (!IssueRules.IsValidParent(type, parent.IssueType)) return BadRequest($"A {type} cannot have a parent of type {parent}.");

                if (type == IssueType.Subtask && sprintId != parent.SprintId) return BadRequest("A subtask must be in the same sprint as its parent.");
            }

            if (sprintId is int sid && !await dbContext.sprints.AnyAsync(s => s.Id == sid && s.BoardId == boardId))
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
