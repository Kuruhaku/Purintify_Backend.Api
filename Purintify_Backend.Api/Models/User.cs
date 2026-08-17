using System.ComponentModel.DataAnnotations.Schema;

namespace Purintify_Backend.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        public required string Email { get; set; }

        public required string Username { get; set; }

        public required string PasswordHash { get; set; }

        public required string DisplayName { get; set; }

        public string? ImageUrl { get; set; }

        public required string AvatarColor { get; set; } = "#64748B";

        public Boolean IsActive { get; set; } = true;

        public DateOnly CreatedAt { get; set; }

        public DateOnly UpdatedAt { get; set; }

        public ICollection<ProjectMember> ProjectMemberships { get; set; } = new List<ProjectMember>();

        public ICollection<Issue> ReportedIssues { get; set; } = new List<Issue>();

        public ICollection<Issue> AssignedIssues { get; set; } = new List<Issue>();

        public ICollection<Worklog> Worklogs { get; set; } = new List<Worklog>();

        [NotMapped]
        public string Initials => string.Join("", DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(part => char.ToUpper(part[0])));
    }
}
