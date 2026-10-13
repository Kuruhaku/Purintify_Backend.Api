using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class UserController(PurintifyContext dbContext, IPasswordHasher<User> hasher) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await dbContext.users.AsNoTracking()
            .Select(u => new UserSummaryDto(
                u.Id,
                u.DisplayName,
                u.AvatarColor
            )).ToListAsync();

            return users is null ? NotFound("No users present in the database") : Ok(users);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchUsers([FromQuery] string query, [FromQuery] int limit = 10)
        {
            if (string.IsNullOrWhiteSpace(query)) return Ok(Array.Empty<UserSummaryDto>());

            var take = Math.Clamp(limit, 1, 25);

            var users = await dbContext.users
                .AsNoTracking()
                .Where(u => u.IsActive && (
                    EF.Functions.Like(u.DisplayName, $"%{query}%") ||
                    EF.Functions.Like(u.Email, $"%{query}%") ||
                    EF.Functions.Like(u.Username, $"%{query}%")))
                .OrderBy(u => u.DisplayName)
                .Take(take)
                .Select(u => new UserSummaryDto(u.Id, u.DisplayName, u.AvatarColor))
                .ToListAsync();

            return Ok(users);
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> CreateUser(CreateUserDto newUser)  
        {
            if (await dbContext.users.AnyAsync(u => u.Email == newUser.Email))
            {
                return Conflict("Email is already registered.");
            }

            if (await dbContext.users.AnyAsync(u => u.Username == newUser.Username))
            {
                return Conflict("Username is already taken.");
            }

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

            dbContext.users.Add(user);
            await dbContext.SaveChangesAsync();

            var response = new DisplayUserDto(
                user.Email,
                user.Username,
                user.DisplayName,
                user.AvatarColor,
                user.Initials,
                user.CreatedAt
            );

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [AllowAnonymous]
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
        public async Task<IActionResult> EditUser(UpdateUserDto updateUser, PurintifyContext dbContext)
        {
            var userId = int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

            var user = await dbContext.users.FirstOrDefaultAsync(u => u.Id == userId);
            
            if (user is null)
            {
                return NotFound($"User {userId} is not found");
            }

            user.Username = updateUser.UserName;
            user.DisplayName = updateUser.DisplayName;
            user.AvatarColor = updateUser.AvatarColor;

            await dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser()
        {
            var userId = int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

            var user = await dbContext.users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user is null)
            {
                return NotFound($"User {userId} is not found");
            }

            dbContext.users.Remove(user);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
