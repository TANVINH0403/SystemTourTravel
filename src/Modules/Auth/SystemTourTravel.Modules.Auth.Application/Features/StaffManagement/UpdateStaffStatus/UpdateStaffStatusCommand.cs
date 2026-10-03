using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.UpdateStaffStatus;

public sealed record UpdateStaffStatusCommand(Guid StaffId, AccountStatus Status)
    : IRequest<Result<StaffResponse>>;
