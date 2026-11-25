using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purintify_Backend.Api.Models;

namespace Purintify_Backend.Api.Configurations
{
    public class UserConfig: IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");
            builder.HasKey(u => u.Id);
            builder.HasIndex(u => u.DisplayName);

            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Username).IsUnique();

            builder.Property(u => u.Email).HasMaxLength(255).IsRequired();
            builder.Property(u => u.Username).HasMaxLength(255).IsRequired();
            builder.Property(u => u.PasswordHash).IsRequired();
        }
    }
}
