using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions;

namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed record ConfirmRegisterEmailCommand(
    string Email,
    string OtpCode) : IRequest<ConfirmRegisterEmailResult>;

public sealed record ConfirmRegisterEmailResult(
    bool IsSuccess,
    Guid? UserId,
    string? Email,
    string? ErrorCode,
    string? ErrorMessage)
{
    public static ConfirmRegisterEmailResult Success(Guid userId, string email)
    {
        return new ConfirmRegisterEmailResult(true, userId, email, null, null);
    }

    public static ConfirmRegisterEmailResult Failure(string errorCode, string errorMessage)
    {
        return new ConfirmRegisterEmailResult(false, null, null, errorCode, errorMessage);
    }
}

public sealed class ConfirmRegisterEmailCommandValidator : AbstractValidator<ConfirmRegisterEmailCommand>
{
    public ConfirmRegisterEmailCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress();

        RuleFor(command => command.OtpCode)
            .NotEmpty()
            .Length(6)
            .Matches("^[0-9]{6}$");
    }
}

public sealed class ConfirmRegisterEmailCommandHandler(
    IAuthDbContext dbContext,
    IOtpHasher otpHasher)
    : IRequestHandler<ConfirmRegisterEmailCommand, ConfirmRegisterEmailResult>
{
    public async Task<ConfirmRegisterEmailResult> Handle(
        ConfirmRegisterEmailCommand command,
        CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var utcNow = DateTime.UtcNow;

        var otp = await dbContext.UserOtps
            .Where(userOtp =>
                userOtp.Email == email
                && userOtp.Purpose == "REGISTER"
                && userOtp.UsedAt == null)
            .OrderByDescending(userOtp => userOtp.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (otp is null || !otp.IsUsable(utcNow))
        {
            return ConfirmRegisterEmailResult.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        if (!otpHasher.Verify(command.OtpCode, otp.CodeHash))
        {
            otp.IncreaseAttempt();
            await dbContext.SaveChangesAsync(cancellationToken);

            return ConfirmRegisterEmailResult.Failure("OtpInvalidOrExpired", "OTP is invalid or expired.");
        }

        var user = await dbContext.Users
            .SingleOrDefaultAsync(
                candidate => candidate.Id == otp.UserId && candidate.Email == email && !candidate.IsDeleted,
                cancellationToken);

        if (user is null)
        {
            return ConfirmRegisterEmailResult.Failure("UserNotFound", "User was not found.");
        }

        user.ConfirmEmail(utcNow);
        otp.MarkUsed(utcNow);

        await dbContext.SaveChangesAsync(cancellationToken);

        return ConfirmRegisterEmailResult.Success(user.Id, user.Email);
    }
}
