using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResetPassword;

public sealed class ResetPasswordCommandHandler(
    IAccountRepository accountRepository,
    IAccountOtpRepository accountOtpRepository,
    IUnitOfWork unitOfWork,
    IOtpHasher otpHasher,
    IPasswordHasher passwordHasher,
    IAuthMonitoringService authMonitoringService,
    IRefreshTokenRepository refreshTokenRepository)
    : IRequestHandler<ResetPasswordCommand, Result>
{
    public async Task<Result> Handle(
        ResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var utcNow = DateTime.UtcNow;
        var otp = await accountOtpRepository.GetLatestUnusedResetPasswordOtpByEmailAsync(email, cancellationToken);

        if (otp is null || !otp.IsUsable(utcNow))
        {
            authMonitoringService.RecordSuspiciousLogin(email, "reset_password_otp_invalid_or_expired");
            return Result.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (!otpHasher.Verify(command.OtpCode, otp.CodeHash))
        {
            await accountOtpRepository.IncreaseAttemptAsync(otp, cancellationToken);
            await unitOfWork.TrySaveChangesAsync(cancellationToken);
            authMonitoringService.RecordSuspiciousLogin(email, "reset_password_otp_verify_failed");

            return Result.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (otp.AccountId is null)
        {
            return Result.Failure("AccountNotFound", "Account was not found.");
        }

        var account = await accountRepository.GetByIdAndEmailAsync(otp.AccountId.Value, email, cancellationToken);

        if (account is null)
        {
            return Result.Failure("AccountNotFound", "Account was not found.");
        }

        if (!await accountOtpRepository.TryConsumeAsync(otp, utcNow, cancellationToken))
        {
            return Result.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        account.ChangePassword(passwordHasher.Hash(command.NewPassword), utcNow);
        var activeTokens = await refreshTokenRepository.GetActiveByAccountIdAsync(account.Id, utcNow, cancellationToken);
        foreach (var token in activeTokens)
        {
            token.Revoke(utcNow);
        }

        if (!await unitOfWork.TrySaveChangesAsync(cancellationToken))
        {
            return Result.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        return Result.Success();
    }
}
