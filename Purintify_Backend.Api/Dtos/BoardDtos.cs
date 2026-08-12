using Purintify_Backend.Api.Models;
using SQLitePCL;

namespace Purintify_Backend.Api.Dtos;

public record IssueBoardDtos(
    int Id,
    string IssueKey,
    IssueType IssueType,
    string Title,
    IssueStatus Status,
    IssuePriority? Priority,
    string? Assignee,
    string? AvatarColor,
    string Sprint,
    decimal? StoryPoint,
    DateTime? StartDate,
    DateTime? DueDate
);

public record IssueTaskDtos(
    int Id,
    string IssueKey,
    IssueType IssueType,
    string Title,
    string? Description,
    IssueStatus Status,
    IssuePriority? Priority,
    string? Reporter,
    string? Assignee,
    string? Team,
    string Sprint,
    List<IssueSubTaskDtos> SubTasks,
    decimal? StoryPoint,
    DateTime? StartDate,
    DateTime? DueDate
);

public record IssueSubTaskDtos(
    string IssueKey,
    string Title,
    IssueStatus Status,
    IssuePriority? Priority,
    string? Assignee,
    string? AvatarColor
);