using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

public interface IExternalLoginRepository
{
    Task<ExternalLogin?> GetByProviderAsync(
        string provider,
        string providerUserId,
        CancellationToken cancellationToken);

    void Add(ExternalLogin externalLogin);
}
