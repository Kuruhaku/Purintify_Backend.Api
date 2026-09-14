using Microsoft.AspNetCore.Mvc;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Services;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class UserController : Controller
    {
        [HttpPost("register")]
        public async Task<IActionResult> CreateUser(CreateUserDtos newUser, PurintifyContext dbContext)  
        {
            var user = new User
            {
                Email = newUser.Email,
                Username = newUser.Username,
                PasswordHash = "",
                DisplayName = newUser.DisplayName,
                ImageUrl = newUser.ImageUrl,
                AvatarColor = newUser.AvatarColor,
                IsActive = newUser.IsActive,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, newUser.Password);

            dbContext.users.Add(user);
            await dbContext.SaveChangesAsync();

            var response = new DisplayUserDtos(
                user.Email,
                user.Username,
                user.DisplayName,
                user.ImageUrl,
                user.AvatarColor,
                user.Initials,
                user.CreatedAt
            );

            return CreatedAtAction(nameof(CreateUser), new { id = user.Id}, response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser(LoginRequestDto request, ITokenService tokenSerivce, PurintifyContext dbContext)
        {
            var user = await dbContext.users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user is null)
            {
                return Unauthorized("Invalid email or passowrd");
            }

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid email or passowrd");
            }

            var token = tokenSerivce.GenerateToken(user);
            return Ok(new SuccessfulLoginDto(user.Id ,user.Email, user.DisplayName, user.AvatarColor, user.Initials, token));
        }
    }
}
