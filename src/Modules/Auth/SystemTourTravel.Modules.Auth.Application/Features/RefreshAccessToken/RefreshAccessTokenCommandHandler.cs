using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.RefreshAccessToken;

public sealed class RefreshAccessTokenCommandHandler(
    IAccountRepository accountRepository,
    IAccountRoleRepository accountRoleRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IAccountPermissionRepository accountPermissionRepository)
    : IRequestHandler<RefreshAccessTokenCommand, Result<AuthTokenResponse>>
{
    public async Task<Result<AuthTokenResponse>> Handle(
        RefreshAccessTokenCommand command,
        CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;
        var currentTokenHash = refreshTokenGenerator.Hash(command.RefreshToken);
        var currentRefreshToken = await refreshTokenRepository.GetByTokenHashAsync(
            currentTokenHash,
            cancellationToken);

        if (currentRefreshToken is null || !currentRefreshToken.IsActive(utcNow))
        {
            return Result<AuthTokenResponse>.Failure("RefreshTokenInvalid", "Refresh token is invalid or expired.");
        }

        var account = await accountRepository.GetByIdAsync(currentRefreshToken.AccountId, cancellationToken);

        if (account is null || !account.CanSignIn())
        {
            return Result<AuthTokenResponse>.Failure("RefreshTokenInvalid", "Refresh token is invalid or expired.");
        }

        var roleCodes = await accountRoleRepository.GetRoleCodesByAccountIdAsync(account.Id, cancellationToken);
        var rolePermissionCodes = await accountRoleRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
        var accountPermissionCodes = await accountPermissionRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
        var permissionCodes = rolePermissionCodes.Concat(accountPermissionCodes).Distinct().ToArray();
        var accessToken = jwtTokenGenerator.Generate(account, roleCodes, permissionCodes);
        var newRefreshTokenValue = refreshTokenGenerator.Generate(utcNow);
        var newRefreshToken = RefreshToken.Create(
            account.Id,
            newRefreshTokenValue.TokenHash,
            accessToken.JwtId,
            newRefreshTokenValue.ExpiresAt,
            utcNow);

        currentRefreshToken.MarkUsed(newRefreshTokenValue.TokenHash);
        refreshTokenRepository.Add(newRefreshToken);
        if (!await unitOfWork.TrySaveChangesAsync(cancellationToken))
        {
            return Result<AuthTokenResponse>.Failure("RefreshTokenInvalid", "Refresh token is invalid or expired.");
        }

        return Result<AuthTokenResponse>.Success(new AuthTokenResponse(
            account.Id,
            account.Email,
            roleCodes,
            accessToken.Token,
            accessToken.ExpiresAt,
            newRefreshTokenValue.Token,
            newRefreshTokenValue.ExpiresAt));
    }
}
