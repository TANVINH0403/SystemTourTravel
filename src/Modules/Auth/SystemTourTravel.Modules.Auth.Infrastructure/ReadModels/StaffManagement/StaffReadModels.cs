namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.StaffManagement;

internal sealed class StaffListRow
{
    public Guid AccountId { get; init; }
    public string Email { get; init; } = string.Empty;
    public bool EmailVerified { get; init; }
    public byte Status { get; init; }
    public int Version { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

internal sealed class StaffRoleRow
{
    public Guid AccountId { get; init; }
    public string Code { get; init; } = string.Empty;
}

internal sealed class StaffDirectPermissionRow
{
    public Guid AccountId { get; init; }
    public int PermissionId { get; init; }
    public string Code { get; init; } = string.Empty;
}

internal sealed class StaffEffectivePermissionRow
{
    public Guid AccountId { get; init; }
    public string Code { get; init; } = string.Empty;
}
