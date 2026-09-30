using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.UpdateStaffStatus;

public sealed record UpdateStaffStatusCommand(Guid StaffId, string Status)
    : IRequest<Result<StaffResponse>>;
