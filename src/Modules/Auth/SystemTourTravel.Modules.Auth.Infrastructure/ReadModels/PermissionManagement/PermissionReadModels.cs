namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.PermissionManagement;

internal sealed class PermissionListRow
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Group { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool IsActive { get; init; }
    public bool IsSystem { get; init; }
    public int Version { get; init; }
}
