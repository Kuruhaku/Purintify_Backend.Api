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
    string? AssigneeName,
    string? AssigneeInitials,
    string? AvatarColor,
    string Sprint,
    decimal? StoryPoint,
    DateOnly? StartDate,
    DateOnly? DueDate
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
    int? ReporterId,
    string? Assignee,
    int? AssigneeId,
    string? Team,
    int? TeamId,
    string Sprint,
    int? SprintId,
    List<IssueSubTaskDtos> SubTasks,
    decimal? StoryPoints,
    DateOnly? StartDate,
    DateOnly? DueDate
);

public record IssueSubTaskDtos(
    string IssueKey,
    string Title,
    IssueStatus Status,
    IssuePriority? Priority,
    string? AssigneeName,
    string? AssigneeInitials,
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
    DateOnly? StartDate,
    DateOnly? DueDate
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
    DateOnly? StartDate,
    DateOnly? DueDate,
    DateOnly CreatedAt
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
    DateOnly? StartDate,
    DateOnly? DueDate
);