namespace Purintify_Backend.Api.Models
{
    public enum IssueType { Epic, Story, Task, Bug, Subtask }
    public enum IssueStatus { Todo, InProgress, InReview, Done }
    public enum IssuePriority { Lowest, Low, Medium, High, Highest }

    public class Issue
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }

        public int? BoardId { get; set; }

        public string IssueKey { get; set; } = null!;

        public IssueType IssueType { get; set; }

        public int? ParentId { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public IssueStatus Status { get; set; }
        
        public IssuePriority? Priority { get; set; }

        public int? ReporterId { get; set; }

        public int? AssigneeId { get; set; }

        public int? TeamId { get; set; }

        public int? SprintId { get; set; }

        public decimal? StoryPoints { get; set; }

        public DateOnly? StartDate { get; set; }
        
        public DateOnly? DueDate { get; set; }

        public DateOnly? ResolvedAt { get; set; }

        public DateOnly CreatedAt { get; set; }

        public DateOnly UpdateAt { get; set; }

        // Navigastion
        public Project Project { get; set; } = null!;

        public Boards? Board { get; set; }
        
        public Issue? Parent { get; set; }

        public ICollection<Issue> Children { get; set; } = new List<Issue>();

        public User? Reporter { get; set; } = null!;

        public User? Assignee { get; set; }

        public Team? Team { get; set; }

        public Sprints? Sprint { get; set; }

        public ICollection<IssueLabels> IssueLabels { get; set; } = new List<IssueLabels>();

        public ICollection<IssueHistory> History { get; set; } = new List <IssueHistory>();

        public ICollection<Worklog> Worklogs { get; set; } = new List<Worklog>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
