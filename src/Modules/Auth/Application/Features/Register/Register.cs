using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Domain.Users;
using SystemTourTravel.Modules.Auth.Application.Abstractions;

namespace SystemTourTravel.Modules.Auth.Application.Features.Register;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string ConfirmPassword) : IRequest<RegisterResult>;

public sealed record RegisterResponse(Guid UserId, string Email, DateTime OtpExpiresAt);

public sealed record RegisterResult(
    bool IsSuccess,
    RegisterResponse? Registration,
    string? ErrorCode,
    string? ErrorMessage)
{
    public static RegisterResult Success(RegisterResponse registration)
    {
        return new RegisterResult(true, registration, null, null);
    }

    public static RegisterResult Failure(string errorCode, string errorMessage)
    {
        return new RegisterResult(false, null, errorCode, errorMessage);
    }
}

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress();

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.Password)
            .WithMessage("Confirm password must match password.");

    }
}
public sealed class RegisterCommandHandler(
    IAuthDbContext dbContext,
    IPasswordHasher passwordHasher,
    IOtpCodeGenerator otpCodeGenerator,
    IOtpHasher otpHasher,
    IEmailVerificationSender emailVerificationSender)
    : IRequestHandler<RegisterCommand, RegisterResult>
{
    private const string CustomerRoleCode = "CUSTOMER";

    public async Task<RegisterResult> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        var emailExists = await dbContext.Users
            .AnyAsync(user => user.Email == email && !user.IsDeleted, cancellationToken);

        if (emailExists)
        {
            return RegisterResult.Failure("EmailAlreadyExists", "Email already exists.");
        }

        var customerRole = await dbContext.Roles
            .SingleOrDefaultAsync(role => role.Code == CustomerRoleCode, cancellationToken);

        if (customerRole is null)
        {
            return RegisterResult.Failure("DefaultRoleMissing", "Default customer role is not configured.");
        }

        var utcNow = DateTime.UtcNow;
        var otpExpiresAt = utcNow.AddMinutes(10);
        var otpCode = otpCodeGenerator.Generate();
        var passwordHash = passwordHasher.Hash(command.Password);
        var user = User.RegisterWithPassword(email, passwordHash, phoneNumber: null, utcNow);
        var userRole = UserRole.Create(user.Id, customerRole.Id, utcNow);
        var userOtp = UserOtp.CreateRegisterOtp(user.Id, email, otpHasher.Hash(otpCode), otpExpiresAt, utcNow);

        dbContext.Users.Add(user);
        dbContext.UserRoles.Add(userRole);
        dbContext.UserOtps.Add(userOtp);

        await dbContext.SaveChangesAsync(cancellationToken);
        await emailVerificationSender.SendRegisterOtpAsync(email, otpCode, cancellationToken);

        return RegisterResult.Success(new RegisterResponse(user.Id, user.Email, otpExpiresAt));
    }
}
