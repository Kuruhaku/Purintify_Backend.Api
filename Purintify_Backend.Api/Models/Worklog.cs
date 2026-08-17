namespace Purintify_Backend.Api.Models
{
    public class Worklog
    {
        public int Id { get; set; }
        
        public int IssueId { get; set; }
        
        public int UserId { get; set; }

        public int TimeSpent { get; set; }

        public DateOnly StartedAt { get; set; }

        public string? Comment { get; set; }

        public Issue Issue { get; set; } = null!;

        public User User { get; set; } = null!; 
    }
}
