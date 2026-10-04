namespace SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;

public sealed record StaffResponse(
    Guid AccountId,
    string Email,
    bool EmailVerified,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<int> DirectPermissionIds,
    IReadOnlyCollection<string> DirectPermissions,
    IReadOnlyCollection<string> EffectivePermissions,
    int Version = 0);

public sealed record PagedStaffResponse(
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyCollection<StaffResponse> Items);
