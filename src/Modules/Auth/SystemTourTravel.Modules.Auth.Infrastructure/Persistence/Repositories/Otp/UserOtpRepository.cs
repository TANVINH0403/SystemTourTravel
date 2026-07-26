using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Persistence.Repositories.Otp;

public sealed class UserOtpRepository(AuthDbContext dbContext) : IUserOtpRepository
{
    public Task<UserOtp?> GetLatestUnusedRegisterOtpByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return dbContext.UserOtps
            .Where(userOtp =>
                userOtp.Email == email
                && userOtp.Purpose == "REGISTER"
                && userOtp.UsedAt == null)
            .OrderByDescending(userOtp => userOtp.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public void Add(UserOtp userOtp)
    {
        dbContext.UserOtps.Add(userOtp);
    }
}
