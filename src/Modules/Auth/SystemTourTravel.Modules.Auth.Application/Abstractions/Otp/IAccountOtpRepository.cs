using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;

public interface IAccountOtpRepository
{
    Task<AccountOtp?> GetLatestUnusedRegisterOtpByEmailAsync(string email, CancellationToken cancellationToken);

    Task<AccountOtp?> GetLatestUnusedResetPasswordOtpByEmailAsync(string email, CancellationToken cancellationToken);

    Task AddAsync(AccountOtp accountOtp, CancellationToken cancellationToken);

    Task IncreaseAttemptAsync(AccountOtp accountOtp, CancellationToken cancellationToken);

    Task<bool> TryConsumeAsync(AccountOtp accountOtp, DateTime utcNow, CancellationToken cancellationToken);

    Task RevokeAllAsync(
        Guid accountId,
        string email,
        DateTime utcNow,
        CancellationToken cancellationToken);
}
