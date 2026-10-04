namespace SystemTourTravel.Modules.Auth.Presentation.Requests.StaffManagement;

public sealed record AssignStaffPermissionsRequest(IReadOnlyCollection<int> PermissionIds, int? ExpectedVersion);
