namespace SystemTourTravel.Modules.Auth.Domain.Accounts;

public sealed class AccountPermission
{
    private AccountPermission()
    {
    }

    private AccountPermission(Guid accountId, int permissionId, DateTime createdAt)
    {
        AccountId = accountId;
        PermissionId = permissionId;
        CreatedAt = createdAt;
    }

    public Guid AccountId { get; private set; }

    public int PermissionId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static AccountPermission Create(Guid accountId, int permissionId, DateTime utcNow)
    {
        if (accountId == Guid.Empty)
        {
            throw new ArgumentException("Account id is required.", nameof(accountId));
        }

        if (permissionId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(permissionId), "Permission id must be greater than zero.");
        }

        return new AccountPermission(accountId, permissionId, utcNow);
    }
}
