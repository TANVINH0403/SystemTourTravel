using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.AccessControl;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles", "dbo");

        builder.HasKey(role => role.Id);

        builder.Property(role => role.Code)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(role => role.Code)
            .IsUnique();

        builder.Property(role => role.RoleName)
            .HasColumnName("Role_Name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(role => role.Description)
            .HasMaxLength(255);

        builder.Property(role => role.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(role => role.IsSystem)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(role => role.Version)
            .HasDefaultValue(0)
            .IsConcurrencyToken();
    }
}
