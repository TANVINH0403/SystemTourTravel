using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Authentication;

public sealed class RefreshTokenRepository(AuthDbContext dbContext) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return dbContext.RefreshTokens.SingleOrDefaultAsync(
            refreshToken => refreshToken.TokenHash == tokenHash,
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<RefreshToken>> GetActiveByAccountIdAsync(
        Guid accountId,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        return await dbContext.RefreshTokens
            .Where(refreshToken =>
                refreshToken.AccountId == accountId
                && !refreshToken.IsUsed
                && !refreshToken.IsRevoked
                && refreshToken.ExpiresAt > utcNow)
            .ToArrayAsync(cancellationToken);
    }

    public void Add(RefreshToken refreshToken)
    {
        dbContext.RefreshTokens.Add(refreshToken);
    }
}
