using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.Otp;

public sealed class UserOtpConfiguration : IEntityTypeConfiguration<UserOtp>
{
    public void Configure(EntityTypeBuilder<UserOtp> builder)
    {
        builder.ToTable("UserOTPs", "dbo");

        builder.HasKey(userOtp => userOtp.Id);

        builder.Property(userOtp => userOtp.Purpose)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(userOtp => userOtp.Email)
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(userOtp => userOtp.CodeHash)
            .HasMaxLength(256)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(userOtp => userOtp.ExpiresAt)
            .IsRequired();

        builder.Property(userOtp => userOtp.AttemptCount)
            .IsRequired();

        builder.Property(userOtp => userOtp.CreatedAt)
            .IsRequired();

        builder.HasIndex(userOtp => new { userOtp.Email, userOtp.Purpose, userOtp.ExpiresAt });

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(userOtp => userOtp.UserId);
    }
}
