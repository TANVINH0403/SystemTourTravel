using SystemTourTravel.Modules.User.Domain.Profiles;
using Xunit;

namespace SystemTourTravel.Modules.User.Tests;

public sealed class CustomerProfileDomainTests
{
    private static readonly DateOnly Today = new(2026, 10, 7);

    [Fact]
    public void Create_normalizes_profile_values()
    {
        var profile = CustomerProfile.Create(
            Guid.NewGuid(),
            "  Nguyen Van A  ",
            new DateOnly(1995, 5, 10),
            "  https://cdn.example.com/avatar.jpg  ",
            1,
            "   ",
            "  Ab123  ",
            Today);

        Assert.Equal("Nguyen Van A", profile.FullName);
        Assert.Equal("https://cdn.example.com/avatar.jpg", profile.AvatarUrl);
        Assert.Null(profile.Address);
        Assert.Equal("Ab123", profile.IdentityNumber);
    }

    [Fact]
    public void Update_replaces_optional_values_with_null()
    {
        var profile = CustomerProfile.Create(
            Guid.NewGuid(), "Customer", null, "https://example.com/a.jpg", 0, "Address", "ABC", Today);

        profile.Update("Updated", null, " ", null, "", null, Today);

        Assert.Equal("Updated", profile.FullName);
        Assert.Null(profile.AvatarUrl);
        Assert.Null(profile.Gender);
        Assert.Null(profile.Address);
        Assert.Null(profile.IdentityNumber);
    }

    [Fact]
    public void Create_rejects_future_date_of_birth()
    {
        Assert.Throws<ArgumentException>(() => CustomerProfile.Create(
            Guid.NewGuid(), "Customer", Today.AddDays(1), null, null, null, null, Today));
    }

    [Theory]
    [InlineData("http://example.com/avatar.jpg")]
    [InlineData("avatar.jpg")]
    public void Create_rejects_non_https_avatar_url(string avatarUrl)
    {
        Assert.Throws<ArgumentException>(() => CustomerProfile.Create(
            Guid.NewGuid(), "Customer", null, avatarUrl, null, null, null, Today));
    }

    [Fact]
    public void Create_rejects_gender_outside_schema_range()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CustomerProfile.Create(
            Guid.NewGuid(), "Customer", null, null, 3, null, null, Today));
    }

    [Fact]
    public void Create_rejects_non_ascii_identity_number()
    {
        Assert.Throws<ArgumentException>(() => CustomerProfile.Create(
            Guid.NewGuid(), "Customer", null, null, null, null, "SỐ-123", Today));
    }
}
