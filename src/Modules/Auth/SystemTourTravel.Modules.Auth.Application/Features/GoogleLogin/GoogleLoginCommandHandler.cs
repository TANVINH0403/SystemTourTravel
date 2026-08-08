using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.GoogleLogin;

public sealed class GoogleLoginCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUserRoleRepository userRoleRepository,
    IExternalLoginRepository externalLoginRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IGoogleIdentityVerifier googleIdentityVerifier,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IAuthMonitoringService authMonitoringService,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<GoogleLoginCommand, Result<AuthTokenResponse>>
{
    private const string GoogleProvider = "GOOGLE";

    public async Task<Result<AuthTokenResponse>> Handle(
        GoogleLoginCommand command,
        CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;
        var googleIdentity = await googleIdentityVerifier.VerifyAsync(command.IdToken, cancellationToken);

        if (googleIdentity is null)
        {
            authMonitoringService.RecordLoginFailure(null, "google_token_invalid");
            return Result<AuthTokenResponse>.Failure("GoogleTokenInvalid", "Google token is invalid.");
        }

        if (!googleIdentity.EmailVerified)
        {
            authMonitoringService.RecordSuspiciousLogin(googleIdentity.Email, "google_email_not_verified");
            return Result<AuthTokenResponse>.Failure("GoogleEmailNotVerified", "Google email is not verified.");
        }

        if (!AuthEmailRules.IsCustomerEmail(googleIdentity.Email))
        {
            authMonitoringService.RecordSuspiciousLogin(googleIdentity.Email, "google_email_domain_not_allowed");
            return Result<AuthTokenResponse>.Failure("EmailDomainNotAllowed", $"Customer email must use {AuthEmailRules.CustomerDomain} domain.");
        }

        var externalLogin = await externalLoginRepository.GetByProviderAsync(
            GoogleProvider,
            googleIdentity.Subject,
            cancellationToken);

        User? user;

        if (externalLogin is not null)
        {
            user = await userRepository.GetByIdAsync(externalLogin.UserId, cancellationToken);

            if (user is null || !user.CanSignIn())
            {
                authMonitoringService.RecordSuspiciousLogin(googleIdentity.Email, "google_linked_user_inactive");
                return Result<AuthTokenResponse>.Failure("AccountNotActive", "Account is not active.");
            }

            externalLogin.MarkLoggedIn(utcNow);
        }
        else
        {
            var email = googleIdentity.Email.Trim().ToLowerInvariant();
            user = await userRepository.GetByEmailAsync(email, cancellationToken);

            if (user is null)
            {
                var customerRole = await roleRepository.GetByCodeAsync(AuthRoleCodes.Customer, cancellationToken);

                if (customerRole is null)
                {
                    return Result<AuthTokenResponse>.Failure("DefaultRoleMissing", "Default customer role is not configured.");
                }

                user = User.RegisterExternal(email, phoneNumber: null, utcNow);
                userRepository.Add(user);
                userRoleRepository.Add(UserRole.Create(user.Id, customerRole.Id, utcNow));
            }
            else if (user.Status == UserStatus.Locked)
            {
                authMonitoringService.RecordSuspiciousLogin(email, "google_existing_user_locked");
                return Result<AuthTokenResponse>.Failure("AccountNotActive", "Account is not active.");
            }
            else if (!user.EmailVerified)
            {
                user.ConfirmEmail(utcNow);
            }

            externalLogin = ExternalLogin.Create(
                user.Id,
                GoogleProvider,
                googleIdentity.Subject,
                googleIdentity.Email,
                googleIdentity.EmailVerified,
                utcNow);

            externalLoginRepository.Add(externalLogin);
        }

        var roleCodes = await userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, cancellationToken);
        var rolePermissionCodes = await userRoleRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var userPermissionCodes = await userPermissionRepository.GetPermissionCodesByUserIdAsync(user.Id, cancellationToken);
        var permissionCodes = rolePermissionCodes.Concat(userPermissionCodes).Distinct().ToArray();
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
