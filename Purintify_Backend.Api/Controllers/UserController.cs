using Microsoft.AspNetCore.Mvc;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Purintify_Backend.Api.Services;
using System.Runtime.InteropServices;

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
                AvatarColor = newUser.AvatarColor,
                IsActive = true,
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
            return Ok(new SuccessfulLoginDto(user.Id ,user.Email, user.DisplayName, user.AvatarColor, user.Initials, user.Username, token));
        }

        [HttpPut("edit")]
        public async Task<IActionResult> EditUser(UpdateUserDto updateUser, PurintifyContext dbContext)
        {
            var user = await dbContext.users.FirstOrDefaultAsync(u => u.Id == updateUser.Id);
            
            if (user == null)
            {
                return NotFound($"User {updateUser.Id} is not found");
            }

            user.Username = updateUser.UserName;
            user.DisplayName = updateUser.DisplayName;
            user.AvatarColor = updateUser.AvatarColor;

            await dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
