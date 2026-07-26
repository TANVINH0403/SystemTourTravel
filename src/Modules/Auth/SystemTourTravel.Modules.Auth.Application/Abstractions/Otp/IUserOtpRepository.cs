using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;

public interface IUserOtpRepository
{
    Task<UserOtp?> GetLatestUnusedRegisterOtpByEmailAsync(string email, CancellationToken cancellationToken);

    void Add(UserOtp userOtp);
}
