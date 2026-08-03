namespace Purintify_Backend.Api.Models
{
    public class Team
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }

        public string Name { get; set; } = null!;

        public Project Project { get; set; } = null!;

        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();

        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}
