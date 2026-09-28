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
    int LeadId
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
    string ProjectType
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