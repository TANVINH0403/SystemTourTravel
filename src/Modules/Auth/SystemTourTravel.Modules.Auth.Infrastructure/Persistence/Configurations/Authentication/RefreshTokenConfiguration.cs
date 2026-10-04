using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.Authentication;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens", "dbo");

        builder.HasKey(refreshToken => refreshToken.Id);

        builder.Property(refreshToken => refreshToken.TokenHash)
            .HasMaxLength(256)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(refreshToken => refreshToken.TokenHash)
            .IsUnique();

        builder.Property(refreshToken => refreshToken.JwtId)
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(refreshToken => refreshToken.ExpiresAt)
            .IsRequired();

        builder.Property(refreshToken => refreshToken.CreatedAt)
            .IsRequired();

        builder.Property(refreshToken => refreshToken.IsUsed)
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(refreshToken => refreshToken.IsRevoked)
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(refreshToken => refreshToken.ReplacedByTokenHash)
            .HasMaxLength(256)
            .IsUnicode(false);

        builder.Property(refreshToken => refreshToken.AccountId)
            .HasColumnName("UserId");

        builder.HasIndex(refreshToken => new { refreshToken.AccountId, refreshToken.IsRevoked });

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(refreshToken => refreshToken.AccountId);
    }
}
