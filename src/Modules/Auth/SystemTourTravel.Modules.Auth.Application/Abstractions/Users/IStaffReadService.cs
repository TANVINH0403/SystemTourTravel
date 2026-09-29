using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Users;

public interface IStaffReadService
{
    Task<PagedStaffResponse> GetStaffsAsync(
        string? search,
        UserStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<StaffResponse?> GetStaffByIdAsync(
        Guid staffId,
        CancellationToken cancellationToken);
}
