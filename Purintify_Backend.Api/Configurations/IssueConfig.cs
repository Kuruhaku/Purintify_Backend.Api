using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class IssueConfig: IEntityTypeConfiguration<Issue>
    { 
        public void Configure(EntityTypeBuilder<Issue> builder)
        {
            builder.ToTable("issues");
            builder.HasKey(i => i.Id);

            builder.HasIndex(i => i.IssueKey).IsUnique();
            builder.HasIndex(i => new { i.ProjectId, i.IssueKey }).IsUnique();
            builder.HasIndex(i => i.SprintId);
            builder.HasIndex(i => new { i.ProjectId, i.IssueType, i.SprintId });
            builder.HasIndex(i => i.ParentId);
            builder.HasIndex(i => new { i.BoardId, i.SprintId });

            builder.Property(i => i.IssueKey).HasMaxLength(30).IsRequired();
            builder.Property(i => i.Title).HasMaxLength(500).IsRequired();
            builder.Property(i => i.StoryPoints).HasColumnType("decimal(5,1)");

            builder.Property(i => i.IssueType).HasConversion<string>().HasMaxLength(20);
            builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(i => i.Priority).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(i => i.Project)
                .WithMany(p => p.Issues)
                .HasForeignKey(i => i.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(i => i.Board)
                .WithMany()
                .HasForeignKey(i => i.BoardId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Parent)
                .WithMany(i => i.Children)
                .HasForeignKey(i => i.ParentId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(i => i.Reporter)
                .WithMany(u => u.ReportedIssues)
                .HasForeignKey(i => i.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Assignee)
                .WithMany(u => u.AssignedIssues)
                .HasForeignKey(i => i.AssigneeId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(i => i.Team)
                .WithMany(t => t.Issues)
                .HasForeignKey(i => i.TeamId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(i => i.Sprint)
                .WithMany(s => s.Issues)
                .HasForeignKey(i => i.SprintId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
