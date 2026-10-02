using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Accounts;

public sealed class AccountRepository(AuthDbContext dbContext) : IAccountRepository
{
    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return dbContext.Accounts.AnyAsync(
            account => account.Email == email,
            cancellationToken);
    }

    public Task<Account?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return dbContext.Accounts.SingleOrDefaultAsync(
            account => account.Email == email && !account.IsDeleted,
            cancellationToken);
    }

    public Task<Account?> GetByIdAsync(Guid accountId, CancellationToken cancellationToken)
    {
        return dbContext.Accounts.SingleOrDefaultAsync(
            account => account.Id == accountId && !account.IsDeleted,
            cancellationToken);
    }

    public Task<Account?> GetByIdIncludingDeletedAsync(Guid accountId, CancellationToken cancellationToken)
    {
        return dbContext.Accounts.SingleOrDefaultAsync(
            account => account.Id == accountId,
            cancellationToken);
    }

    public Task<Account?> GetByIdAndEmailAsync(Guid accountId, string email, CancellationToken cancellationToken)
    {
        return dbContext.Accounts.SingleOrDefaultAsync(
            account => account.Id == accountId && account.Email == email && !account.IsDeleted,
            cancellationToken);
    }

    public void Add(Account account)
    {
        dbContext.Accounts.Add(account);
    }

    public async Task<int> DeleteUnverifiedAccountsBatchAsync(
        DateTime cutoffTime,
        int batchSize,
        CancellationToken cancellationToken)
    {
        var expiredAccountIds = await dbContext.Accounts
            .Where(account => !account.IsDeleted && !account.EmailVerified && account.CreatedAt <= cutoffTime)
            .Select(account => account.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        if (expiredAccountIds.Count == 0)
        {
            return 0;
        }

        // 2. Mở Transaction đảm bảo tính toàn vẹn (tất cả thành công hoặc rollback)
        using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {

            //Xóa vai trò của user trong bảng UserRoles
            await dbContext.AccountRoles
                .Where(accountRole => expiredAccountIds.Contains(accountRole.AccountId))
                .ExecuteDeleteAsync(cancellationToken);

            //Xóa OTP của user trong bảng User
            var deletedAccountCount = await dbContext.Accounts
                .Where(account => expiredAccountIds.Contains(account.Id))
                .ExecuteDeleteAsync(cancellationToken);

            //Commit Transaction sau khi xóa thành công cả 2 bước
            await transaction.CommitAsync(cancellationToken);

            return deletedAccountCount;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken); 
            throw;
        }
    }
}
