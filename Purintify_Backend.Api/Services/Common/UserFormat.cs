namespace Purintify_Backend.Api.Services.Common;

public static class UserFormat
{
    public static string? Initials(string? displayName) => displayName is null ? null 
        : string.Join("", displayName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2).Select(p => char.ToUpper(p[0])));
}