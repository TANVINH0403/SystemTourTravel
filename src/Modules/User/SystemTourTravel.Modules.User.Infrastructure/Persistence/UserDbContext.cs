using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.User.Domain.Passengers;
using SystemTourTravel.Modules.User.Domain.Profiles;

namespace SystemTourTravel.Modules.User.Infrastructure.Persistence;

public sealed class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
{
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();

    public DbSet<Passenger> Passengers => Set<Passenger>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserDbContext).Assembly);
    }
}
