using FluentValidation;
using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery;

public sealed record ResendRegisterOtpCommand(string Email) : IRequest<Result<OtpResponse>>;

public sealed record ForgotPasswordCommand(string Email) : IRequest<Result<OtpResponse>>;

public sealed record ResetPasswordCommand(
    string Email,
    string OtpCode,
    string NewPassword,
    string ConfirmPassword) : IRequest<Result>;

public sealed record ChangePasswordCommand(
    Guid UserId,
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword) : IRequest<Result>;

public sealed record OtpResponse(string Email, DateTime OtpExpiresAt);

public sealed class ResendRegisterOtpCommandValidator : AbstractValidator<ResendRegisterOtpCommand>
{
    public ResendRegisterOtpCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsCustomerEmail)
            .WithMessage($"Customer email must use {AuthEmailRules.CustomerDomain} domain.");
    }
}

public sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsAllowedLoginEmail)
            .WithMessage($"Email must use one of these domains: {AuthEmailRules.CustomerDomain}, {AuthEmailRules.StaffDomain}, {AuthEmailRules.AdminDomain}.");
    }
}

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Must(AuthEmailRules.IsAllowedLoginEmail)
            .WithMessage($"Email must use one of these domains: {AuthEmailRules.CustomerDomain}, {AuthEmailRules.StaffDomain}, {AuthEmailRules.AdminDomain}.");

        RuleFor(command => command.OtpCode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(command => command.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.NewPassword)
            .WithMessage("Confirm password must match new password.");
    }
}

public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.CurrentPassword)
            .NotEmpty();

        RuleFor(command => command.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.NewPassword)
            .WithMessage("Confirm password must match new password.");
    }
}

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

public sealed class ChangePasswordCommandHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(
        ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (user is null)
        {
            return Result.Failure("UserNotFound", "User was not found.");
        }

        if (string.IsNullOrWhiteSpace(user.PasswordHash)
            || !passwordHasher.Verify(command.CurrentPassword, user.PasswordHash))
        {
            return Result.Failure("InvalidCurrentPassword", "Current password is incorrect.");
        }

        user.ChangePassword(passwordHasher.Hash(command.NewPassword), DateTime.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
