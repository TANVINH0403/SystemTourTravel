using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ResendRegisterOtp;

public sealed class ResendRegisterOtpCommandHandler(
    IAccountRepository accountRepository,
    IAccountOtpRepository accountOtpRepository,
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
        var account = await accountRepository.GetByEmailAsync(email, cancellationToken);

        if (account is null)
        {
            return Result<OtpResponse>.Failure("AccountNotFound", "Account was not found.");
        }

        if (account.EmailVerified)
        {
            return Result<OtpResponse>.Failure("AccountAlreadyActive", "Account is already active.");
        }

        var utcNow = DateTime.UtcNow;
        var otpExpiresAt = utcNow.AddMinutes(10);
        var otpCode = otpCodeGenerator.Generate();
        var userOtp = AccountOtp.CreateRegisterOtp(account.Id, email, otpHasher.Hash(otpCode), otpExpiresAt, utcNow);

        await accountOtpRepository.AddAsync(userOtp, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailVerificationSender.SendRegisterOtpAsync(email, otpCode, cancellationToken);
        authMonitoringService.RecordOtpRequested(email, AccountOtpPurposes.Register);

        return Result<OtpResponse>.Success(new OtpResponse(email, otpExpiresAt));
    }
}
