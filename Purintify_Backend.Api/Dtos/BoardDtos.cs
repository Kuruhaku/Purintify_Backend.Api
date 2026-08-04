using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Dtos;

public record IssueBoard(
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
