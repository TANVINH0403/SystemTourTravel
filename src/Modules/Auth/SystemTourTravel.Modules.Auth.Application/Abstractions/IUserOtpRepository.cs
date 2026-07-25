using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions;

public interface IUserOtpRepository
{
    Task<UserOtp?> GetLatestUnusedRegisterOtpByEmailAsync(string email, CancellationToken cancellationToken);

    void Add(UserOtp userOtp);
}
