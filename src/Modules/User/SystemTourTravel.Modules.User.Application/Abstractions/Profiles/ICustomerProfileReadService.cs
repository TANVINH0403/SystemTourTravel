using SystemTourTravel.Modules.User.Application.Profiles;

namespace SystemTourTravel.Modules.User.Application.Abstractions.Profiles;

public interface ICustomerProfileReadService
{
    Task<CustomerProfileResponse?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
