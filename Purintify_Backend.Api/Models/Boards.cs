namespace Purintify_Backend.Api.Models
{
    public class Boards
    {
        public int Id { get; set; }

        public int ProjectId { get; set; }

        public string Name { get; set; } = null!;
        
        public string BoardType { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public Project Project { get; set; } = null!;

        public ICollection<Sprints> Sprints { get; set; } = new List<Sprints>();
    }
}
