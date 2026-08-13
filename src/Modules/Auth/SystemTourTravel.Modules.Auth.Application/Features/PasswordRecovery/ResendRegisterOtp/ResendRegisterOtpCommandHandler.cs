using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResendRegisterOtp;

public sealed class ResendRegisterOtpCommandHandler(
    IUserRepository userRepository,
    IUserOtpRepository userOtpRepository,
    IUnitOfWork unitOfWork,
    IOtpCodeGenerator otpCodeGenerator,
    IOtpHasher otpHasher,
    IEmailVerificationSender emailVerificationSender,
    IAuthMonitoringService authMonitoringService)
    : IRequestHandler<ResendRegisterOtpCommand, Result<OtpResponse>>
{
    public async Task<Result<OtpResponse>> Handle(
        ResendRegisterOtpCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null)
        {
            return Result<OtpResponse>.Failure("UserNotFound", "User was not found.");
        }

        if (user.EmailVerified)
        {
            return Result<OtpResponse>.Failure("AccountAlreadyActive", "Account is already active.");
        }

        var utcNow = DateTime.UtcNow;
        var otpExpiresAt = utcNow.AddMinutes(10);
        var otpCode = otpCodeGenerator.Generate();
        var userOtp = UserOtp.CreateRegisterOtp(user.Id, email, otpHasher.Hash(otpCode), otpExpiresAt, utcNow);

        await userOtpRepository.AddAsync(userOtp, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailVerificationSender.SendRegisterOtpAsync(email, otpCode, cancellationToken);
        authMonitoringService.RecordOtpRequested(email, "REGISTER");

        return Result<OtpResponse>.Success(new OtpResponse(email, otpExpiresAt));
    }
}
