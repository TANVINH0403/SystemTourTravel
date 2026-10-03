using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<RefreshToken>> GetActiveByAccountIdAsync(
        Guid accountId,
        DateTime utcNow,
        CancellationToken cancellationToken);

    void Add(RefreshToken refreshToken);
}
