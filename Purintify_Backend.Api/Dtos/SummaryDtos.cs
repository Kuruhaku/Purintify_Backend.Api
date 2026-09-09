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