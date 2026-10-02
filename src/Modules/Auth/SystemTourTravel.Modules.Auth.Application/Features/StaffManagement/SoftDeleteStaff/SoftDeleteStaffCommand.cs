using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.SoftDeleteStaff;

public sealed record SoftDeleteStaffCommand(Guid StaffId, string Reason) : IRequest<Result>;
