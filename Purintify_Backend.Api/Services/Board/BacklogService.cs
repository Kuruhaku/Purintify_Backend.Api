using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Common;

namespace Purintify_Backend.Api.Services.Board;

public record BacklogResult(List<BacklogDto> Sprints, List<BacklogIssueDto> Unassigned, int UnassignedTotal);

public interface IBacklogService
{
    Task<BacklogResult> GetBacklogAsync(int boardId, bool includeClosed, int page, int pageSize);
    Task<List<SprintSummaryDto>> GetSprintsAsync(int boardId);
}

public class BacklogService(PurintifyContext db, HybridCache cache) : IBacklogService
{
    private const string Closed = "close";

    private sealed record IssueRow(
        int Id, string IssueKey, IssueType IssueType, string Title, IssueStatus Status, IssuePriority? Priority,
        int? AssigneeId, string? AssigneeName, string? AvatarColor, string? Team,
        decimal? StoryPoints, DateOnly? StartDate, DateOnly? DueDate, int? SprintId);

    public async Task<BacklogResult> GetBacklogAsync(int boardId, bool includeClosed, int page, int pageSize) =>
        await cache.GetOrCreateAsync(
            $"board:{boardId}:backlog:{includeClosed}:{page}:{pageSize}",
            async ct =>
            {
                var sprints = await db.sprints.AsNoTracking()
                    .Where(s => s.BoardId == boardId && (includeClosed || s.State != Closed))
                    .OrderBy(s => s.Id)
                    .Select(s => new { s.Id, s.Name, s.State, s.StartDate, s.EndDate })
                    .ToListAsync(ct);

                var sprintIds = sprints.Select(s => s.Id).ToList();
                var rows = new List<IssueRow>();
                if (sprintIds.Count > 0)
                {
                    rows = await Project(db.issues.AsNoTracking()
                            .Where(i => i.SprintId != null && sprintIds.Contains(i.SprintId.Value))
                            .OrderBy(i => i.Id))
                        .ToListAsync(ct);
                }
                var bySprint = rows.ToLookup(r => r.SprintId!.Value);

                var sprintDtos = sprints.Select(s => new BacklogDto(
                    s.Id, s.Name, s.State,
                    bySprint[s.Id].Select(r => ToDto(r, s.Name)).ToList(),
                    s.StartDate, s.EndDate)).ToList();

                var unassignedQuery = db.issues.AsNoTracking().Where(i => i.BoardId == boardId && i.SprintId == null);
                var total = await unassignedQuery.CountAsync(ct);
                var unassigned = (await Project(unassignedQuery.OrderBy(i => i.Id)
                        .Skip((page - 1) * pageSize).Take(pageSize))
                    .ToListAsync(ct))
                    .Select(r => ToDto(r, "Backlog")).ToList();

                return new BacklogResult(sprintDtos, unassigned, total);
            },
            new HybridCacheEntryOptions { Expiration = TimeSpan.FromSeconds(15), LocalCacheExpiration = TimeSpan.FromSeconds(10) },
            tags: [CacheTags.Board(boardId)]);

    public async Task<List<SprintSummaryDto>> GetSprintsAsync(int boardId) =>
        await cache.GetOrCreateAsync(
            $"board:{boardId}:sprints",
            async ct => await db.sprints.AsNoTracking()
                .Where(s => s.BoardId == boardId)
                .OrderBy(s => s.Id)
                .Select(s => new SprintSummaryDto(s.Id, s.Name, s.State))
                .ToListAsync(ct),
            new HybridCacheEntryOptions { Expiration = TimeSpan.FromSeconds(30), LocalCacheExpiration = TimeSpan.FromSeconds(10) },
            tags: [CacheTags.Board(boardId)]);

    private static IQueryable<IssueRow> Project(IQueryable<Issue> q) => q.Select(i => new IssueRow(
        i.Id, 
        i.IssueKey, 
        i.IssueType, 
        i.Title, 
        i.Status, 
        i.Priority,
        i.AssigneeId,
        i.Assignee != null ? i.Assignee.DisplayName : null,
        i.Assignee != null ? i.Assignee.AvatarColor : null,
        i.Team != null ? i.Team.Name : null,
        i.StoryPoints, 
        i.StartDate, 
        i.DueDate, 
        i.SprintId
    ));

    private static BacklogIssueDto ToDto(IssueRow r, string sprintName) => new (
        r.Id, 
        r.IssueKey, 
        r.IssueType, 
        r.Title, 
        r.Status, 
        r.Priority,
        r.AssigneeId, 
        r.AssigneeName, 
        UserFormat.Initials(r.AssigneeName), 
        r.AvatarColor,
        r.Team, 
        sprintName, 
        r.StoryPoints, 
        r.StartDate, 
        r.DueDate
    );
}