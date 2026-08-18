using Microsoft.AspNetCore.Mvc;
using Purintify_Backend.Api.Contexts;
using Purintify_Backend.Api.Dtos;
using Purintify_Backend.Api.Models;
using Microsoft.AspNetCore.Identity;
using SQLitePCL;

namespace Purintify_Backend.Api.Controllers
{
    [ApiController]
    [Route("api/User")]
    public class UserController : Controller
    {
        [HttpPost]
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
    }
}
