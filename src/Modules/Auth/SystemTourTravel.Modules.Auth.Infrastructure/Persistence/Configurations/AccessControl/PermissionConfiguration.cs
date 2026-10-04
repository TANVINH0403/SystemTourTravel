using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.AccessControl;

public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permissions", "dbo");

        builder.HasKey(permission => permission.Id);

        builder.Property(permission => permission.Code)
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(permission => permission.Code)
            .IsUnique();

        builder.Property(permission => permission.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(permission => permission.Group)
            .HasColumnName("Group")
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(permission => permission.Description)
            .HasMaxLength(255);

        builder.Property(permission => permission.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(permission => permission.IsSystem)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(permission => permission.Version)
            .HasDefaultValue(0)
            .IsConcurrencyToken();
    }
}
