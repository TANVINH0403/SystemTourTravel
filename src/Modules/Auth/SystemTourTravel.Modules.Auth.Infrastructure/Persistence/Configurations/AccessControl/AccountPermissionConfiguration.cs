using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.AccessControl;

public sealed class AccountPermissionConfiguration : IEntityTypeConfiguration<AccountPermission>
{
    public void Configure(EntityTypeBuilder<AccountPermission> builder)
    {
        builder.ToTable("UserPermissions", "dbo");

        builder.HasKey(accountPermission => new { accountPermission.AccountId, accountPermission.PermissionId });

        builder.Property(accountPermission => accountPermission.AccountId)
            .HasColumnName("UserId");

        builder.Property(accountPermission => accountPermission.CreatedAt)
            .HasColumnName("Create_At")
            .IsRequired();

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(accountPermission => accountPermission.AccountId);

        builder.HasOne<Permission>()
            .WithMany()
            .HasForeignKey(accountPermission => accountPermission.PermissionId);
    }
}
