using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class WorklogConfig: IEntityTypeConfiguration<Worklog>
    {
        public void Configure(EntityTypeBuilder<Worklog> builder)
        {
            builder.ToTable("worklogs");
            builder.HasKey(w => w.Id);

            builder.HasOne(w => w.Issue)
                .WithMany(i => i.Worklogs)
                .HasForeignKey(w => w.IssueId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(w => w.User)
                .WithMany(u => u.Worklogs)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
