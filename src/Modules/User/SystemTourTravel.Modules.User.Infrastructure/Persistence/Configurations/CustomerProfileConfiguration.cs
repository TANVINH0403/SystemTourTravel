using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.User.Domain.Profiles;

namespace SystemTourTravel.Modules.User.Infrastructure.Persistence.Configurations;

public sealed class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfile> builder)
    {
        builder.ToTable("CustomerProfiles", "dbo");

        builder.HasKey(profile => profile.UserId)
            .HasName("PK_CustomerProfiles");

        builder.Property(profile => profile.FullName)
            .HasMaxLength(CustomerProfile.FullNameMaxLength)
            .IsRequired();

        builder.Property(profile => profile.DateOfBirth)
            .HasColumnType("date");

        builder.Property(profile => profile.AvatarUrl)
            .HasMaxLength(CustomerProfile.AvatarUrlMaxLength);

        builder.Property(profile => profile.Gender);

        builder.Property(profile => profile.Address)
            .HasMaxLength(CustomerProfile.AddressMaxLength);

        builder.Property(profile => profile.IdentityNumber)
            .HasMaxLength(CustomerProfile.IdentityNumberMaxLength)
            .IsUnicode(false);

        builder.HasIndex(profile => profile.IdentityNumber)
            .HasDatabaseName("UQ_CustomerProfiles_IdentityNumber")
            .IsUnique()
            .HasFilter("[IdentityNumber] IS NOT NULL");
    }
}
