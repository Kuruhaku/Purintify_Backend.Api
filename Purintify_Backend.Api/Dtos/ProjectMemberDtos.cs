using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Dtos;

public record ProjectMemberDto(
    int Id,
    int UserId,
    string DisplayName,
    string AvatarColor,
    int? TeamId,
    string? TeamName,
    ProjectRole Role
);

public record AddMemberDto(
    int UserId,
    ProjectRole Role,
    int? TeamId
);

public record UpdateMemeberRoleDto(
    ProjectRole Role
);
