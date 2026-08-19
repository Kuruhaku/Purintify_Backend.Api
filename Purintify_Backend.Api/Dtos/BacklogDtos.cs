using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Dtos;

public record BacklogDtos(
    int Id,
    string Name,
    string State,
    List<BackIssuesDtos> Issues,
    DateOnly? StartDate,
    DateOnly? EndDate
);

public record BackIssuesDtos(
   string IssueKey,
   IssueType IssueType,
   string Title,
   IssueStatus Status,
   IssuePriority? Priority, 
   string? AssigneeName,
   string? AssigneeInitials,
   string? AvatarColor,
   string? Team,
   string Sprint,
   decimal? StoryPoint,
   DateOnly? StartDate,
   DateOnly? DueDate
);

public record WorkTypePointsDtos();