using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Authentication;

public sealed class ExternalLoginRepository(AuthDbContext dbContext) : IExternalLoginRepository
{
    public Task<ExternalLogin?> GetByProviderAsync(
        string provider,
        string providerUserId,
        CancellationToken cancellationToken)
    {
        return dbContext.ExternalLogins.SingleOrDefaultAsync(
            externalLogin =>
                externalLogin.Provider == provider
                && externalLogin.ProviderUserId == providerUserId,
            cancellationToken);
    }

    public void Add(ExternalLogin externalLogin)
    {
        dbContext.ExternalLogins.Add(externalLogin);
    }
}
