using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class SprintConfig : IEntityTypeConfiguration<Sprints>
    {
        public void Configure(EntityTypeBuilder<Sprints> builder)
        {
            builder.ToTable("sprints");
            builder.HasIndex(s => new { s.BoardId, s.State });

            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name).HasMaxLength(255).IsRequired();
            builder.Property(s => s.State).HasMaxLength(20).IsRequired();

            builder.HasOne(s => s.Board)
                .WithMany(b => b.Sprints)
                .HasForeignKey(s => s.BoardId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
