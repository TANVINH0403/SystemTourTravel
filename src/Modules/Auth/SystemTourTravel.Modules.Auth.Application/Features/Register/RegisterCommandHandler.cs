using MediatR;
using SystemTourTravel.Modules.Auth.Application.Abstractions;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.Register;

public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUserRoleRepository userRoleRepository,
    IUserOtpRepository userOtpRepository,
    IUnitOfWork unitOfWork,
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

        var emailExists = await userRepository.ExistsByEmailAsync(email, cancellationToken);

        if (emailExists)
        {
            return RegisterResult.Failure("EmailAlreadyExists", "Email already exists.");
        }

        var customerRole = await roleRepository.GetByCodeAsync(CustomerRoleCode, cancellationToken);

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

        userRepository.Add(user);
        userRoleRepository.Add(userRole);
        userOtpRepository.Add(userOtp);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailVerificationSender.SendRegisterOtpAsync(email, otpCode, cancellationToken);

        return RegisterResult.Success(new RegisterResponse(user.Id, user.Email, otpExpiresAt));
    }
}
