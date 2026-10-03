using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Configurations.AccessControl;

public sealed class AccountRoleConfiguration : IEntityTypeConfiguration<AccountRole>
{
    public void Configure(EntityTypeBuilder<AccountRole> builder)
    {
        builder.ToTable("UserRoles", "dbo");

        builder.HasKey(accountRole => new { accountRole.AccountId, accountRole.RoleId });

        builder.Property(accountRole => accountRole.AccountId)
            .HasColumnName("UserId");

        builder.Property(accountRole => accountRole.CreatedAt)
            .HasColumnName("Create_At")
            .IsRequired();

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(accountRole => accountRole.AccountId);

        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(accountRole => accountRole.RoleId);
    }
}
