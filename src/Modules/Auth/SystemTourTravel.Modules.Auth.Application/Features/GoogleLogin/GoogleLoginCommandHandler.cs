using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.GoogleLogin;

public sealed class GoogleLoginCommandHandler(
    IAccountRepository accountRepository,
    IRoleRepository roleRepository,
    IAccountRoleRepository accountRoleRepository,
    IExternalLoginRepository externalLoginRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IGoogleIdentityVerifier googleIdentityVerifier,
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IAuthMonitoringService authMonitoringService,
    IAccountPermissionRepository accountPermissionRepository)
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

        Account? account;

        if (externalLogin is not null)
        {
            account = await accountRepository.GetByIdAsync(externalLogin.AccountId, cancellationToken);

            if (account is null || !account.CanSignIn())
            {
                authMonitoringService.RecordSuspiciousLogin(googleIdentity.Email, "google_linked_user_inactive");
                return Result<AuthTokenResponse>.Failure("AccountNotActive", "Account is not active.");
            }

            externalLogin.MarkLoggedIn(utcNow);
        }
        else
        {
            var email = googleIdentity.Email.Trim().ToLowerInvariant();
            account = await accountRepository.GetByEmailAsync(email, cancellationToken);

            if (account is null)
            {
                if (await accountRepository.ExistsByEmailAsync(email, cancellationToken))
                {
                    authMonitoringService.RecordSuspiciousLogin(email, "google_account_deleted");
                    return Result<AuthTokenResponse>.Failure("AccountNotActive", "Account is not active.");
                }

                var customerRole = await roleRepository.GetByCodeAsync(AuthRoleCodes.Customer, cancellationToken);

                if (customerRole is null || !customerRole.IsActive)
                {
                    return Result<AuthTokenResponse>.Failure("DefaultRoleMissing", "Default customer role is not configured.");
                }

                account = Account.RegisterExternal(email, phoneNumber: null, utcNow);
                accountRepository.Add(account);
                accountRoleRepository.Add(AccountRole.Create(account.Id, customerRole.Id, utcNow));
            }
            else if (account.Status == AccountStatus.Locked)
            {
                authMonitoringService.RecordSuspiciousLogin(email, "google_existing_user_locked");
                return Result<AuthTokenResponse>.Failure("AccountNotActive", "Account is not active.");
            }
            else if (!account.EmailVerified)
            {
                account.ConfirmEmail(utcNow);
            }

            externalLogin = ExternalLogin.Create(
                account.Id,
                GoogleProvider,
                googleIdentity.Subject,
                googleIdentity.Email,
                googleIdentity.EmailVerified,
                utcNow);

            externalLoginRepository.Add(externalLogin);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var roleCodes = await accountRoleRepository.GetRoleCodesByAccountIdAsync(account.Id, cancellationToken);
        var rolePermissionCodes = await accountRoleRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
        var accountPermissionCodes = await accountPermissionRepository.GetPermissionCodesByAccountIdAsync(account.Id, cancellationToken);
        var permissionCodes = rolePermissionCodes.Concat(accountPermissionCodes).Distinct().ToArray();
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
