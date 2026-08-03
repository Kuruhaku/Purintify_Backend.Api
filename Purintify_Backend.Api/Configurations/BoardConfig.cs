using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class BoardConfig: IEntityTypeConfiguration<Boards>
    {
        public void Configure(EntityTypeBuilder<Boards> builder)
        {
            builder.ToTable("boards");
            builder.HasKey(b =>  b.Id);
            builder.Property(b => b.Name).HasMaxLength(255).IsRequired();

            builder.HasOne(b => b.Project)
                .WithMany(p => p.Boards)
                .HasForeignKey(b => b.ProjcetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
