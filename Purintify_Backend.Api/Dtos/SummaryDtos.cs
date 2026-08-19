using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Dtos;

public record ProjectSummaryDtos(
    List<PriorityDtos> Priority,
    List<StatusDtos> Status,
    List<WorkTypeDtos> WorkType,
    List<TeamPercentageDtos> TeamWorkload
);

public record PriorityDtos(
   string Priority,
   int Count
);

public record StatusDtos(
    string Status,
    int Percentage,
    string Fill
);

public record WorkTypeDtos(
    string Type,
    int Percentage
);

public record TeamPercentageDtos(
    string Name,
    string Initials,
    int Percentage,
    string? Fill
);
