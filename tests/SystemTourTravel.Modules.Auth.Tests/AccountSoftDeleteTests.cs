using SystemTourTravel.Modules.Auth.Domain.Accounts;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AccountSoftDeleteTests
{
    [Fact]
    public void SoftDelete_MarksAccountDeletedAndPreventsSignIn()
    {
        var createdAt = new DateTime(2026, 9, 30, 8, 0, 0, DateTimeKind.Utc);
        var deletedAt = createdAt.AddHours(1);
        var actorAccountId = Guid.NewGuid();
        var account = CreateActiveAccount(createdAt);

        account.SoftDelete(actorAccountId, "Employee left the company", deletedAt);

        Assert.True(account.IsDeleted);
        Assert.Equal(deletedAt, account.DeletedAt);
        Assert.Equal(actorAccountId, account.DeletedByAccountId);
        Assert.Equal("Employee left the company", account.DeletionReason);
        Assert.Equal(AccountStatus.Locked, account.Status);
        Assert.False(account.CanSignIn());
    }

    [Fact]
    public void SoftDelete_WhenAlreadyDeleted_Throws()
    {
        var utcNow = DateTime.UtcNow;
        var account = CreateActiveAccount(utcNow);
        account.SoftDelete(Guid.NewGuid(), "First deletion", utcNow.AddMinutes(1));

        Assert.Throws<InvalidOperationException>(() =>
            account.SoftDelete(Guid.NewGuid(), "Second deletion", utcNow.AddMinutes(2)));
    }

    [Fact]
    public void SoftDelete_WithoutReason_Throws()
    {
        var account = CreateActiveAccount(DateTime.UtcNow);

        Assert.Throws<ArgumentException>(() =>
            account.SoftDelete(Guid.NewGuid(), " ", DateTime.UtcNow));
    }

    [Fact]
    public void Restore_ClearsDeletionDataAndKeepsAccountLocked()
    {
        var utcNow = DateTime.UtcNow;
        var account = CreateActiveAccount(utcNow);
        account.SoftDelete(Guid.NewGuid(), "Temporary deletion", utcNow.AddMinutes(1));

        account.Restore(utcNow.AddMinutes(2));

        Assert.False(account.IsDeleted);
        Assert.Null(account.DeletedAt);
        Assert.Null(account.DeletedByAccountId);
        Assert.Null(account.DeletionReason);
        Assert.Equal(AccountStatus.Locked, account.Status);
        Assert.False(account.CanSignIn());
    }

    private static Account CreateActiveAccount(DateTime utcNow)
    {
        var account = Account.RegisterWithPassword(
            "staff@staff.tourtravel",
            "hashed-password",
            phoneNumber: null,
            utcNow);
        account.ConfirmEmail(utcNow);
        return account;
    }
}
