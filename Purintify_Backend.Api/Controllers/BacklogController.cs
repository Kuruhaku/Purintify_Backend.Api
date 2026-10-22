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
    [Route("api/projects/{projectId}/boards/{boardId}")]
    public class BacklogController(PurintifyContext dbContext, IBoardService boards) : ControllerBase
    {
        private const string Planned = "planned";
        private const string Active = "active";
        private const string Closed = "close";

        [HttpGet("backlog")]
        public async Task<IActionResult> GetBacklog(int projectId, int boardId) {
            if (await boards.GetBoardAsync(projectId, boardId) is null) {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var raw = await dbContext.sprints
                .AsNoTracking()
                .Where(s => s.BoardId == boardId)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.State,
                    s.StartDate,
                    s.EndDate,
                    Issues = s.Issues.Select(i => new
                    {
                        i.Id,
                        i.IssueKey,
                        i.IssueType,
                        i.Title,
                        i.Status,
                        i.Priority,
                        i.AssigneeId,
                        AssigneeName = i.Assignee != null ? i.Assignee.DisplayName : null,
                        AssigneeInitials = i.Assignee != null ? i.Assignee.Initials : null,
                        AssigneeColor = i.Assignee != null ? i.Assignee.AvatarColor : null,
                        Team = i.Team != null ? i.Team.Name : null,
                        i.StoryPoints,
                        i.StartDate,
                        i.DueDate
                    }).ToList()
                })
                .ToListAsync();
            
            var sprints = raw.Select(s => new BacklogDto(
                s.Id, 
                s.Name, 
                s.State,
                s.Issues.Select(i => new BacklogIssueDto(
                    i.Id,
                    i.IssueKey, 
                    i.IssueType, 
                    i.Title, 
                    i.Status, 
                    i.Priority,
                    i.AssigneeId,
                    i.AssigneeName, 
                    i.AssigneeInitials, 
                    i.AssigneeColor,
                    i.Team, 
                    s.Name, 
                    i.StoryPoints, 
                    i.StartDate, 
                    i.DueDate)).ToList(),
                s.StartDate, 
                s.EndDate)).ToList();

            var unassigned = await dbContext.issues
                .AsNoTracking()
                .Where(i => i.BoardId == boardId && i.SprintId == null)
                .Select(i => new BacklogIssueDto(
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
                    i.Team != null ? i.Team.Name : null,
                    "Backlog",
                    i.StoryPoints,
                    i.StartDate,
                    i.DueDate
                ))
                .ToListAsync();

            return Ok(new BacklogResponseDto (sprints, unassigned));
        }

        [HttpGet("sprints")]
        public async Task<IActionResult> GetSprints(int projectId, int boardId)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null) {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprints = await dbContext.sprints
               .AsNoTracking()
               .Where(s => s.BoardId == boardId)
               .Select(s => new SprintSummaryDto(
                   s.Id,
                   s.Name,
                   s.State
               )).ToListAsync();

            return Ok(sprints);
        }

        [HttpGet("sprints/{sprintId}")]
        public async Task<IActionResult> GetSpecificSprint(int projectId, int boardId, int sprintId)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprint = await dbContext.sprints
                .AsNoTracking()
                .Where(s => s.Id == sprintId && s.BoardId == boardId)
                .Select(s => new ShowSprintDto(
                    s.Id,
                    s.BoardId,
                    s.Name,
                    s.Goal,
                    s.State,
                    s.StartDate,
                    s.EndDate,
                    s.CompleteDate
                )).FirstOrDefaultAsync();

            return sprint is null
                ? NotFound($"Sprint {sprintId} not found in board {boardId}.")
                : Ok(sprint);
        }

        [HttpPost("sprints")]
        public async Task<IActionResult> CreateSprint(int projectId, int boardId, CreateSprintDto newSprint)
        {
            var project = await dbContext.projects.FirstOrDefaultAsync(p => p.Id == projectId);
            if (project is null) {
                return NotFound($"Project {projectId} not found.");
            }

            if (await boards.GetBoardAsync(projectId, boardId) is null) {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprint = new Sprints
            {
                BoardId = boardId,
                Name = $"{project.ProjectKey} Scrum {await NextSprint(boardId)}",
                Goal = newSprint.Goal,
                State = Planned,
                StartDate = newSprint.StartDate,
                EndDate = newSprint.EndDate,
                CompleteDate = null
            };

            dbContext.sprints.Add(sprint);
            await dbContext.SaveChangesAsync();

            var response = new ShowSprintDto(
                sprint.Id,
                sprint.BoardId,
                sprint.Name, 
                sprint.Goal,
                sprint.State,
                sprint.StartDate,
                sprint.EndDate,
                sprint.CompleteDate
            );

            return CreatedAtAction(nameof(GetSpecificSprint), new { projectId, boardId, sprintId = sprint.Id }, response);
        }

        [HttpPost("sprints/{sprintId}/start")]
        public async Task<IActionResult> StartSprint(int projectId, int boardId, int sprintId)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprint = await dbContext.sprints.FirstOrDefaultAsync(s => s.Id == sprintId && s.BoardId == boardId);
            if (sprint is null)
            {
                return NotFound($"Sprint {sprintId} not found in board {boardId}.");
            }

            if (sprint.State != Planned)
            {
                return Conflict($"Sprint {sprintId} is '{sprint.State}', only a 'planned' sprint can be started.");
            }

            var alreadyActive = await dbContext.sprints.AnyAsync(s => s.BoardId == boardId && s.State == Active);
            if (alreadyActive)
            {
                return Conflict("This board already has an active sprint. Complete it before starting another.");
            }

            sprint.State = Active;
            sprint.StartDate ??= DateOnly.FromDateTime(DateTime.UtcNow);

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("sprints/{sprintId}/complete")] 
        public async Task<IActionResult> CompleteSprint(int projectId, int boardId, int sprintId, CompleteSprintDto request)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprint = await dbContext.sprints.FirstOrDefaultAsync(s => s.Id == sprintId && s.BoardId == boardId);
            if (sprint is null)
            {
                return NotFound($"Sprint {sprintId} not found in board {boardId}.");
            }

            if (sprint.State != Active)
            {
                return Conflict($"Sprint {sprintId} is '{sprint.State}', only an 'active' sprint can be completed.");
            }

            var action = request.Action?.Trim().ToLowerInvariant();
            if (action != "backlog" && action != "movetosprint")
            {
                return BadRequest("Action must be either \"backlog\" or \"moveToSprint\".");
            }

            Sprints? targetSprint = null;
            if (action == "movetosprint") {
                if (request.TargetSprintId is null)
                {
                    return BadRequest("TargetSprintId is required when Action is \"moveToSprint\".");
                }

                targetSprint = await dbContext.sprints.FirstOrDefaultAsync(s => s.Id == request.TargetSprintId && s.BoardId == boardId);
                if (targetSprint is null)
                {
                    return NotFound($"Target sprint {request.TargetSprintId} not found in board {boardId}.");
                }

                if (targetSprint.State != Planned)
                {
                    return Conflict($"Target sprint {targetSprint.Id} is '{targetSprint.State}', it must be 'planned' to receive moved issues.");
                }
            }

            var sprintIssues = await dbContext.issues.Where(i => i.SprintId == sprintId).ToListAsync();
            bool IsDone(Issue issue)
            {
                if (issue.ParentId is int parentId)
                {
                    var parent = sprintIssues.FirstOrDefault(p => p.Id == parentId);
                    if (parent is not null)
                    {
                        return parent.Status == IssueStatus.Done;
                    }
                }

                return issue.Status == IssueStatus.Done;
            }

            var toMove = sprintIssues.Where(i => !IsDone(i)).ToList();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            foreach (var issue in toMove) 
            {
                issue.SprintId = action == "movetosprint" ? targetSprint!.Id : null;
            }

            if (targetSprint is not null)
            {
                targetSprint.State = Active;
                targetSprint.StartDate ??= today;
            }

            sprint.State = Closed;
            sprint.CompleteDate = today;

            await dbContext.SaveChangesAsync();

            var result = new SprintCompletionResultDto(
                sprint.Id,
                sprint.Name,
                toMove.Count,
                targetSprint?.Id,
                targetSprint?.Name
            );

            return Ok(result);
        }

        [HttpPut("sprints/{sprintId}")]
        public async Task<IActionResult> UpdateSpecificSprint(int projectId, int boardId, int sprintId, UpdateSprintDto updateSprint)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprint = await dbContext.sprints.FirstOrDefaultAsync(s => s.Id  == sprintId && s.BoardId == boardId);
            if (sprint is null)
            {
                return NotFound($"Sprint {sprintId} not found in board {boardId}");
            }

            sprint.Goal = updateSprint.Goal;
            sprint.StartDate = updateSprint.StartDate;
            sprint.EndDate = updateSprint.EndDate;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("sprints/{sprintId}")]
        public async Task<IActionResult> RemoveSpecificSprint(int projectId, int boardId, int sprintId)
        {
            if (await boards.GetBoardAsync(projectId, boardId) is null)
            {
                return NotFound($"Board {boardId} not found in project {projectId}.");
            }

            var sprint = await dbContext.sprints.FirstOrDefaultAsync(s => s.Id == sprintId && s.BoardId == boardId);
            if (sprint is null)
            {
                return NotFound($"Sprint {sprintId} not found in board {boardId}");
            }

            dbContext.sprints.Remove(sprint);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        private async Task<int> NextSprint(int boardId)
        {
            var lastName = await dbContext.sprints
                .AsNoTracking()
                .Where(s => s.BoardId == boardId)
                .OrderByDescending(s => s.Id)
                .Select(s => s.Name)
                .FirstOrDefaultAsync();

            if (lastName is null)
                return 1;

            var parts = lastName.Split(' ');
            return parts.Length > 0 && int.TryParse(parts[^1], out var last) ? last + 1 : 1;
        }
    }
}
