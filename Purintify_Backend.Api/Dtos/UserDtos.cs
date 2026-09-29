namespace Purintify_Backend.Api.Dtos;

public record UserSummaryDto(
    int Id,
    string DisplayName,
    string AvatarColor
);

public record CreateUserDto(
    string Email,
    string Username,
    string Password,
    string DisplayName,
    string AvatarColor
);

public record DisplayUserDto(
    string Email,
    string Username,
    string DisplayName,
    string AvatarColor,
    string Initials,
    DateOnly CreatedAt
);

public record UpdateUserDto(
    string UserName,
    string DisplayName,
    string AvatarColor
);

public record LoginRequestDto(
    string Email,
    string Password
);

public record SuccessfulLoginDto(
    int Id, 
    string Email,
    string DisplayName,
    string AvatarColor,
    string Initials,
    string Username,
    string Token
);