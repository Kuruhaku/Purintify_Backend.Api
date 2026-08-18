namespace Purintify_Backend.Api.Dtos;

public record CreateUserDtos(
    string Email,
    string Username,
    string Password,
    string DisplayName,
    string ImageUrl,
    string AvatarColor,
    Boolean IsActive
);

public record DisplayUserDtos(
    string Email,
    string Username,
    string DisplayName,
    string ImageUrl,
    string AvatarColor,
    string Initials,
    DateOnly CreatedAt
);
