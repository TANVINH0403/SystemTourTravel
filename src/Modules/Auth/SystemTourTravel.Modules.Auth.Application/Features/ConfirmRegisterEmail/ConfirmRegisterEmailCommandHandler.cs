using MediatR;
using SystemTourTravel.Modules.Auth.Application.Abstractions;

namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed class ConfirmRegisterEmailCommandHandler(
    IUserRepository userRepository,
    IUserOtpRepository userOtpRepository,
    IUnitOfWork unitOfWork,
    IOtpHasher otpHasher)
    : IRequestHandler<ConfirmRegisterEmailCommand, ConfirmRegisterEmailResult>
{
    public async Task<ConfirmRegisterEmailResult> Handle(
        ConfirmRegisterEmailCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var utcNow = DateTime.UtcNow;

        var otp = await userOtpRepository.GetLatestUnusedRegisterOtpByEmailAsync(email, cancellationToken);

        if (otp is null || !otp.IsUsable(utcNow))
        {
            return ConfirmRegisterEmailResult.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (!otpHasher.Verify(command.OtpCode, otp.CodeHash))
        {
            otp.IncreaseAttempt();
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ConfirmRegisterEmailResult.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (otp.UserId is null)
        {
            return ConfirmRegisterEmailResult.Failure("UserNotFound", "User was not found.");
        }

        var user = await userRepository.GetByIdAndEmailAsync(otp.UserId.Value, email, cancellationToken);

        if (user is null)
        {
            return ConfirmRegisterEmailResult.Failure("UserNotFound", "User was not found.");
        }

        user.ConfirmEmail(utcNow);
        otp.MarkUsed(utcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ConfirmRegisterEmailResult.Success(user.Id, user.Email);
    }
}
