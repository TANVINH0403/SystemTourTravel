using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.Accounts;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Users", "dbo");

        builder.HasKey(account => account.Id);

        builder.Property(account => account.Email)
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(account => account.EmailVerified)
            .IsRequired();

        builder.HasIndex(account => account.Email)
            .IsUnique();

        builder.Property(account => account.PasswordHash)
            .HasMaxLength(500)
            .IsUnicode(false);

        builder.Property(account => account.PhoneNumber)
            .HasMaxLength(15)
            .IsUnicode(false);

        builder.Property(account => account.Status)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(account => account.CreatedAt)
            .HasColumnName("Created_At")
            .IsRequired();

        builder.Property(account => account.UpdatedAt)
            .HasColumnName("Update_At");

        builder.Property(account => account.IsDeleted)
            .IsRequired();

        builder.Property(account => account.Version)
            .HasDefaultValue(0)
            .IsConcurrencyToken();

        builder.Property(account => account.DeletedAt)
            .HasColumnName("Deleted_At");

        builder.Property(account => account.DeletedByAccountId);

        builder.Property(account => account.DeletionReason)
            .HasMaxLength(500);
    }
}
