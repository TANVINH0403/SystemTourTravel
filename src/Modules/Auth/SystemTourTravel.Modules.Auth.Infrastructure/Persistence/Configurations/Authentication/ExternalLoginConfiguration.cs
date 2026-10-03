using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.Authentication;

public sealed class ExternalLoginConfiguration : IEntityTypeConfiguration<ExternalLogin>
{
    public void Configure(EntityTypeBuilder<ExternalLogin> builder)
    {
        builder.ToTable("ExternalLogins", "dbo");

        builder.HasKey(externalLogin => externalLogin.Id);

        builder.Property(externalLogin => externalLogin.Provider)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(externalLogin => externalLogin.ProviderUserId)
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(externalLogin => externalLogin.ProviderEmail)
            .HasMaxLength(255)
            .IsUnicode(false);

        builder.Property(externalLogin => externalLogin.ProviderEmailVerified)
            .IsRequired();

        builder.Property(externalLogin => externalLogin.CreatedAt)
            .IsRequired();

        builder.HasIndex(externalLogin => new { externalLogin.Provider, externalLogin.ProviderUserId })
            .IsUnique();

        builder.Property(externalLogin => externalLogin.AccountId)
            .HasColumnName("UserId");

        builder.HasIndex(externalLogin => externalLogin.AccountId);

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(externalLogin => externalLogin.AccountId);
    }
}
