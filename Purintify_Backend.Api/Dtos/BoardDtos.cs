using Purintify_Backend.Api.Models;
using SQLitePCL;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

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

public record CreateIssueDtos(
    IssueType IssueType,
    int? ParentId,
    [Required] string Title,
    string? Description,
    [Required] IssueStatus Status,
    IssuePriority? Priority,
    int ReporterId,
    int? AssigneeId,
    int? TeamId,
    int? StoryPoints,
    int SprintId,
    DateTime? StartDate,
    DateTime? DueDate
);

public record IssueCreatedDtos(
    int Id,
    string IssueKey,
    IssueType IssueType,
    int? ParentId,
    string Title,
    string? Description,
    IssueStatus Status,
    IssuePriority? Priority,
    int ReporterId,
    int? AssigneeId,
    int? TeamId,
    int? SprintId,
    decimal? StoryPoints,
    DateTime? StartDate,
    DateTime? DueDate,
    DateTime CreatedAt
);

public record UpdateIssueDtos(
    IssueType IssueType,
    int? ParentId,
    string Title,
    string? Description,
    IssueStatus Status,
    IssuePriority? Priority,
    int ReporterId,
    int? AssigneeId,
    int? TeamId,
    int? SprintId,
    decimal? StoryPoints,
    DateTime? StartDate,
    DateTime? DueDate
);