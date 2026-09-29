using MediatR;
using SystemTourTravel.BuildingBlocks.Results;

namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.AssignAccountRoles;

public sealed record AssignAccountRolesCommand(
    Guid UserId,
    IReadOnlyCollection<int> RoleIds) : IRequest<Result<AccountRolesResponse>>;
