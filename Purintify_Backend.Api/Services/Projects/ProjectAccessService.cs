using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Common;

namespace Purintify_Backend.Api.Services.Projects;

public interface IProjectAccessService
{
    Task<ProjectRole?> GetRoleAsync(int projectId, int userId);
    Task<bool> HasMinimumRoleAsync(int projectId, int userId, ProjectRole minimum);
    ValueTask InvalidateAsync(int projectId, int userId);
    ValueTask InvalidateUserAsync(int userId);
}

public record AccessEntry(ProjectRole? Role);

public class ProjectAccessService (PurintifyContext dbContext, HybridCache cache) : IProjectAccessService { 
    private static string Key(int projectId, int userId) => $"access:{projectId}:{userId}";

    public async Task<ProjectRole?> GetRoleAsync(int projectId, int userId)
    {
        var entry = await cache.GetOrCreateAsync(
            Key(projectId, userId),
            async ct => await LoadAsync(projectId, userId, ct),
            CacheOptions.Access,
            tags: [CacheTags.Project(projectId), CacheTags.User(userId)]);
        return entry.Role;
    }

    public async Task<bool> HasMinimumRoleAsync(int projectId, int userId, ProjectRole minimum) =>
            await GetRoleAsync(projectId, userId) is { } role && role >= minimum;

    public ValueTask InvalidateAsync(int projectId, int userId) => cache.RemoveAsync(Key(projectId, userId));
    public ValueTask InvalidateUserAsync(int userId) => cache.RemoveByTagAsync(CacheTags.User(userId));

    private async Task<AccessEntry> LoadAsync(int projectId, int userId, CancellationToken ct)
    {
        var role = await dbContext.projectMembers.AsNoTracking()
            .Where(m => m.ProjectId == projectId && m.UserId == userId)
            .Select(m => (ProjectRole?)m.Role)
            .FirstOrDefaultAsync(ct);

        if (role is null && await dbContext.projects.AsNoTracking()
                .AnyAsync(p => p.Id == projectId && p.OwnerId == userId, ct))
            role = ProjectRole.Admin;

        return new AccessEntry(role);
    }
}

