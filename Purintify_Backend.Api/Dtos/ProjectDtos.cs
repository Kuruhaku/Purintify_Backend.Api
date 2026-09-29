namespace Purintify_Backend.Api.Dtos;

public record ProjectDto(
    int Id,
    string ProjectKey,
    string Name,
    List<BoardSummaryDto> Boards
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

public record BoardSummaryDto(
    int Id,
    string Name
);