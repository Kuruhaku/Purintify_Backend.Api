using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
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
                    i.Assignee != null ? i.Assignee.DisplayName : null,
                    i.Assignee != null ? i.Assignee.Initials : null,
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

        [HttpGet("{boardId}/Sprint/{sprintId}")]
        public async Task<IActionResult> GetSpecificSprint(int projectId, int boardId, int sprintId, PurintifyContext dbContext)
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

            var sprint = await dbContext.sprints.Where(s => s.Id == sprintId && s.BoardId == boardId).Select(s => new ShowSprintDto(
                s.Id,
                s.BoardId,
                s.Name,
                s.Goal,
                s.State,
                s.StartDate,
                s.EndDate,
                s.CompleteDate
            )).FirstOrDefaultAsync();

            if (sprint == null)
            {
                return NotFound($"Sprint {sprintId} not found in board {boardId}");
            }

            return Ok(sprint);
        }

        [HttpPost("{boardId}/Sprint")]
        public async Task<IActionResult> CreateSprint(int projectId, int boardId, CreateSprintDto newSprint, PurintifyContext dbContext)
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

            var lastSprint = await dbContext.sprints.Where(s => s.BoardId == boardId).OrderByDescending(s => s.Id).FirstOrDefaultAsync();

            int nextNumber = 1; ;
            if (lastSprint != null)
            {
                var parts = lastSprint.Name.Split(' ');
                if (parts.Length > 0 && int.TryParse(parts[^1], out var lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            var sprint = new Sprints
            {
                BoardId = boardId,
                Name = $"{project.ProjectKey} Scrum {nextNumber}",
                Goal = newSprint.Goal,
                State = "active",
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
    }
}
