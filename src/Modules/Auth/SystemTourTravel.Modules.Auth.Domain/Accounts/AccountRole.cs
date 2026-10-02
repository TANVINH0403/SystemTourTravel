namespace SystemTourTravel.Modules.Auth.Domain.Accounts;

public sealed class AccountRole
{
    private AccountRole()
    {
    }

    private AccountRole(Guid accountId, int roleId, DateTime createdAt)
    {
        AccountId = accountId;
        RoleId = roleId;
        CreatedAt = createdAt;
    }

    public Guid AccountId { get; private set; }

    public int RoleId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static AccountRole Create(Guid accountId, int roleId, DateTime utcNow)
    {
        if (accountId == Guid.Empty)
        {
            throw new ArgumentException("Account id is required.", nameof(accountId));
        }

        if (roleId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(roleId), "Role id must be greater than zero.");
        }

        return new AccountRole(accountId, roleId, utcNow);
    }
}
