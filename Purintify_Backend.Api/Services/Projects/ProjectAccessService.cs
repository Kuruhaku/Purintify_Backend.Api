using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Services.Projects;

public interface IProjectAccessService
{
    Task<ProjectRole?> GetRoleAsync(int projectId, int userId);
    Task<bool> HasMinimumRoleAsync(int ProjectId, int userId, ProjectRole minimum);
}

public class ProjectAccessService (PurintifyContext dbContext): IProjectAccessService { 
   public async Task<ProjectRole?> GetRoleAsync(int projectId, int userId)
   {
       var role = await dbContext.projectMembers
           .AsNoTracking()
           .Where(m => m.ProjectId == projectId && m.UserId == userId)
           .Select(m => (ProjectRole?)m.Role)
           .FirstOrDefaultAsync();

       if (role is not null) return role;

        var isOwner = await dbContext.projects.AnyAsync(p => p.Id == projectId && p.OwnerId == userId);
        return isOwner ? ProjectRole.Admin : null;
   }

    public async Task<bool> HasMinimumRoleAsync(int projectId, int userId, ProjectRole minimum) =>
         await GetRoleAsync(projectId, userId) is { } role && role >= minimum;
}

