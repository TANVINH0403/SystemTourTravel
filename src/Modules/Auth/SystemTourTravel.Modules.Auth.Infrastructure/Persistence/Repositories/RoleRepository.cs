using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories;

public sealed class RoleRepository(AuthDbContext dbContext) : IRoleRepository
{
    public Task<Role?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return dbContext.Roles.SingleOrDefaultAsync(
            role => role.Code == code,
            cancellationToken);
    }
}
