using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.Users;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", "dbo");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Email)
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(user => user.EmailVerified)
            .IsRequired();

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.Property(user => user.PasswordHash)
            .HasMaxLength(500)
            .IsUnicode(false);

        builder.Property(user => user.PhoneNumber)
            .HasMaxLength(15)
            .IsUnicode(false);

        builder.Property(user => user.Status)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(user => user.CreatedAt)
            .HasColumnName("Created_At")
            .IsRequired();

        builder.Property(user => user.UpdatedAt)
            .HasColumnName("Update_At");

        builder.Property(user => user.IsDeleted)
            .IsRequired();

        builder.Property(user => user.DeletedAt)
            .HasColumnName("Deleted_At");
    }
}
