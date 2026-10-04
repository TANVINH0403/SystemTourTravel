namespace SystemTourTravel.Modules.Auth.Presentation.Requests.AccountManagement;

public sealed record AssignAccountRolesRequest(IReadOnlyCollection<int> RoleIds, int? ExpectedVersion);
