using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Dtos;

public record IssueBoardDtos(
    int Id,
    string Key,
    IssueType IssueType,
    string Title,
    IssueStatus Status,
    IssuePriority? Priority,
    string? Assignee,
    string Sprint,
    decimal? StoryPoint,
    DateTime? StartDate,
    DateTime? DueDate
);

public record IssueTaskDtos(
    int Id,
    string Key,
    IssueType IssueType,
    string Title,
    string? Description,
    IssueStatus Status,
    IssuePriority? Priority,
    string? Reporter,
    string? Assignee,
    string? Team,
    string Sprint,
    decimal? StoryPoint,
    DateTime? StartDate,
    DateTime? DueDate
);
