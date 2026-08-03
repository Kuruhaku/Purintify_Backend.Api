namespace Purintify_Backend.Api.Models
{
    public class Labels
    {
        public int Id { get; set; }
        
        public int ProjectId { get; set; }

        public string Name { get; set; } = null!;

        public Project Project { get; set; } = null!;

        public ICollection<IssueLabels> IssuesLabels { get; set; } = new List<IssueLabels>();
    }
}
