using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.Login;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IAuthMonitoringService authMonitoringService,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<LoginCommand, Result<AuthTokenResponse>>
{
    public async Task<Result<AuthTokenResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null
            || string.IsNullOrWhiteSpace(user.PasswordHash)
            || !passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            authMonitoringService.RecordLoginFailure(email, "invalid_credentials");
            return Result<AuthTokenResponse>.Failure("InvalidCredentials", "Email or password is incorrect.");
        }

        if (!user.CanSignInWithPassword())
        {
            authMonitoringService.RecordSuspiciousLogin(email, "password_login_account_not_active");
            return Result<AuthTokenResponse>.Failure("AccountNotActive", "Account is not active.");
        }

        var roleCodes = await userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, cancellationToken);
        var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var userPermissionCodes = await userPermissionRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var permissionCodes = rolePermissionCodes.Concat(userPermissionCodes).Distinct().ToArray();
        var utcNow = DateTime.UtcNow;
        var accessToken = jwtTokenGenerator.Generate(user, roleCodes, permissionCodes);
        var refreshTokenValue = refreshTokenGenerator.Generate(utcNow);
        var refreshToken = RefreshToken.Create(
            user.Id,
            refreshTokenValue.TokenHash,
            accessToken.JwtId,
            refreshTokenValue.ExpiresAt,
            utcNow);

        refreshTokenRepository.Add(refreshToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AuthTokenResponse>.Success(new AuthTokenResponse(
            user.Id,
            user.Email,
            roleCodes,
            accessToken.Token,
            accessToken.ExpiresAt,
            refreshTokenValue.Token,
            refreshTokenValue.ExpiresAt));
    }
}
