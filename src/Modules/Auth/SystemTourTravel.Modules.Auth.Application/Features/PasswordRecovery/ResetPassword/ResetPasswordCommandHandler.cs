using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResetPassword;

public sealed class ResetPasswordCommandHandler(
    IUserRepository userRepository,
    IUserOtpRepository userOtpRepository,
    IUnitOfWork unitOfWork,
    IOtpHasher otpHasher,
    IPasswordHasher passwordHasher,
    IAuthMonitoringService authMonitoringService)
    : IRequestHandler<ResetPasswordCommand, Result>
{
    public async Task<Result> Handle(
        ResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var utcNow = DateTime.UtcNow;
        var otp = await userOtpRepository.GetLatestUnusedResetPasswordOtpByEmailAsync(email, cancellationToken);

        if (otp is null || !otp.IsUsable(utcNow))
        {
            authMonitoringService.RecordSuspiciousLogin(email, "reset_password_otp_invalid_or_expired");
            return Result.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (!otpHasher.Verify(command.OtpCode, otp.CodeHash))
        {
            await userOtpRepository.IncreaseAttemptAsync(otp, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            authMonitoringService.RecordSuspiciousLogin(email, "reset_password_otp_verify_failed");

            return Result.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (otp.UserId is null)
        {
            return Result.Failure("UserNotFound", "User was not found.");
        }

        var user = await userRepository.GetByIdAndEmailAsync(otp.UserId.Value, email, cancellationToken);

        if (user is null)
        {
            return Result.Failure("UserNotFound", "User was not found.");
        }

        user.ChangePassword(passwordHasher.Hash(command.NewPassword), utcNow);
        await userOtpRepository.MarkUsedAsync(otp, utcNow, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
