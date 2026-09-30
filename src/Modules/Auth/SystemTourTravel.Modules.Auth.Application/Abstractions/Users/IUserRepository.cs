using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Users;

public interface IUserRepository
{

    // tim user theo email/id, them user
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);

    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<User?> GetByIdAndEmailAsync(Guid userId, string email, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<User>> GetUsersAsync(
        string? search,
        UserStatus? status,
        CancellationToken cancellationToken);
    Task<int> DeleteUnverifiedUsersBatchAsync(DateTime cuutOffTime, int batchSize,  CancellationToken cancellationToken);

    void Add(User user);
}
