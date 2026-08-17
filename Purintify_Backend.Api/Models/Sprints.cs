using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace Purintify_Backend.Api.Models
{
    public class Sprints
    {
        public int Id { get; set; }
        
        public int BoardId { get; set; }

        public string Name { get; set; } = null!;

        public string? Goal { get; set; }

        public string State { get; set; } = null!;

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public DateOnly? CompleteDate { get; set; }

        public Boards Board { get; set; } = null!;

        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}
