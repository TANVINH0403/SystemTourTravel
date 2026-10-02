using System.Text.Json;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.UpdateAccountStatus;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement.UpdateStaffStatus;
using SystemTourTravel.Modules.Auth.Domain.Accounts;
using SystemTourTravel.Modules.Auth.Presentation.Requests.AccountManagement;
using Xunit;

namespace SystemTourTravel.Modules.Auth.Tests;

public sealed class AccountStatusCommandValidatorTests
{
    [Theory]
    [InlineData(AccountStatus.Active)]
    [InlineData(AccountStatus.Locked)]
    public void UpdateAccountStatus_WithSupportedStatus_IsValid(AccountStatus status)
    {
        var command = new UpdateAccountStatusCommand(Guid.NewGuid(), status);

        var result = new UpdateAccountStatusCommandValidator().Validate(command);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(AccountStatus.PendingVerification)]
    [InlineData((AccountStatus)99)]
    public void UpdateAccountStatus_WithUnsupportedStatus_IsInvalid(AccountStatus status)
    {
        var command = new UpdateAccountStatusCommand(Guid.NewGuid(), status);

        var result = new UpdateAccountStatusCommandValidator().Validate(command);

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(AccountStatus.Active)]
    [InlineData(AccountStatus.Locked)]
    public void UpdateStaffStatus_WithSupportedStatus_IsValid(AccountStatus status)
    {
        var command = new UpdateStaffStatusCommand(Guid.NewGuid(), status);

        var result = new UpdateStaffStatusCommandValidator().Validate(command);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(AccountStatus.PendingVerification)]
    [InlineData((AccountStatus)99)]
    public void UpdateStaffStatus_WithUnsupportedStatus_IsInvalid(AccountStatus status)
    {
        var command = new UpdateStaffStatusCommand(Guid.NewGuid(), status);

        var result = new UpdateStaffStatusCommandValidator().Validate(command);

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("Active", AccountStatus.Active)]
    [InlineData("locked", AccountStatus.Locked)]
    public void UpdateAccountStatusRequest_WithNamedStatus_DeserializesEnum(
        string status,
        AccountStatus expected)
    {
        var request = JsonSerializer.Deserialize<UpdateAccountStatusRequest>(
            $$"""{"Status":"{{status}}"}""");

        Assert.NotNull(request);
        Assert.Equal(expected, request.Status);
    }

    [Theory]
    [InlineData("{\"Status\":2}")]
    [InlineData("{\"Status\":\"Unknown\"}")]
    public void UpdateAccountStatusRequest_WithInvalidJsonValue_Throws(string json)
    {
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<UpdateAccountStatusRequest>(json));
    }
}
