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

    public async Task<int> DeleteUnverifiedUsersBatchAsync(DateTime cuutOffTime, int batchSize, CancellationToken cancellationToken)
    {
        var expiredUserIds = await dbContext.Users
            .Where(u => !u.EmailVerified && u.CreatedAt <= cuutOffTime)
            .Select(u => u.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        if (!expiredUserIds.Any())
        {
            return 0;
        }

        // 2. Mở Transaction đảm bảo tính toàn vẹn (tất cả thành công hoặc rollback)
        using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {

            //Xóa vai trò của user trong bảng UserRoles
            await dbContext.UserRoles
                .Where(ur => expiredUserIds.Contains(ur.UserId))
                .ExecuteDeleteAsync(cancellationToken);

            //Xóa OTP của user trong bảng User
            var deleteUserCount = await dbContext.Users
                .Where(u => expiredUserIds.Contains(u.Id))
                .ExecuteDeleteAsync(cancellationToken);

            //Commit Transaction sau khi xóa thành công cả 2 bước
            await transaction.CommitAsync(cancellationToken);

            return deleteUserCount;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken); 
            throw;
        }
    }
}
