using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class ProjectConfig: IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("projects");
            builder.HasKey(p => p.Id);

            builder.HasIndex(p => p.ProjectKey).IsUnique();
            builder.Property(p => p.ProjectKey).HasMaxLength(20).IsRequired();
            builder.Property(p => p.Name).HasMaxLength(225).IsRequired();

            builder.HasOne(p => p.Owner)
                .WithMany()
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Lead)
                .WithMany()
                .HasForeignKey(p => p.LeadId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
