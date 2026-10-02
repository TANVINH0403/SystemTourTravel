using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Notifications;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.Register;  

public sealed class RegisterCommandHandler(
    IAccountRepository accountRepository,
    IRoleRepository roleRepository,
    IAccountRoleRepository accountRoleRepository,
    IAccountOtpRepository accountOtpRepository,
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

        var emailExists = await accountRepository.ExistsByEmailAsync(email, cancellationToken);

        if (emailExists)
        {
            return Result<RegisterResponse>.Failure("EmailAlreadyExists", "Email already exists.");
        }

        var customerRole = await roleRepository.GetByCodeAsync(AuthRoleCodes.Customer, cancellationToken);

        if (customerRole is null || !customerRole.IsActive)
        {
            return Result<RegisterResponse>.Failure("DefaultRoleMissing", "Default customer role is not configured.");
        }

        var utcNow = DateTime.UtcNow;
        var otpExpiresAt = utcNow.AddMinutes(10);
        var otpCode = otpCodeGenerator.Generate();
        var passwordHash = passwordHasher.Hash(command.Password);
        var account = Account.RegisterWithPassword(email, passwordHash, phoneNumber: null, utcNow);
        var accountRole = AccountRole.Create(account.Id, customerRole.Id, utcNow);
        var accountOtp = AccountOtp.CreateRegisterOtp(account.Id, email, otpHasher.Hash(otpCode), otpExpiresAt, utcNow);

        accountRepository.Add(account);
        accountRoleRepository.Add(accountRole);

        //await unitOfWork.SaveChangesAsync(cancellationToken);
        await accountOtpRepository.AddAsync(accountOtp, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await emailVerificationSender.SendRegisterOtpAsync(email, otpCode, cancellationToken);
        authMonitoringService.RecordOtpRequested(email, AccountOtpPurposes.Register);

        return Result<RegisterResponse>.Success(new RegisterResponse(account.Id, account.Email, otpExpiresAt));
    }
}
