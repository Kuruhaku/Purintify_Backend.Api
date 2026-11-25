using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class ProjectMemberConfig: IEntityTypeConfiguration<ProjectMember>
    {
        public void Configure(EntityTypeBuilder<ProjectMember> builder)
        {
            builder.ToTable("project_members");
            builder.HasKey(pm => pm.Id);

            builder.HasIndex(pm => new { pm.ProjectId, pm.UserId }).IsUnique();
            builder.HasIndex(pm => new { pm.ProjectId, pm.Role });

            builder.Property(pm => pm.Role).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(pm => pm.Project)
                .WithMany(p => p.Members)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pm => pm.User)
                .WithMany(u => u.ProjectMemberships)
                .HasForeignKey(pm => pm.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pm => pm.Team)
                .WithMany(t => t.Members)
                .HasForeignKey(pm => pm.TeamId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
