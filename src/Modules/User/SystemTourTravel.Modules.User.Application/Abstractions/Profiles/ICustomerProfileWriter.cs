using SystemTourTravel.Modules.User.Application.Profiles;

namespace SystemTourTravel.Modules.User.Application.Abstractions.Profiles;

public interface ICustomerProfileWriter
{
    Task<CustomerProfileWriteResult> UpsertAsync(
        Guid userId,
        CustomerProfileInput input,
        DateOnly utcToday,
        CancellationToken cancellationToken);
}

public sealed record CustomerProfileInput(
    string FullName,
    DateOnly? DateOfBirth,
    string? AvatarUrl,
    byte? Gender,
    string? Address,
    string? IdentityNumber);

public sealed record CustomerProfileWriteResult(
    CustomerProfileWriteStatus Status,
    CustomerProfileResponse? Profile);

public enum CustomerProfileWriteStatus
{
    Created,
    Updated,
    IdentityNumberConflict
}
