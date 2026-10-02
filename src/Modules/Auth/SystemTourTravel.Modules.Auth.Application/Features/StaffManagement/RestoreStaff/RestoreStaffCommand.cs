using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.RestoreStaff;

public sealed record RestoreStaffCommand(Guid StaffId) : IRequest<Result<StaffResponse>>;
