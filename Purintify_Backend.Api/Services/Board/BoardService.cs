using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Services.Board;

public record ActiveSprintInfo(int Id, string Name);

public interface IBoardService
{
    Task<bool> BoardExistsAsync(int projectId, int boardId);
    Task<ActiveSprintInfo?> GetActiveSprintAsync(int boardId);
    Task<bool> SprintBelongsToBoardAsync(int sprintId, int boardId);
    Task<List<IssueBoardDto>> GetBoardIssuesAsync(int boardId, ActiveSprintInfo sprint);
    ValueTask InvalidateBoardAsync(int boardId);
    Task<Boards?> GetBoardAsync(int projectId, int boardId);
    Task<Sprints?> GetActiveSprint(int boardId);
}

public class BoardService(PurintifyContext db, HybridCache cache) : IBoardService
{
    private const int MaxBoardIssues = 500;
    private static string Tag(int boardId) => $"board:{boardId}";

    private static HybridCacheEntryOptions Ttl(int seconds) => new() { Expiration = TimeSpan.FromSeconds(seconds) };

    public async Task<bool> BoardExistsAsync(int projectId, int boardId) => await cache.GetOrCreateAsync(
        $"board:{boardId}:exists:{projectId}", async ct => await db.boards.AsNoTracking()
        .AnyAsync(b => b.Id == boardId && b.ProjectId == projectId, ct), Ttl(300), tags: [Tag(boardId)]);

    public async Task<ActiveSprintInfo?> GetActiveSprintAsync(int boardId) => await cache.GetOrCreateAsync($"board:{boardId}:active-sprint", async ct => await db.sprints.AsNoTracking()
        .Where(s => s.BoardId == boardId && s.State == "active").Select(s => new ActiveSprintInfo(s.Id, s.Name)).FirstOrDefaultAsync(ct), Ttl(30), tags: [Tag(boardId)]);

    public Task<bool> SprintBelongsToBoardAsync(int sprintId, int boardId) => db.sprints.AsNoTracking().AnyAsync(s => s.Id == sprintId && s.BoardId == boardId);

    public async Task<List<IssueBoardDto>> GetBoardIssuesAsync(int boardId, ActiveSprintInfo sprint) => await cache.GetOrCreateAsync($"board:{boardId}:issues:{sprint.Id}", async ct => await db.issues.AsNoTracking()
        .Where(i => i.SprintId == sprint.Id).OrderBy(i => i.Id).Take(MaxBoardIssues)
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
            i.DueDate))
        .ToListAsync(ct),
        Ttl(15), tags: [Tag(boardId)]);

    public ValueTask InvalidateBoardAsync(int boardId) => cache.RemoveByTagAsync(Tag(boardId));

    public Task<Boards?> GetBoardAsync(int projectId, int boardId) =>
        db.boards.AsNoTracking()
        .FirstOrDefaultAsync(b => b.Id == boardId && b.ProjectId == projectId);
    
    public Task<Sprints?> GetActiveSprint(int boardId) => 
        db.sprints.AsNoTracking()
        .FirstOrDefaultAsync(s => s.BoardId == boardId && s.State == "active");
}

