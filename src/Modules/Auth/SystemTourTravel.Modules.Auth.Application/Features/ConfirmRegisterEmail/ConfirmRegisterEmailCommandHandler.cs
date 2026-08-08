using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed class ConfirmRegisterEmailCommandHandler(
    IUserRepository userRepository,
    IUserOtpRepository userOtpRepository,
    IUnitOfWork unitOfWork,
    IOtpHasher otpHasher,
    IAuthMonitoringService authMonitoringService)
    : IRequestHandler<ConfirmRegisterEmailCommand, Result<ConfirmRegisterEmailResponse>>
{
    public async Task<Result<ConfirmRegisterEmailResponse>> Handle(
        ConfirmRegisterEmailCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var utcNow = DateTime.UtcNow;

        var otp = await userOtpRepository.GetLatestUnusedRegisterOtpByEmailAsync(email, cancellationToken);

        if (otp is null || !otp.IsUsable(utcNow))
        {
            authMonitoringService.RecordSuspiciousLogin(email, "register_otp_invalid_or_expired");
            return Result<ConfirmRegisterEmailResponse>.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (!otpHasher.Verify(command.OtpCode, otp.CodeHash))
        {
            await userOtpRepository.IncreaseAttemptAsync(otp, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            authMonitoringService.RecordSuspiciousLogin(email, "register_otp_verify_failed");

            return Result<ConfirmRegisterEmailResponse>.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (otp.UserId is null)
        {
            return Result<ConfirmRegisterEmailResponse>.Failure("UserNotFound", "User was not found.");
        }

        var user = await userRepository.GetByIdAndEmailAsync(otp.UserId.Value, email, cancellationToken);

        if (user is null)
        {
            return Result<ConfirmRegisterEmailResponse>.Failure("UserNotFound", "User was not found.");
        }

        user.ConfirmEmail(utcNow);
        await userOtpRepository.MarkUsedAsync(otp, utcNow, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ConfirmRegisterEmailResponse>.Success(new ConfirmRegisterEmailResponse(user.Id, user.Email));
    }
}
