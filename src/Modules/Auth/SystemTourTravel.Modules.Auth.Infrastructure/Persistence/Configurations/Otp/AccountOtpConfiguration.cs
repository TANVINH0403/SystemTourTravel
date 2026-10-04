using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.Otp;

public sealed class AccountOtpConfiguration : IEntityTypeConfiguration<AccountOtp>
{
    public void Configure(EntityTypeBuilder<AccountOtp> builder)
    {
        builder.ToTable("UserOTPs", "dbo");

        builder.HasKey(accountOtp => accountOtp.Id);

        builder.Property(accountOtp => accountOtp.AccountId)
            .HasColumnName("UserId");

        builder.Property(accountOtp => accountOtp.Purpose)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(accountOtp => accountOtp.Email)
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(accountOtp => accountOtp.CodeHash)
            .HasMaxLength(256)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(accountOtp => accountOtp.ExpiresAt)
            .IsRequired();

        builder.Property(accountOtp => accountOtp.AttemptCount)
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(accountOtp => accountOtp.UsedAt)
            .IsConcurrencyToken();

        builder.Property(accountOtp => accountOtp.CreatedAt)
            .IsRequired();

        builder.HasIndex(accountOtp => new { accountOtp.Email, accountOtp.Purpose, accountOtp.ExpiresAt });

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(accountOtp => accountOtp.AccountId);
    }
}
