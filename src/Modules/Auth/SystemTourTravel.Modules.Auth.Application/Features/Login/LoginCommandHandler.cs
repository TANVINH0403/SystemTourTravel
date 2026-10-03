using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.Login;

public sealed class LoginCommandHandler(
    IAccountRepository accountRepository,
    IAccountRoleRepository accountRoleRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IAuthMonitoringService authMonitoringService,
    IAccountPermissionRepository accountPermissionRepository)
    : IRequestHandler<LoginCommand, Result<AuthTokenResponse>>
{
    public async Task<Result<AuthTokenResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var account = await accountRepository.GetByEmailAsync(email, cancellationToken);

        if (account is null
            || string.IsNullOrWhiteSpace(account.PasswordHash)
            || !passwordHasher.Verify(command.Password, account.PasswordHash))
        {
            authMonitoringService.RecordLoginFailure(email, "invalid_credentials");
            return Result<AuthTokenResponse>.Failure("InvalidCredentials", "Email or password is incorrect.");
        }

        if (!account.CanSignInWithPassword())
        {
            authMonitoringService.RecordSuspiciousLogin(email, "password_login_account_not_active");
            return Result<AuthTokenResponse>.Failure("AccountNotActive", "Account is not active.");
        }

        var roleCodes = await accountRoleRepository.GetRoleCodesByAccountIdAsync(account.Id, cancellationToken);
        var rolePermissionCodes = await accountRoleRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
        var accountPermissionCodes = await accountPermissionRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
        var permissionCodes = rolePermissionCodes.Concat(accountPermissionCodes).Distinct().ToArray();
        var utcNow = DateTime.UtcNow;
        var accessToken = jwtTokenGenerator.Generate(account, roleCodes, permissionCodes);
        var refreshTokenValue = refreshTokenGenerator.Generate(utcNow);
        var refreshToken = RefreshToken.Create(
            account.Id,
            refreshTokenValue.TokenHash,
            accessToken.JwtId,
            refreshTokenValue.ExpiresAt,
            utcNow);

        refreshTokenRepository.Add(refreshToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AuthTokenResponse>.Success(new AuthTokenResponse(
            account.Id,
            account.Email,
            roleCodes,
            accessToken.Token,
            accessToken.ExpiresAt,
            refreshTokenValue.Token,
            refreshTokenValue.ExpiresAt));
    }
}
