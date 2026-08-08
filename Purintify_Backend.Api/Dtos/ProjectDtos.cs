namespace Purintify_Backend.Api.Dtos;

public record ProjectDtos(
    int Id,
    string Key,
    string Name,
    List<BoardSummaryDtos> Boards
);

public record BoardSummaryDtos(
    int Id,
    string Name
);