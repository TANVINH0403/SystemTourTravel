
namespace SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.AssignAccountRoles;

public sealed record AssignAccountRolesCommand(
    Guid AccountId,
    IReadOnlyCollection<int> RoleIds,
    int? ExpectedVersion = null) : IRequest<Result<AccountRolesResponse>>;
