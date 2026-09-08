using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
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
    IEmailVerificationSender emailVerificationSender,
    IAuthMonitoringService authMonitoringService)
    : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    public async Task<Result<RegisterResponse>> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        var emailExists = await userRepository.ExistsByEmailAsync(email, cancellationToken);

        if (emailExists)
        {
            return Result<RegisterResponse>.Failure("EmailAlreadyExists", "Email already exists.");
        }

        var customerRole = await roleRepository.GetByCodeAsync(AuthRoleCodes.Customer, cancellationToken);

        if (customerRole is null)
        {
            return Result<RegisterResponse>.Failure("DefaultRoleMissing", "Default customer role is not configured.");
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

        //await unitOfWork.SaveChangesAsync(cancellationToken);
        await userOtpRepository.AddAsync(userOtp, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailVerificationSender.SendRegisterOtpAsync(email, otpCode, cancellationToken);
        authMonitoringService.RecordOtpRequested(email, "REGISTER");

        return Result<RegisterResponse>.Success(new RegisterResponse(user.Id, user.Email, otpExpiresAt));
    }
}
