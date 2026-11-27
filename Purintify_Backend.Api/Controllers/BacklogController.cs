using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Board;
using Purintify_Backend.Api.Services.Common;
using Purintify_Backend.Api.Services.Projects;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/projects/{projectId}/boards/{boardId}")]
    public class BacklogController(PurintifyContext dbContext, IBoardService boards, IBacklogService backlog) : ControllerBase
    {
        private const string Planned = "planned";
        private const string Active = "active";
        private const string Closed = "close";

        private IActionResult BoardNotFound(int projectId, int boardId) => NotFound($"Board {boardId} not found in project {projectId}.");

        [HttpGet("backlog")]
        [RequireProjectRole(ProjectRole.Viewer)]
        public async Task<IActionResult> GetBacklog(int projectId, int boardId, [FromQuery] bool includeClosed = false, [FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId)) return BoardNotFound(projectId, boardId);

            var (p, size) = Paging.Normalize(page, pageSize, max: 200);
            var result = await backlog.GetBacklogAsync(boardId, includeClosed, p, size);

            Response.Headers["X-Unassigned-Total"] = result.UnassignedTotal.ToString();
            return Ok(new BacklogResponseDto(result.Sprints, result.Unassigned));
        }

        [HttpGet("sprints")]
        [RequireProjectRole(ProjectRole.Viewer)]
        public async Task<IActionResult> GetSprints(int projectId, int boardId)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId)) return BoardNotFound(projectId, boardId);
            return Ok(await backlog.GetSprintsAsync(boardId));
        }

        [HttpGet("sprints/{sprintId}")]
        [RequireProjectRole(ProjectRole.Viewer)]
        public async Task<IActionResult> GetSpecificSprint(int projectId, int boardId, int sprintId)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId)) return BoardNotFound(projectId, boardId);

            var sprint = await dbContext.sprints.AsNoTracking()
                .Where(s => s.Id == sprintId && s.BoardId == boardId)
                .Select(s => new ShowSprintDto(s.Id, s.BoardId, s.Name, s.Goal, s.State, s.StartDate, s.EndDate, s.CompleteDate))
                .FirstOrDefaultAsync();

            return sprint is null ? NotFound($"Sprint {sprintId} not found in board {boardId}.") : Ok(sprint);
        }


        [HttpPost("sprints")]
        [RequireProjectRole(ProjectRole.Member)]
        public async Task<IActionResult> CreateSprint(int projectId, int boardId, CreateSprintDto newSprint)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId)) return BoardNotFound(projectId, boardId);

            if (newSprint.EndDate < newSprint.StartDate) return BadRequest("EndDate cannot be before StartDate.");

            var projectKey = await dbContext.projects.AsNoTracking().Where(p => p.Id == projectId).Select(p => p.ProjectKey).FirstOrDefaultAsync();
            
            if (projectKey is null) return NotFound($"Project {projectId} not found.");

            Sprints sprint;
            for (var attempt = 0; ; attempt++) 
            {
                sprint = new Sprints
                {
                    BoardId = boardId,
                    Name = $"{projectKey} Scrum {await NextSprintNumberAsync(boardId)}",
                    Goal = newSprint.Goal,
                    State = Planned,
                    StartDate = newSprint.StartDate,
                    EndDate = newSprint.EndDate,
                    CompleteDate = null
                };

                try
                {
                    dbContext.sprints.Add(sprint);
                    await dbContext.SaveChangesAsync();
                    break;
                }

                catch (DbUpdateException) when (attempt < 4)
                {
                    dbContext.Entry(sprint).State = EntityState.Detached;
                }
            }

            await boards.InvalidateBoardAsync(boardId);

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
            if (!await boards.BoardExistsAsync(projectId, boardId)) return BoardNotFound(projectId, boardId);

            var sprint = await dbContext.sprints.FirstOrDefaultAsync(s => s.Id == sprintId && s.BoardId == boardId);

            if (sprint is null) return NotFound($"Sprint {sprintId} not found in board {boardId}.");

            if (sprint.State != Planned) return Conflict($"Sprint {sprintId} is '{sprint.State}', only a 'planned' sprint can be started.");

            if (await dbContext.sprints.AnyAsync(s => s.BoardId == boardId && s.State == Active)) return Conflict("This board already has an active sprint. Complete it before starting another.");

            sprint.State = Active;

            sprint.StartDate ??= DateOnly.FromDateTime(DateTime.UtcNow);

            try 
            { 
                await dbContext.SaveChangesAsync(); 
            }

            catch (DbUpdateException) 
            {
                return Conflict("This board already has an active sprint. Complete it before starting another.");
            }

            await boards.InvalidateBoardAsync(boardId);  
            return NoContent();
        }

        [HttpPost("sprints/{sprintId}/complete")]
        [RequireProjectRole(ProjectRole.Member)]
        public async Task<IActionResult> CompleteSprint(int projectId, int boardId, int sprintId, CompleteSprintDto request)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId)) return BoardNotFound(projectId, boardId);

            var action = request.Action?.Trim().ToLowerInvariant();
            
            if (action != "backlog" && action != "movetosprint") return BadRequest("Action must be either \"backlog\" or \"moveToSprint\".");
            
            if (action == "movetosprint" && request.TargetSprintId is null) return BadRequest("TargetSprintId is required when Action is \"moveToSprint\".");

            var sprint = await dbContext.sprints.FirstOrDefaultAsync(s => s.Id == sprintId && s.BoardId == boardId);
            
            if (sprint is null) return NotFound($"Sprint {sprintId} not found in board {boardId}.");
            
            if (sprint.State != Active) return Conflict($"Sprint {sprintId} is '{sprint.State}', only an 'active' sprint can be completed.");

            Sprints? target = null;

            if (action == "movetosprint")
            {
                target = await dbContext.sprints.FirstOrDefaultAsync(s => s.Id == request.TargetSprintId && s.BoardId == boardId);
                
                if (target is null) return NotFound($"Target sprint {request.TargetSprintId} not found in board {boardId}.");

                if (target.State != Planned) return Conflict($"Target sprint {target.Id} is '{target.State}', it must be 'planned' to receive moved issues.");
            }


            var rows = await dbContext.issues.AsNoTracking()
                .Where(i => i.SprintId == sprintId)
                .Select(i => new { i.Id, i.ParentId, i.Status })
                .ToListAsync();
           
            var byId = rows.ToDictionary(r => r.Id);


            bool IsDone(int? parentId, IssueStatus own) =>
                parentId is int pid && byId.TryGetValue(pid, out var parent)
                    ? parent.Status == IssueStatus.Done
                    : own == IssueStatus.Done;

            var moveIds = rows.Where(r => !IsDone(r.ParentId, r.Status)).Select(r => r.Id).ToList();
            
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            
            int? targetId = target?.Id;

            await using var tx = await dbContext.Database.BeginTransactionAsync();
            
            try
            {
                sprint.State = Closed;
                sprint.CompleteDate = today;
                await dbContext.SaveChangesAsync();

                if (moveIds.Count > 0)
                {
                    await dbContext.issues.Where(i => moveIds.Contains(i.Id))
                        .ExecuteUpdateAsync(s => s
                            .SetProperty(i => i.SprintId, targetId)
                            .SetProperty(i => i.UpdateAt, today));
                }

                if (target is not null)
                {
                    target.State = Active;
                    target.StartDate ??= today;
                    await dbContext.SaveChangesAsync();
                }

                await tx.CommitAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict("The sprint could not be completed because the board's sprint state changed. Please retry.");
            }

            await boards.InvalidateBoardAsync(boardId);

            return Ok(new SprintCompletionResultDto(sprint.Id, sprint.Name, moveIds.Count, target?.Id, target?.Name));
        }

        [HttpPut("sprints/{sprintId}")]
        [RequireProjectRole(ProjectRole.Member)]
        public async Task<IActionResult> UpdateSpecificSprint(int projectId, int boardId, int sprintId, UpdateSprintDto updateSprint)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId)) return BoardNotFound(projectId, boardId);

            if (updateSprint.EndDate < updateSprint.StartDate) return BadRequest("EndDate cannot be before StartDate.");

            var rows = await dbContext.sprints
                .Where(s => s.Id == sprintId && s.BoardId == boardId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.Goal, updateSprint.Goal)
                    .SetProperty(x => x.StartDate, updateSprint.StartDate)
                    .SetProperty(x => x.EndDate, updateSprint.EndDate));

            if (rows == 0) return NotFound($"Sprint {sprintId} not found in board {boardId}.");

            await boards.InvalidateBoardAsync(boardId);

            return NoContent();
        }

        [HttpDelete("sprints/{sprintId}")]
        [RequireProjectRole(ProjectRole.Admin)]
        public async Task<IActionResult> RemoveSpecificSprint(int projectId, int boardId, int sprintId)
        {
            if (!await boards.BoardExistsAsync(projectId, boardId)) return BoardNotFound(projectId, boardId);

            var state = await dbContext.sprints.AsNoTracking()
                .Where(s => s.Id == sprintId && s.BoardId == boardId)
                .Select(s => s.State).FirstOrDefaultAsync();

            if (state is null) return NotFound($"Sprint {sprintId} not found in board {boardId}.");

            if (state == Active) return Conflict("An active sprint cannot be deleted. Complete it first.");

            await using var tx = await dbContext.Database.BeginTransactionAsync();

            await dbContext.issues.Where(i => i.SprintId == sprintId).ExecuteUpdateAsync(s => s.SetProperty(i => i.SprintId, (int?)null));

            await dbContext.sprints.Where(s => s.Id == sprintId && s.BoardId == boardId).ExecuteDeleteAsync();
            
            await tx.CommitAsync();

            await boards.InvalidateBoardAsync(boardId);

            return NoContent();
        }

        private async Task<int> NextSprintNumberAsync(int boardId)
        {
            var lastName = await dbContext.sprints.AsNoTracking()
                .Where(s => s.BoardId == boardId)
                .OrderByDescending(s => s.Id)
                .Select(s => s.Name)
                .FirstOrDefaultAsync();

            if (lastName is null) return 1;

            var parts = lastName.Split(' ');

            return int.TryParse(parts[^1], out var last) ? last + 1 : 1;
        }
    }
}
