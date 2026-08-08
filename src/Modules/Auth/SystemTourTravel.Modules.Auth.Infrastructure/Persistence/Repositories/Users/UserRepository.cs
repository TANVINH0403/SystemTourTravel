using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Users;

public sealed class UserRepository(AuthDbContext dbContext) : IUserRepository
{
    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return dbContext.Users.AnyAsync(
            user => user.Email == email && !user.IsDeleted,
            cancellationToken);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return dbContext.Users.SingleOrDefaultAsync(
            user => user.Email == email && !user.IsDeleted,
            cancellationToken);
    }

    public Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return dbContext.Users.SingleOrDefaultAsync(
            user => user.Id == userId && !user.IsDeleted,
            cancellationToken);
    }

    public Task<User?> GetByIdAndEmailAsync(Guid userId, string email, CancellationToken cancellationToken)
    {
        return dbContext.Users.SingleOrDefaultAsync(
            user => user.Id == userId && user.Email == email && !user.IsDeleted,
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<User>> GetUsersAsync(
        string? search,
        UserStatus? status,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Users
            .Where(user => !user.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLowerInvariant();
            query = query.Where(user => user.Email.Contains(normalizedSearch));
        }

        if (status is not null)
        {
            query = query.Where(user => user.Status == status);
        }

        return await query
            .OrderByDescending(user => user.CreatedAt)
            .ToArrayAsync(cancellationToken);
    }

    public void Add(User user)
    {
        dbContext.Users.Add(user);
    }
}
