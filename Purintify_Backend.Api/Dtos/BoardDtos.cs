using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Purintify_Backend.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Purintify_Backend.Api.Dtos;

public record IssueBoardDto(
    int Id,
    string IssueKey,
    IssueType IssueType,
    string Title,
    IssueStatus Status,
    IssuePriority? Priority,
    int AssigneeId,
    string? AssigneeName,
    string? AssigneeInitials,
    string? AvatarColor,
    string Sprint,
    decimal? StoryPoint,
    DateOnly? StartDate,
    DateOnly? DueDate
);

public record IssueDetailsDto(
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
    int? ParentId, 
    string? ParentIssueKey,
    string? ParentTitle,
    List<IssueSubTaskDto> SubTasks,
    decimal? StoryPoints,
    DateOnly? StartDate,
    DateOnly? DueDate
);

public record IssueSubTaskDto(
    string IssueKey,
    string Title,
    IssueStatus Status,
    IssuePriority? Priority,
    string? AssigneeName,
    string? AssigneeInitials,
    string? AvatarColor
);

public record CreateIssueDto(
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

public record ShowIssueDto(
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

public record UpdateIssueDto(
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

public record CreateBoardDto(
    string BoardType,
    string Name
);

public record ShowBoardDto(
    int Id,
    string BoardType,
    string Name,
    int ProjectId,
    DateOnly CreatedAt
);

public record UpdateBoardDto(
    string BoardType, 
    string Name
);