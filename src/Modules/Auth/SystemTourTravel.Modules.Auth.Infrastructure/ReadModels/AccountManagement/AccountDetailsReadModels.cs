namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.AccountManagement;

internal sealed class AccountDetailsRow
{
    public Guid AccountId { get; init; }
    public string Email { get; init; } = string.Empty;
    public bool EmailVerified { get; init; }
    public byte Status { get; init; }
    public int Version { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

internal sealed class AccountDirectPermissionRow
{
    public Guid AccountId { get; init; }
    public int PermissionId { get; init; }
    public string Code { get; init; } = string.Empty;
}

internal sealed class AccountEffectivePermissionRow
{
    public Guid AccountId { get; init; }
    public string Code { get; init; } = string.Empty;
}
