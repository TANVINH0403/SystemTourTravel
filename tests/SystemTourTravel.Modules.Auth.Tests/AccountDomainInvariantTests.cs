using SystemTourTravel.Modules.Auth.Domain.Accounts;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AccountDomainInvariantTests
{
    [Fact]
    public void RegisterWithPassword_NormalizesEmail()
    {
        var account = Account.RegisterWithPassword(
            "  Staff@TourTravel.COM  ",
            "hashed-password",
            phoneNumber: null,
            DateTime.UtcNow);

        Assert.Equal("staff@tourtravel.com", account.Email);
    }

    [Fact]
    public void ConfirmEmail_WhenAccountIsLocked_DoesNotUnlockAccount()
    {
        var utcNow = DateTime.UtcNow;
        var account = Account.RegisterWithPassword(
            "staff@tourtravel.com",
            "hashed-password",
            phoneNumber: null,
            utcNow);
        account.Lock(utcNow.AddMinutes(1));

        account.ConfirmEmail(utcNow.AddMinutes(2));

        Assert.True(account.EmailVerified);
        Assert.Equal(AccountStatus.Locked, account.Status);
        Assert.False(account.CanSignIn());
    }

    [Fact]
    public void AccountRole_CreateWithInvalidIds_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            AccountRole.Create(Guid.Empty, roleId: 1, DateTime.UtcNow));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AccountRole.Create(Guid.NewGuid(), roleId: 0, DateTime.UtcNow));
    }

    [Fact]
    public void AccountPermission_CreateWithInvalidIds_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            AccountPermission.Create(Guid.Empty, permissionId: 1, DateTime.UtcNow));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AccountPermission.Create(Guid.NewGuid(), permissionId: 0, DateTime.UtcNow));
    }

    [Fact]
    public void RolePermission_CreateWithInvalidIds_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RolePermission.Create(roleId: 0, permissionId: 1, DateTime.UtcNow));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RolePermission.Create(roleId: 1, permissionId: 0, DateTime.UtcNow));
    }

    [Fact]
    public void AccountOtp_CreateUsesCanonicalPurposeAndNormalizesEmail()
    {
        var utcNow = DateTime.UtcNow;

        var otp = AccountOtp.CreateRegisterOtp(
            Guid.NewGuid(),
            "  Staff@TourTravel.COM  ",
            "otp-hash",
            utcNow.AddMinutes(5),
            utcNow);

        Assert.Equal(AccountOtpPurposes.Register, otp.Purpose);
        Assert.Equal("staff@tourtravel.com", otp.Email);
    }
}
