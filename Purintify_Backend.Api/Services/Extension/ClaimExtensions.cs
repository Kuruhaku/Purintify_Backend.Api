using Microsoft.AspNetCore.Authorization.Infrastructure;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Purintify_Backend.Api.Services.Extension
{
    public static class ClaimExtensions
    {
        public static int GetUserId(this ClaimsPrincipal user) => int.TryParse(user.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id)
            ? id : throw new UnauthorizedAccessException("Missing or invalid user id claims.");
    }
}
