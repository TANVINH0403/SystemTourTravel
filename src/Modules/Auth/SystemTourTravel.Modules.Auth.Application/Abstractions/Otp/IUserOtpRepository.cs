using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;

public interface IUserOtpRepository
{
    Task<UserOtp?> GetLatestUnusedRegisterOtpByEmailAsync(string email, CancellationToken cancellationToken);

    Task<UserOtp?> GetLatestUnusedResetPasswordOtpByEmailAsync(string email, CancellationToken cancellationToken);

    Task AddAsync(UserOtp userOtp, CancellationToken cancellationToken);

    Task IncreaseAttemptAsync(UserOtp userOtp, CancellationToken cancellationToken);

    Task MarkUsedAsync(UserOtp userOtp, DateTime utcNow, CancellationToken cancellationToken);
}
