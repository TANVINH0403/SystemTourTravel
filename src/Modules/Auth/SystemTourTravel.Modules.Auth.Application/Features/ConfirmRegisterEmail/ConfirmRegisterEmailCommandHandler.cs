using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed class ConfirmRegisterEmailCommandHandler(
    IAccountRepository accountRepository,
    IAccountOtpRepository accountOtpRepository,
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

        var otp = await accountOtpRepository.GetLatestUnusedRegisterOtpByEmailAsync(email, cancellationToken);

        if (otp is null || !otp.IsUsable(utcNow))
        {
            authMonitoringService.RecordSuspiciousLogin(email, "register_otp_invalid_or_expired");
            return Result<ConfirmRegisterEmailResponse>.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (!otpHasher.Verify(command.OtpCode, otp.CodeHash))
        {
            await accountOtpRepository.IncreaseAttemptAsync(otp, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            authMonitoringService.RecordSuspiciousLogin(email, "register_otp_verify_failed");

            return Result<ConfirmRegisterEmailResponse>.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (otp.AccountId is null)
        {
            return Result<ConfirmRegisterEmailResponse>.Failure("AccountNotFound", "Account was not found.");
        }

        var account = await accountRepository.GetByIdAndEmailAsync(otp.AccountId.Value, email, cancellationToken);

        if (account is null)
        {
            return Result<ConfirmRegisterEmailResponse>.Failure("AccountNotFound", "Account was not found.");
        }

        account.ConfirmEmail(utcNow);
        await accountOtpRepository.MarkUsedAsync(otp, utcNow, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ConfirmRegisterEmailResponse>.Success(new ConfirmRegisterEmailResponse(account.Id, account.Email));
    }
}
