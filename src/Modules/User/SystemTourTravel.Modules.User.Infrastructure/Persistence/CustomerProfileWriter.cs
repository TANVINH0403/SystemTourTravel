using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.User.Application.Abstractions.Profiles;
using SystemTourTravel.Modules.User.Application.Profiles;
using SystemTourTravel.Modules.User.Domain.Profiles;

namespace SystemTourTravel.Modules.User.Infrastructure.Persistence;

public sealed class CustomerProfileWriter(UserDbContext dbContext) : ICustomerProfileWriter
{
    private const string IdentityNumberIndex = "UQ_CustomerProfiles_IdentityNumber";
    private const string PrimaryKey = "PK_CustomerProfiles";

    public async Task<CustomerProfileWriteResult> UpsertAsync(
        Guid userId,
        CustomerProfileInput input,
        DateOnly utcToday,
        CancellationToken cancellationToken)
    {
        var profile = await dbContext.CustomerProfiles.SingleOrDefaultAsync(
            item => item.UserId == userId,
            cancellationToken);

        if (profile is not null)
        {
            profile.Update(
                input.FullName,
                input.DateOfBirth,
                input.AvatarUrl,
                input.Gender,
                input.Address,
                input.IdentityNumber,
                utcToday);

            return await SaveAsync(profile, CustomerProfileWriteStatus.Updated, cancellationToken);
        }

        profile = CustomerProfile.Create(
            userId,
            input.FullName,
            input.DateOfBirth,
            input.AvatarUrl,
            input.Gender,
            input.Address,
            input.IdentityNumber,
            utcToday);
        dbContext.CustomerProfiles.Add(profile);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return Success(CustomerProfileWriteStatus.Created, profile);
        }
        catch (DbUpdateException exception) when (IsConstraintViolation(exception, IdentityNumberIndex))
        {
            dbContext.ChangeTracker.Clear();
            return Conflict();
        }
        catch (DbUpdateException exception) when (IsConstraintViolation(exception, PrimaryKey))
        {
            // Một request khác vừa tạo cùng profile. Nạp bản ghi đó và áp dụng PUT hiện tại.
            dbContext.ChangeTracker.Clear();
            var concurrentProfile = await dbContext.CustomerProfiles.SingleOrDefaultAsync(
                item => item.UserId == userId,
                cancellationToken);

            if (concurrentProfile is null)
            {
                throw;
            }

            concurrentProfile.Update(
                input.FullName,
                input.DateOfBirth,
                input.AvatarUrl,
                input.Gender,
                input.Address,
                input.IdentityNumber,
                utcToday);

            return await SaveAsync(
                concurrentProfile,
                CustomerProfileWriteStatus.Updated,
                cancellationToken);
        }
    }

    private async Task<CustomerProfileWriteResult> SaveAsync(
        CustomerProfile profile,
        CustomerProfileWriteStatus successStatus,
        CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return Success(successStatus, profile);
        }
        catch (DbUpdateException exception) when (IsConstraintViolation(exception, IdentityNumberIndex))
        {
            dbContext.ChangeTracker.Clear();
            return Conflict();
        }
    }

    private static bool IsConstraintViolation(DbUpdateException exception, string constraintName)
    {
        return exception.InnerException is SqlException { Number: 2601 or 2627 } sqlException
            && sqlException.Message.Contains(constraintName, StringComparison.OrdinalIgnoreCase);
    }

    private static CustomerProfileWriteResult Success(
        CustomerProfileWriteStatus status,
        CustomerProfile profile)
    {
        return new CustomerProfileWriteResult(status, new CustomerProfileResponse(
            profile.FullName,
            profile.DateOfBirth,
            profile.AvatarUrl,
            profile.Gender,
            profile.Address,
            profile.IdentityNumber));
    }

    private static CustomerProfileWriteResult Conflict()
    {
        return new CustomerProfileWriteResult(CustomerProfileWriteStatus.IdentityNumberConflict, null);
    }
}
