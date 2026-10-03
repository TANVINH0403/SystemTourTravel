using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

public interface IAccountRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);

    Task<Account?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<Account?> GetByIdAsync(Guid accountId, CancellationToken cancellationToken);

    Task<Account?> GetByIdIncludingDeletedAsync(Guid accountId, CancellationToken cancellationToken);

    Task<Account?> GetByIdAndEmailAsync(Guid accountId, string email, CancellationToken cancellationToken);

    Task<int> DeleteUnverifiedAccountsBatchAsync(
        DateTime cutoffTime,
        int batchSize,
        CancellationToken cancellationToken);

    void Add(Account account);
}
