namespace Purintify_Backend.Api.Models
{
    public class IssueLabels
    {
        public int IssueId { get; set; }

        public int LabelId { get; set; }

        public Issue Issue { get; set; } = null!;

        public Labels Label { get; set; } = null!;
    }
}
