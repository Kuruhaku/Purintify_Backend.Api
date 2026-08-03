namespace Purintify_Backend.Api.Models
{
    public class ProjectMember
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }

        public int UserId { get; set; }

        public string Role { get; set; } = null!;

        public int? TeamId { get; set; }

        public DateTime JoinedAt { get; set; }

        public Project Project { get; set; } = null!;

        public User User { get;  set; } = null!;

        public Team? Team { get; set; }
    }
}
