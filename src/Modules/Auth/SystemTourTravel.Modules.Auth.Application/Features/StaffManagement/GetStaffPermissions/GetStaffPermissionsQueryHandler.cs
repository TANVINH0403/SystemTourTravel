using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffPermissions;

public sealed class GetStaffPermissionsQueryHandler(IStaffReadService staffReadService)
    : IRequestHandler<GetStaffPermissionsQuery, Result<StaffPermissionsResponse>>
{
    public async Task<Result<StaffPermissionsResponse>> Handle(
        GetStaffPermissionsQuery query,
        CancellationToken cancellationToken)
    {
        var staff = await staffReadService.GetStaffByIdAsync(query.StaffId, cancellationToken);

        if (staff is null)
        {
            return Result<StaffPermissionsResponse>.Failure("StaffNotFound", "Staff account was not found.");
        }

        return Result<StaffPermissionsResponse>.Success(new StaffPermissionsResponse(
            staff.AccountId,
            staff.DirectPermissionIds,
            staff.DirectPermissions,
            staff.EffectivePermissions));
    }
}
