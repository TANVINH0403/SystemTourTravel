using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(
    IAccountRepository accountRepository,
    IAccountOtpRepository accountOtpRepository,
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
        var account = await accountRepository.GetByEmailAsync(email, cancellationToken);

        if (account is not null && account.CanSignInWithPassword())
        {
            var otpCode = otpCodeGenerator.Generate();
            var userOtp = AccountOtp.CreateResetPasswordOtp(account.Id, email, otpHasher.Hash(otpCode), otpExpiresAt, utcNow);

            await accountOtpRepository.AddAsync(userOtp, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await emailVerificationSender.SendPasswordResetOtpAsync(email, otpCode, cancellationToken);
            authMonitoringService.RecordOtpRequested(email, AccountOtpPurposes.ResetPassword);
        }

        return Result<OtpResponse>.Success(new OtpResponse(email, otpExpiresAt));
    }
}
