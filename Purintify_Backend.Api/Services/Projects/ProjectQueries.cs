using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Services.Common;

namespace Purintify_Backend.Api.Services.Projects;

public interface IProjectQueries
{
    Task<PagedResult<ProjectDto>> GetUserProjectsAsync(int userId, int page, int pageSize);
    Task<ShowProjectDto?> GetProjectAsync(int projectId);
    Task<PagedResult<ProjectMemberDto>> GetMembersAsync(int projectId, int page, int pageSize);
    ValueTask InvalidateProjectAsync(int projectId);
    ValueTask InvalidateProjectListsAsync();
}

public class ProjectQueries(PurintifyContext db, HybridCache cache) : IProjectQueries
{
    public async Task<PagedResult<ProjectDto>> GetUserProjectsAsync(int userId, int page, int pageSize) =>
        await cache.GetOrCreateAsync($"projects:user:{userId}:{page}:{pageSize}", async ct =>
        {
            var query = db.projectMembers.AsNoTracking().Where(m => m.UserId == userId);
            var total = await query.CountAsync(ct);
            var items = await query.OrderBy(m => m.Project.Name).ThenBy(m => m.ProjectId).Skip((page - 1) * pageSize).Take(pageSize).Select(m => new ProjectDto(
                m.ProjectId,
                m.Project.ProjectKey,
                m.Project.Name,
                m.Project.Boards.Select(b => new BoardSummaryDto(b.Id, b.Name)).ToList(),
                m.Role))
            .ToListAsync(ct);
            return new PagedResult<ProjectDto>(items, total);
            
        },  CacheOptions.Short, tags: [CacheTags.ProjectLists]);

    public async Task<ShowProjectDto?> GetProjectAsync(int projectId) => await cache.GetOrCreateAsync(
        $"project:{projectId}:details", async ct => await db.projects.AsNoTracking()
        .Where(p => p.Id == projectId)
        .Select(p => new ShowProjectDto(
            p.Id, 
            p.ProjectKey, 
            p.Name, 
            p.Description, 
            p.ProjectType,
            p.LeadId, 
            p.OwnerId, 
            p.CreatedAt))
        .FirstOrDefaultAsync(ct),
        CacheOptions.Short, tags: [CacheTags.Project(projectId)]);

    public async Task<PagedResult<ProjectMemberDto>> GetMembersAsync(int projectId, int page, int pageSize) => await cache.GetOrCreateAsync(
        $"project:{projectId}:members:{page}:{pageSize}",
        async ct =>
        {
            var query = db.projectMembers.AsNoTracking().Where(m => m.ProjectId == projectId);
            var total = await query.CountAsync(ct);
            var items = await query
                .OrderBy(m => m.Id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(m => new ProjectMemberDto(
                    m.Id, 
                    m.UserId, 
                    m.User.DisplayName, 
                    m.User.AvatarColor,
                    m.TeamId, 
                    m.Team != null ? m.Team.Name : null, m.Role))
                .ToListAsync(ct);
           return new PagedResult<ProjectMemberDto>(items, total);
        },
        CacheOptions.Short, tags: [CacheTags.Project(projectId)]);

    public ValueTask InvalidateProjectAsync(int projectId) => cache.RemoveByTagAsync(CacheTags.Project(projectId));
    public ValueTask InvalidateProjectListsAsync() => cache.RemoveByTagAsync(CacheTags.ProjectLists);
}