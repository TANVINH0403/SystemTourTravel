using SystemTourTravel.Modules.Auth.Application.Abstractions;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories;

public sealed class UserRoleRepository(AuthDbContext dbContext) : IUserRoleRepository
{
    public void Add(UserRole userRole)
    {
        dbContext.UserRoles.Add(userRole);
    }
}
