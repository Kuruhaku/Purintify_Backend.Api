namespace Purintify_Backend.Api.Models
{
    public class Project
    {
        public int Id { get; set; }
        
        public required string ProjectKey { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public required string ProjectType { get; set; }

        public required int? LeadId { get; set; }

        public required int OwnerId { get; set; }

        public DateOnly CreatedAt { get; set; }

        public DateOnly UpdatedAt { get; set; }

        public User? Lead { get; set; }

        public User Owner { get; set; } = null!;

        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();

        public ICollection<Team> Teams { get; set; } = new List<Team>();

        public ICollection<Boards> Boards { get; set; } = new List<Boards>();

        public ICollection<Issue> Issues { get; set; } = new List<Issue>();

        public ICollection<Labels> Labels { get; set; } = new List<Labels>();
    }
}
