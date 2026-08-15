using Microsoft.EntityFrameworkCore.Metadata;

namespace Purintify_Backend.Api.Dtos;

public record ProjectDtos(
    int Id,
    string ProjectKey,
    string Name,
    List<BoardSummaryDtos> Boards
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