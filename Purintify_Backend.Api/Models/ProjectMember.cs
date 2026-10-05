namespace Purintify_Backend.Api.Models
{
    public enum ProjectRole { Viewer = 0, Member = 1, Admin = 2 }

    public class ProjectMember
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }

        public int UserId { get; set; }

        public ProjectRole Role { get; set; }

        public int? TeamId { get; set; }

        public DateOnly JoinedAt { get; set; }

        public Project Project { get; set; } = null!;

        public User User { get;  set; } = null!;

        public Team? Team { get; set; }
    }
}
