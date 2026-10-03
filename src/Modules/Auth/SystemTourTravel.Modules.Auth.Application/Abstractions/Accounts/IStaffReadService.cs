using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

public interface IStaffReadService
{
    Task<PagedStaffResponse> GetStaffsAsync(
        string? search,
        AccountStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<StaffResponse?> GetStaffByIdAsync(
        Guid staffId,
        CancellationToken cancellationToken);
}
