using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Otp;

public sealed class AccountOtpRepository(AuthDbContext dbContext) : IAccountOtpRepository
{
    public Task<AccountOtp?> GetLatestUnusedRegisterOtpByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return GetLatestUnusedOtpByEmailAndPurposeAsync(email, AccountOtpPurposes.Register, cancellationToken);
    }

    public Task<AccountOtp?> GetLatestUnusedResetPasswordOtpByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return GetLatestUnusedOtpByEmailAndPurposeAsync(email, AccountOtpPurposes.ResetPassword, cancellationToken);
    }

    public Task AddAsync(AccountOtp accountOtp, CancellationToken cancellationToken)
    {
        dbContext.AccountOtps.Add(accountOtp);
        return Task.CompletedTask;
    }
    
    public Task IncreaseAttemptAsync(AccountOtp accountOtp, CancellationToken cancellationToken)
    {
        accountOtp.IncreaseAttempt();
        return Task.CompletedTask;
    }

    public Task MarkUsedAsync(AccountOtp accountOtp, DateTime utcNow, CancellationToken cancellationToken)
    {
        accountOtp.MarkUsed(utcNow);
        return Task.CompletedTask;
    }

    public async Task RevokeAllAsync(
        Guid accountId,
        string email,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var activeOtps = await dbContext.AccountOtps
            .Where(accountOtp => accountOtp.AccountId == accountId && accountOtp.UsedAt == null)
            .ToArrayAsync(cancellationToken);

        foreach (var accountOtp in activeOtps)
        {
            accountOtp.MarkUsed(utcNow);
        }
    }

    private Task<AccountOtp?> GetLatestUnusedOtpByEmailAndPurposeAsync(
        string email,
        string purpose,
        CancellationToken cancellationToken)
    {
        return dbContext.AccountOtps
            .Where(accountOtp =>
                accountOtp.Email == email
                && accountOtp.Purpose == purpose
                && accountOtp.UsedAt == null)
            .OrderByDescending(accountOtp => accountOtp.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
