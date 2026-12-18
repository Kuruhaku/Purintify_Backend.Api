using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Dtos;

public record SprintSummaryDto(
    int Id,
    string Name,
    string State
);

public record BacklogDto(
    int Id,
    string Name,
    string State,
    List<BacklogIssueDto> Issues,
    DateOnly? StartDate,
    DateOnly? EndDate
);

public record BacklogIssueDto(
    int Id,
    string IssueKey,
    IssueType IssueType,
    string Title,
    IssueStatus Status,
    IssuePriority? Priority,
    int? AssigneeId,
    string? AssigneeName,
    string? AssigneeInitials,
    string? AvatarColor,
    string? Team,
    string Sprint,
    decimal? StoryPoint,
    DateOnly? StartDate,
    DateOnly? DueDate
);

public record CreateSprintDto(
    string Goal,
    DateOnly StartDate,
    DateOnly EndDate
);

public record UpdateSprintDto(
    string Goal,
    DateOnly StartDate,
    DateOnly EndDate
);

public record ShowSprintDto(
    int Id,
    int BoardId,
    string Name,
    string? Goal,
    string State,
    DateOnly? StartDate,
    DateOnly? EndDate,
    DateOnly? CompleteDate
);

public record BacklogResponseDto(
    List<BacklogDto> Sprints,
    List<BacklogIssueDto> Unassigned
);

public record CompleteSprintDto(
    string Action,
    int? TargetSprintId
);

public record SprintCompletionResultDto(
    int ClosedSprintId,
    string ClosedSprintName,
    int MovedIssueCount,
    int? NextSprintId,
    string? NextSprintName
);