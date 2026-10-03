using Microsoft.EntityFrameworkCore;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetAssignableStaffPermissions;
using SystemTourTravel.Modules.Auth.Infrastructure.Persistence;

namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.StaffManagement;

public sealed class AssignableStaffPermissionReadService(AuthDbContext dbContext)
    : IAssignableStaffPermissionReadService
{
    public async Task<IReadOnlyCollection<AssignableStaffPermissionResponse>> GetAsync(
        IReadOnlyCollection<string> permissionCodes,
        CancellationToken cancellationToken)
    {
        return await dbContext.Permissions
            .AsNoTracking()
            .Where(permission => permission.IsActive && permissionCodes.Contains(permission.Code))
            .OrderBy(permission => permission.Group)
            .ThenBy(permission => permission.Code)
            .Select(permission => new AssignableStaffPermissionResponse(
                permission.Id,
                permission.Code,
                permission.Name,
                permission.Group,
                permission.Description))
            .ToArrayAsync(cancellationToken);
    }
}
