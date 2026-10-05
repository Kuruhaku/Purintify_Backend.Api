using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class LabelConfig : IEntityTypeConfiguration<Labels>
    {
        public void Configure(EntityTypeBuilder<Labels> builder)
        {
            builder.ToTable("labels");
            builder.HasKey(l => l.Id);
            builder.HasIndex(l => new { l.ProjectId, l.Name }).IsUnique();
            builder.Property(l => l.Name).HasMaxLength(100).IsRequired();

            builder.HasOne(l => l.Project)
                .WithMany(p => p.Labels)
                .HasForeignKey(l => l.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
