using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.RefreshAccessToken;

public sealed class RefreshAccessTokenCommandHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IUserPermissionRepository userPermissionRepository)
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

        var user = await userRepository.GetByIdAsync(currentRefreshToken.UserId, cancellationToken);

        if (user is null || !user.CanSignInWithPassword())
        {
            return Result<AuthTokenResponse>.Failure("RefreshTokenInvalid", "Refresh token is invalid or expired.");
        }

        var roleCodes = await userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, cancellationToken);
        var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var userPermissionCodes = await userPermissionRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var permissionCodes = rolePermissionCodes.Concat(userPermissionCodes).Distinct().ToArray();
        var accessToken = jwtTokenGenerator.Generate(user, roleCodes, permissionCodes);
        var newRefreshTokenValue = refreshTokenGenerator.Generate(utcNow);
        var newRefreshToken = RefreshToken.Create(
            user.Id,
            newRefreshTokenValue.TokenHash,
            accessToken.JwtId,
            newRefreshTokenValue.ExpiresAt,
            utcNow);

        currentRefreshToken.MarkUsed(newRefreshTokenValue.TokenHash, utcNow);
        refreshTokenRepository.Add(newRefreshToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AuthTokenResponse>.Success(new AuthTokenResponse(
            user.Id,
            user.Email,
            roleCodes,
            accessToken.Token,
            accessToken.ExpiresAt,
            newRefreshTokenValue.Token,
            newRefreshTokenValue.ExpiresAt));
    }
}
