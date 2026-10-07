using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemTourTravel.Modules.User.Domain.Passengers;

namespace SystemTourTravel.Modules.User.Infrastructure.Persistence.Configurations;

public sealed class PassengerConfiguration : IEntityTypeConfiguration<Passenger>
{
    public void Configure(EntityTypeBuilder<Passenger> builder)
    {
        builder.ToTable("Passengers", "dbo");

        builder.HasKey(passenger => passenger.Id)
            .HasName("PK_Passengers");

        builder.Property(passenger => passenger.Id)
            .ValueGeneratedNever();

        builder.Property(passenger => passenger.UserId)
            .IsRequired();

        builder.Property(passenger => passenger.FullName)
            .HasMaxLength(Passenger.FullNameMaxLength)
            .IsRequired();

        builder.Property(passenger => passenger.DateOfBirth)
            .HasColumnType("date");

        builder.Property(passenger => passenger.Gender);

        builder.Property(passenger => passenger.IdentityNumber)
            .HasMaxLength(Passenger.IdentityNumberMaxLength)
            .IsUnicode(false);

        builder.Property(passenger => passenger.PhoneNumber)
            .HasMaxLength(Passenger.PhoneNumberMaxLength)
            .IsUnicode(false);

        builder.Property(passenger => passenger.Relationship)
            .HasMaxLength(Passenger.RelationshipMaxLength);

        builder.Property(passenger => passenger.CreatedAt)
            .HasColumnName("Created_At")
            .HasPrecision(0);

        builder.Property(passenger => passenger.UpdatedAt)
            .HasColumnName("Update_At")
            .HasPrecision(0);

        builder.Property(passenger => passenger.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(passenger => passenger.DeletedAt)
            .HasColumnName("Deleted_At")
            .HasPrecision(0);

        builder.HasIndex(passenger => new { passenger.UserId, passenger.IsDeleted })
            .HasDatabaseName("IX_Passengers_UserId_IsDeleted");
    }
}
