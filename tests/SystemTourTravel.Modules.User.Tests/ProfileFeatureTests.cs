using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Profiles;
using SystemTourTravel.Modules.User.Application.Features.Profile;
using SystemTourTravel.Modules.User.Application.Profiles;
using Xunit;

namespace SystemTourTravel.Modules.User.Tests;

public sealed class ProfileFeatureTests
{
    private static readonly CustomerProfileResponse Profile = new(
        "Customer", new DateOnly(1990, 1, 1), null, 1, null, "ID123");

    [Fact]
    public async Task Get_uses_current_account_id()
    {
        var accountId = Guid.NewGuid();
        var reader = new StubProfileReader(Profile);
        var handler = new GetMyProfileQueryHandler(new StubCurrentUser(accountId), reader);

        var result = await handler.Handle(new GetMyProfileQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(Profile, result.Value);
        Assert.Equal(accountId, reader.RequestedUserId);
    }

    [Fact]
    public async Task Get_returns_not_found_when_profile_does_not_exist()
    {
        var handler = new GetMyProfileQueryHandler(
            new StubCurrentUser(Guid.NewGuid()),
            new StubProfileReader(null));

        var result = await handler.Handle(new GetMyProfileQuery(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("ProfileNotFound", result.Error?.Code);
    }

    [Fact]
    public async Task Get_rejects_missing_current_user()
    {
        var reader = new StubProfileReader(Profile);
        var handler = new GetMyProfileQueryHandler(new StubCurrentUser(null), reader);

        var result = await handler.Handle(new GetMyProfileQuery(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("CurrentUserUnavailable", result.Error?.Code);
        Assert.Null(reader.RequestedUserId);
    }

    [Theory]
    [InlineData(CustomerProfileWriteStatus.Created, true)]
    [InlineData(CustomerProfileWriteStatus.Updated, false)]
    public async Task Put_returns_created_or_updated_status(
        CustomerProfileWriteStatus status,
        bool expectedCreated)
    {
        var accountId = Guid.NewGuid();
        var writer = new StubProfileWriter(new CustomerProfileWriteResult(status, Profile));
        var handler = new UpdateMyProfileCommandHandler(new StubCurrentUser(accountId), writer);

        var result = await handler.Handle(ValidCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedCreated, result.Value?.Created);
        Assert.Equal(accountId, writer.RequestedUserId);
        Assert.Equal("Customer", writer.Input?.FullName);
    }

    [Fact]
    public async Task Put_maps_identity_number_conflict()
    {
        var writer = new StubProfileWriter(new CustomerProfileWriteResult(
            CustomerProfileWriteStatus.IdentityNumberConflict,
            null));
        var handler = new UpdateMyProfileCommandHandler(new StubCurrentUser(Guid.NewGuid()), writer);

        var result = await handler.Handle(ValidCommand(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("IdentityNumberAlreadyExists", result.Error?.Code);
    }

    [Fact]
    public async Task Put_rejects_missing_current_user_before_write()
    {
        var writer = new StubProfileWriter(new CustomerProfileWriteResult(
            CustomerProfileWriteStatus.Created,
            Profile));
        var handler = new UpdateMyProfileCommandHandler(new StubCurrentUser(null), writer);

        var result = await handler.Handle(ValidCommand(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("CurrentUserUnavailable", result.Error?.Code);
        Assert.Null(writer.RequestedUserId);
    }

    [Fact]
    public void Validator_accepts_contract_and_rejects_invalid_values()
    {
        var validator = new UpdateMyProfileCommandValidator();
        Assert.True(validator.Validate(ValidCommand()).IsValid);

        var invalid = new UpdateMyProfileCommand(
            " ",
            DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1),
            "http://example.com/avatar.jpg",
            3,
            new string('A', 256),
            "SỐ-123");
        var result = validator.Validate(invalid);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.FullName));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.DateOfBirth));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.AvatarUrl));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.Gender));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.Address));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.IdentityNumber));
    }

    [Fact]
    public void Validator_enforces_storage_lengths()
    {
        var validator = new UpdateMyProfileCommandValidator();
        var command = new UpdateMyProfileCommand(
            new string('A', 151),
            null,
            $"https://example.com/{new string('a', 481)}",
            null,
            new string('A', 256),
            new string('A', 31));

        var result = validator.Validate(command);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.FullName));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.AvatarUrl));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.Address));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateMyProfileCommand.IdentityNumber));
    }

    [Fact]
    public void Update_contract_does_not_accept_a_client_user_id()
    {
        Assert.DoesNotContain(
            typeof(UpdateMyProfileCommand).GetProperties(),
            property => property.Name == "UserId");
    }

    private static UpdateMyProfileCommand ValidCommand()
    {
        return new UpdateMyProfileCommand("Customer", null, null, null, null, null);
    }

    private sealed class StubCurrentUser(Guid? accountId) : ICurrentUserContext
    {
        public Guid? AccountId { get; } = accountId;
    }

    private sealed class StubProfileReader(CustomerProfileResponse? profile) : ICustomerProfileReadService
    {
        public Guid? RequestedUserId { get; private set; }

        public Task<CustomerProfileResponse?> GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken)
        {
            RequestedUserId = userId;
            return Task.FromResult(profile);
        }
    }

    private sealed class StubProfileWriter(CustomerProfileWriteResult result) : ICustomerProfileWriter
    {
        public Guid? RequestedUserId { get; private set; }
        public CustomerProfileInput? Input { get; private set; }

        public Task<CustomerProfileWriteResult> UpsertAsync(
            Guid userId,
            CustomerProfileInput input,
            DateOnly utcToday,
            CancellationToken cancellationToken)
        {
            RequestedUserId = userId;
            Input = input;
            return Task.FromResult(result);
        }
    }
}
