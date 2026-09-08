using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Otp;

public sealed class UserOtpRepository(AuthDbContext dbContext) : IUserOtpRepository
{
    public Task<UserOtp?> GetLatestUnusedRegisterOtpByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return GetLatestUnusedOtpByEmailAndPurposeAsync(email, "REGISTER", cancellationToken);
    }

    public Task<UserOtp?> GetLatestUnusedResetPasswordOtpByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return GetLatestUnusedOtpByEmailAndPurposeAsync(email, "RESET_PASSWORD", cancellationToken);
    }

    public Task AddAsync(UserOtp userOtp, CancellationToken cancellationToken)
    {
        dbContext.UserOtps.Add(userOtp);
        return Task.CompletedTask;
    }
    
    public Task IncreaseAttemptAsync(UserOtp userOtp, CancellationToken cancellationToken)
    {
        userOtp.IncreaseAttempt();
        return Task.CompletedTask;
    }

    public Task MarkUsedAsync(UserOtp userOtp, DateTime utcNow, CancellationToken cancellationToken)
    {
        userOtp.MarkUsed(utcNow);
        return Task.CompletedTask;
    }

    private Task<UserOtp?> GetLatestUnusedOtpByEmailAndPurposeAsync(
        string email,
        string purpose,
        CancellationToken cancellationToken)
    {
        return dbContext.UserOtps
            .Where(userOtp =>
                userOtp.Email == email
                && userOtp.Purpose == purpose
                && userOtp.UsedAt == null)
            .OrderByDescending(userOtp => userOtp.CreatedAt) 
            .FirstOrDefaultAsync(cancellationToken);
    }
}
