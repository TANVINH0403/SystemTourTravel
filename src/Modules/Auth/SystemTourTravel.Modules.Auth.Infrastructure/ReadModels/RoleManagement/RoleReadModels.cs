namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.RoleManagement;

internal sealed class RoleListRow
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool IsActive { get; init; }
    public bool IsSystem { get; init; }
    public int Version { get; init; }
}

internal sealed class RolePermissionCodeRow
{
    public int RoleId { get; init; }
    public string Code { get; init; } = string.Empty;
}
