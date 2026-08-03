using Microsoft.EntityFrameworkCore.Metadata;

namespace Purintify_Backend.Api.Models
{
    public class IssueHistory
    {
        public int Id { get; set; }

        public int IssueId { get; set; }

        public int ChangedById { get; set; }

        public string Fieldname { get; set; } = null!;

        public string? OldValue { get; set; }

        public string? NewValue { get; set; }

        public DateTime ChangedAt { get; set; }

        public Issue Issue { get; set; } = null!;

        public User ChangedBy { get; set; } = null!;
    }
}
