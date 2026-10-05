using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Extension;
using Purintify_Backend.Api.Services.Projects;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/projects/{projectId}/members")]
    public class ProjectMemberController (PurintifyContext dbContext, IProjectAccessService access): ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetMembers(int projectId)
        {
            if (await access.GetRoleAsync(projectId, User.GetUserId()) is null) return Forbid();

            var members = await dbContext.projectMembers
                .AsNoTracking()
                .Where(m => m.ProjectId == projectId)
                .Select(m => new ProjectMemberDto(
                    m.Id,
                    m.UserId,
                    m.User.DisplayName,
                    m.User.AvatarColor,
                    m.TeamId,
                    m.Team != null ? m.Team.Name : null,
                    m.Role
                )).ToListAsync();

            return Ok(members);
        }

        [HttpPost]
        public async Task<IActionResult> AddMember(int projectId, AddMemberDto addedMemeber)
        {
            if (!await access.HasMinimumRoleAsync(projectId, User.GetUserId(), ProjectRole.Admin)) return Forbid();

            if (!await dbContext.users.AnyAsync(u => u.Id == addedMemeber.UserId)) return NotFound($"User {addedMemeber.UserId} not found");

            if (await dbContext.projectMembers.AnyAsync(m => m.ProjectId == projectId && m.UserId == addedMemeber.UserId)) return Conflict("User is already a member of this project");

            var member = new ProjectMember
            {
                ProjectId = projectId,
                UserId = addedMemeber.UserId,
                TeamId = addedMemeber.TeamId,
                Role = addedMemeber.Role,
            };

            dbContext.projectMembers.Add(member);
            await dbContext.SaveChangesAsync();
            await dbContext.Entry(member).Reference(m => m.User).LoadAsync();

            var response = new ProjectMemberDto(
                member.Id,
                member.UserId,
                member.User.DisplayName,
                member.User.AvatarColor,
                member.TeamId,
                null,
                member.Role
            );

            return CreatedAtAction(nameof(GetMembers), new { projectId }, response);
        }

        [HttpPut("{userId}/role")]
        public async Task<IActionResult> UpdateRole(int projectId, int userId, UpdateMemeberRoleDto updateMember)
        {
            if (!await access.HasMinimumRoleAsync(projectId, User.GetUserId(), ProjectRole.Admin)) return Forbid();

            var member = await dbContext.projectMembers.FirstOrDefaultAsync(m => m.ProjectId == projectId && m.UserId == userId);

            if (member == null) return NotFound($"User {userId} is not a member of project {projectId}.");

            if (updateMember.Role != ProjectRole.Admin && member.Role == ProjectRole.Admin && await IsLastAdminAsync(projectId, userId)) return BadRequest("Cannot demote the last admin of a project.");

            member.Role = updateMember.Role;
            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> RemoveMember(int projectId, int userId)
        {
            if (!await access.HasMinimumRoleAsync(projectId, User.GetUserId(), ProjectRole.Admin)) return Forbid();

            var member = await dbContext.projectMembers.FirstOrDefaultAsync(m => m.ProjectId == projectId && m.UserId == userId);

            if (member == null) return NotFound($"User {userId} is not a member of project {projectId}.");

            if (member.Role == ProjectRole.Admin && await IsLastAdminAsync(projectId, userId)) return BadRequest("Cannot remove the last admin of a project.");

            dbContext.projectMembers.Remove(member);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        private async Task<bool> IsLastAdminAsync(int projectId, int excludingUserId) =>
            !await dbContext.projectMembers.AnyAsync(m => m.ProjectId == projectId && m.Role == ProjectRole.Admin && m.UserId != excludingUserId);
    }
}
