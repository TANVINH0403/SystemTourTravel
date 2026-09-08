namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.CreateStaffAccount;

public sealed record StaffAccountResponse(
    Guid UserId,
    string Email,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions);
