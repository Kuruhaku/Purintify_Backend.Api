using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Common;
using Purintify_Backend.Api.Services.Projects;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/projects/{projectId}/members")]
    public class ProjectMemberController(PurintifyContext dbContext, IProjectAccessService access, IProjectQueries queries) : ControllerBase
    {
        [HttpGet]
        [RequireProjectRole(ProjectRole.Viewer)]
        public async Task<IActionResult> GetMembers(int projectId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)        
        {
            var (p, size) = Paging.Normalize(page, pageSize);
            var result = await queries.GetMembersAsync(projectId, p, size);

            Response.Headers["X-Total-Count"] = result.Total.ToString();
            return Ok(result.Items);
        }

        [HttpPost]
        [RequireProjectRole(ProjectRole.Admin)]
        public async Task<IActionResult> AddMember(int projectId, AddMemberDto addedMember)
        {
            var user = await dbContext.users.AsNoTracking()
                .Where(u => u.Id == addedMember.UserId)
                .Select(u => new { u.DisplayName, u.AvatarColor })
                .FirstOrDefaultAsync();

            if (user is null) return NotFound($"User {addedMember.UserId} not found");

            if (await dbContext.projectMembers.AnyAsync(m => m.ProjectId == projectId && m.UserId == addedMember.UserId)) return Conflict("User is already a member of this project");

            var member = new ProjectMember
            {
                ProjectId = projectId,
                UserId = addedMember.UserId,
                TeamId = addedMember.TeamId,
                Role = addedMember.Role,
                JoinedAt = DateOnly.FromDateTime(DateTime.UtcNow) 
            };

            try
            {
                dbContext.projectMembers.Add(member);
                await dbContext.SaveChangesAsync();
            }

            catch (DbUpdateException)   
            {
                return Conflict("Could not add member. They may already be a member, or the team is invalid.");
            }

            await InvalidateAsync(projectId, member.UserId);

            var response = new ProjectMemberDto(member.Id, member.UserId, user.DisplayName, user.AvatarColor,
                member.TeamId, null, member.Role);

            return CreatedAtAction(nameof(GetMembers), new { projectId }, response);
        }

        [HttpPut("{userId}/role")]
        [RequireProjectRole(ProjectRole.Admin)]
        public async Task<IActionResult> UpdateRole(int projectId, int userId, UpdateMemeberRoleDto updateMember)
        {
            var member = await dbContext.projectMembers.FirstOrDefaultAsync(m => m.ProjectId == projectId && m.UserId == userId);

            if (member is null) return NotFound($"User {userId} is not a member of project {projectId}.");

            if (updateMember.Role != ProjectRole.Admin && member.Role == ProjectRole.Admin && await IsLastAdminAsync(projectId, userId)) return BadRequest("Cannot demote the last admin of a project.");

            member.Role = updateMember.Role;
            await dbContext.SaveChangesAsync();
            await InvalidateAsync(projectId, userId);
            return NoContent();
        }

        [HttpDelete("{userId}")]
        [RequireProjectRole(ProjectRole.Admin)]
        public async Task<IActionResult> RemoveMember(int projectId, int userId)
        {
            var member = await dbContext.projectMembers.FirstOrDefaultAsync(m => m.ProjectId == projectId && m.UserId == userId);
            if (member is null) return NotFound($"User {userId} is not a member of project {projectId}.");

            if (member.Role == ProjectRole.Admin && await IsLastAdminAsync(projectId, userId)) return BadRequest("Cannot remove the last admin of a project.");

            dbContext.projectMembers.Remove(member);
            await dbContext.SaveChangesAsync();
            await InvalidateAsync(projectId, userId);
            return NoContent();
        }

        private async Task InvalidateAsync(int projectId, int userId)
        {
            await access.InvalidateAsync(projectId, userId);     
            await queries.InvalidateProjectAsync(projectId);       
            await queries.InvalidateProjectListsAsync();           
        }

        private async Task<bool> IsLastAdminAsync(int projectId, int excludingUserId) =>
           !await dbContext.projectMembers.AnyAsync(m => m.ProjectId == projectId && m.Role == ProjectRole.Admin && m.UserId != excludingUserId);
    }
}
