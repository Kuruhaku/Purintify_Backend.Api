namespace Purintify_Backend.Api.Dtos;

public record CreateUserDtos(
    string Email,
    string Username,
    string Password,
    string DisplayName,
    string AvatarColor,
    Boolean IsActive
);

public record UpdateUserDto(
    int Id,
    string UserName,
    string DisplayName,
    string AvatarColor
);

public record DisplayUserDtos(
    string Email,
    string Username,
    string DisplayName,
    string AvatarColor,
    string Initials,
    DateOnly CreatedAt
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