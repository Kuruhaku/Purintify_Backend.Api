using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Dtos;

public record ProjectSummaryDto(
    List<PriorityDto> Priority,
    List<StatusDto> Status,
    List<WorkTypeDto> WorkType,
    List<TeamPercentageDto> TeamWorkload
);

public record PriorityDto(
   string Priority,
   int Count
);

public record StatusDto(
    string Status,
    int Percentage,
    string Fill
);

public record WorkTypeDto(
    string Type,
    int Percentage
);

public record TeamPercentageDto(
    string Name,
    string Initials,
    int Percentage,
    string? Fill
);

public record IssueSpecificDto(
    int Id,
    string IssueKey,
    string Title,
    IssuePriority? Priority,
    IssueStatus? Status,
    IssueType? IssueType,
    int? ReporterId,
    string? ReporterName,
    string? ReporterInitials,
    string? ReporterColor,
    int? AssigneeId,
    string? AssigneeName,
    string? AssigneeInitials,
    string? AssigneeColor,
    DateOnly? StartDate,
    DateOnly? DueDate,
    DateOnly? ResolvedAt
);