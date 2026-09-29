using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.GetStaffPermissions;

public sealed record GetStaffPermissionsQuery(Guid StaffId)
    : IRequest<Result<StaffPermissionsResponse>>;
