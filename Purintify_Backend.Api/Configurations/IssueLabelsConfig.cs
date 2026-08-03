using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class IssueLabelsConfig: IEntityTypeConfiguration<IssueLabels>
    {
        public void Configure(EntityTypeBuilder<IssueLabels> builder)
        {
            builder.ToTable("issue_labels");

            builder.HasKey(il => new { il.IssueId, il.LabelId });

            builder.HasOne(il => il.Issue)
                .WithMany(i => i.IssueLabels)
                .HasForeignKey(il => il.IssueId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(il => il.Label)
                .WithMany(l => l.IssuesLabels)
                .HasForeignKey(il => il.LabelId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
