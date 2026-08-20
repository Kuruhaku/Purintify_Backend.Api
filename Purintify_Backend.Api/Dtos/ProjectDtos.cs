using Microsoft.EntityFrameworkCore.Metadata;

namespace Purintify_Backend.Api.Dtos;

public record ProjectDtos(
    int Id,
    string ProjectKey,
    string Name,
    List<BoardSummaryDtos> Boards
);

public record CreateProjectDto(
    string ProjectKey,
    string Name,
    string Description,
    string ProjectType,
    int LeadId,
    int OwnerId
);

public record ShowProjectDto(
    int Id,
    string ProjectKey,
    string Name,
    string Description,
    string ProjectType,
    int LeadId,
    int OwnerId,
    DateOnly CreatedAt
);

public record UpdateProjectDto(
    string Name,
    string Description,
    string ProjectType,
    DateOnly UpdatedAt
);

public record BoardSummaryDtos(
    int Id,
    string Name
);

public record AllUsersDtos(
    int Id,
    string DisplayName,
    string AvatarColor
);

public record AllSprintDtos(
    int Id,
    string Name
);

public record AllTeamDtos(
    int Id, 
    string Name
);