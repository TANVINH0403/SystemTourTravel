using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.AccessControl;

public sealed class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
{
    public void Configure(EntityTypeBuilder<UserPermission> builder)
    {
        builder.ToTable("UserPermissions", "dbo");

        builder.HasKey(userPermission => new { userPermission.UserId, userPermission.PermissionId });

        builder.Property(userPermission => userPermission.CreatedAt)
            .HasColumnName("Create_At")
            .IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(userPermission => userPermission.UserId);

        builder.HasOne<Permission>()
            .WithMany()
            .HasForeignKey(userPermission => userPermission.PermissionId);
    }
}
