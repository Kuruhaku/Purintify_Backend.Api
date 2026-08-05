using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Dtos;

public record BacklogDtos(
    int Id,
    string Name,
    string State,
    List<IssuesDtos> Issues,
    DateTime? StartDate,
    DateTime? EndDate
);

public record IssuesDtos(
   string Key,
   IssueType IssueType,
   string Title,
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

public record WorkTypePointsDtos();