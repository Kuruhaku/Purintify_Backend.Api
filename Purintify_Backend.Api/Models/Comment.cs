namespace Purintify_Backend.Api.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public int IssueId { get; set; }

        public int AuthorId { get; set; }

        public int? ParentId { get; set; }

        public string Body { get; set; } = null!;

        public bool isEdited { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public Issue Issue { get; set; } = null!;

        public Comment? Parent {  get; set; }

        public User Author { get; set; } = null!;

        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}
