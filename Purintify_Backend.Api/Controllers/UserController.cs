using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Common;
using Purintify_Backend.Api.Services.Extension;
using Purintify_Backend.Api.Services.Projects;
using Purintify_Backend.Api.Services.Tokens;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class UserController(PurintifyContext dbContext, IPasswordHasher<User> hasher, IProjectAccessService access, IProjectQueries queries) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            var (p, size) = Paging.Normalize(page, pageSize);
            var query = dbContext.users.AsNoTracking().Where(u => u.IsActive);

            var total = await query.CountAsync();
            var users = await query.OrderBy(u => u.Id)
                .Skip((p - 1) * size).Take(size)
                .Select(u => new UserSummaryDto(u.Id, u.DisplayName, u.AvatarColor))
                .ToListAsync();

            Response.Headers["X-Total-Count"] = total.ToString();

            return Ok(users);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchUsers([FromQuery] string query, [FromQuery] int limit = 10)
        {
            var q = query?.Trim() ?? "";

            if (q.Length < 2) return Ok(Array.Empty<UserSummaryDto>());

            if (q.Length > 50) q = q[..50];

            var escaped = q.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

            var take = Math.Clamp(limit, 1, 25);

            var users = await dbContext.users.AsNoTracking()
                .Where(u => u.IsActive && (
                    EF.Functions.ILike(u.DisplayName, $"%{escaped}%", "\\") ||
                    EF.Functions.ILike(u.Username, $"{escaped}%", "\\") ||
                    EF.Functions.ILike(u.Email, $"{escaped}%", "\\")))
                .OrderBy(u => u.DisplayName)
                .Take(take)
                .Select(u => new UserSummaryDto(u.Id, u.DisplayName, u.AvatarColor))
                .ToListAsync();

            return Ok(users);
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("register")]
        public async Task<IActionResult> CreateUser(CreateUserDto newUser)  
        {
            var taken = await dbContext.users.AsNoTracking()
                .Where(u => u.Email == newUser.Email || u.Username == newUser.Username)
                .Select(u => new { u.Email, u.Username })
                .ToListAsync();

            if (taken.Any(u => u.Email == newUser.Email)) return Conflict("Email is already registered.");
            
            if (taken.Any(u => u.Username == newUser.Username)) return Conflict("Username is already taken.");

            var user = new User
            {
                Email = newUser.Email,
                Username = newUser.Username,
                PasswordHash = "",
                DisplayName = newUser.DisplayName,
                AvatarColor = newUser.AvatarColor,
                IsActive = true,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            user.PasswordHash = hasher.HashPassword(user, newUser.Password);   

            try
            {
                dbContext.users.Add(user);
                await dbContext.SaveChangesAsync();
            }
            
            catch (DbUpdateException)   
            {
                return Conflict("Email or username is already taken.");
            }

            return StatusCode(StatusCodes.Status201Created, new DisplayUserDto(user.Email, user.Username, user.DisplayName, user.AvatarColor, user.Initials, user.CreatedAt));
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("login")]
        public async Task<IActionResult> LoginUser(LoginRequestDto request, ITokenService tokenSerivce)
        {
            var user = await dbContext.users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user is null || !user.IsActive || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid email or password.");
            }

            var token = tokenSerivce.GenerateToken(user);
            return Ok(new SuccessfulLoginDto(user.Id ,user.Email, user.DisplayName, user.AvatarColor, user.Initials, user.Username, token));
        }

        [HttpPut("edit")]
        public async Task<IActionResult> EditUser(UpdateUserDto updateUser)
        {
            var userId = User.GetUserId();

            var user = await dbContext.users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user is null) return NotFound($"User {userId} is not found");

            user.Username = updateUser.UserName;
            user.DisplayName = updateUser.DisplayName;
            user.AvatarColor = updateUser.AvatarColor;
            user.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

            try { await dbContext.SaveChangesAsync(); }
            catch (DbUpdateException) { return Conflict("Username is already taken."); }

            return NoContent();
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser()
        {
            var userId = User.GetUserId();

            await using var tx = await dbContext.Database.BeginTransactionAsync();

            var rows = await dbContext.users.Where(u => u.Id == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, false));
            if (rows == 0) return NotFound($"User {userId} is not found");

            await dbContext.projectMembers.Where(m => m.UserId == userId).ExecuteDeleteAsync();
            await tx.CommitAsync();

            await access.InvalidateUserAsync(userId);
            await queries.InvalidateProjectListsAsync();
            return NoContent();
        }
    }
}
