using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(
    IUserRepository userRepository,
    IUserOtpRepository userOtpRepository,
    IUnitOfWork unitOfWork,
    IOtpCodeGenerator otpCodeGenerator,
    IOtpHasher otpHasher,
    IEmailVerificationSender emailVerificationSender,
    IAuthMonitoringService authMonitoringService)
    : IRequestHandler<ForgotPasswordCommand, Result<OtpResponse>>
{
    public async Task<Result<OtpResponse>> Handle(
        ForgotPasswordCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var utcNow = DateTime.UtcNow;
        var otpExpiresAt = utcNow.AddMinutes(10);
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is not null && user.CanSignInWithPassword())
        {
            var otpCode = otpCodeGenerator.Generate();
            var userOtp = UserOtp.CreateResetPasswordOtp(user.Id, email, otpHasher.Hash(otpCode), otpExpiresAt, utcNow);

            await userOtpRepository.AddAsync(userOtp, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await emailVerificationSender.SendPasswordResetOtpAsync(email, otpCode, cancellationToken);
            authMonitoringService.RecordOtpRequested(email, "RESET_PASSWORD");
        }

        return Result<OtpResponse>.Success(new OtpResponse(email, otpExpiresAt));
    }
}
