namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.AccountManagement;

internal sealed class AccountListRow
{
    public Guid AccountId { get; init; }
    public string Email { get; init; } = string.Empty;
    public bool EmailVerified { get; init; }
    public byte Status { get; init; }
    public int Version { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

internal sealed class AccountRoleRow
{
    public Guid AccountId { get; init; }
    public string Code { get; init; } = string.Empty;
}
