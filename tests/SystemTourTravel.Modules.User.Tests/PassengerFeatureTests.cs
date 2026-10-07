using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Features.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;
using SystemTourTravel.Modules.User.Presentation.Requests;
using Xunit;

namespace SystemTourTravel.Modules.User.Tests;

public sealed class PassengerFeatureTests
{
    private static readonly PassengerResponse Passenger = new(
        Guid.NewGuid(),
        "Passenger",
        new DateOnly(1990, 1, 1),
        1,
        "ID123",
        "+84123456789",
        "Family",
        new DateTime(2026, 10, 7, 3, 0, 0, DateTimeKind.Utc),
        null);

    [Fact]
    public async Task List_uses_current_account_and_requested_page()
    {
        var userId = Guid.NewGuid();
        var reader = new StubPassengerReader(
            new PagedPassengerResponse(2, 25, 1, [Passenger]),
            Passenger);
        var handler = new GetPassengersQueryHandler(new StubCurrentUser(userId), reader);

        var result = await handler.Handle(new GetPassengersQuery(2, 25), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(userId, reader.RequestedUserId);
        Assert.Equal(2, reader.RequestedPage);
        Assert.Equal(25, reader.RequestedPageSize);
    }

    [Fact]
    public async Task Detail_hides_missing_or_cross_account_passenger_as_not_found()
    {
        var reader = new StubPassengerReader(
            new PagedPassengerResponse(1, 20, 0, []),
            null);
        var handler = new GetPassengerByIdQueryHandler(
            new StubCurrentUser(Guid.NewGuid()),
            reader);

        var result = await handler.Handle(
            new GetPassengerByIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("PassengerNotFound", result.Error?.Code);
        Assert.NotNull(reader.RequestedPassengerId);
    }

    [Fact]
    public async Task Create_does_not_accept_a_client_user_id()
    {
        var userId = Guid.NewGuid();
        var writer = new StubPassengerWriter
        {
            CreateResult = new PassengerWriteResult(PassengerWriteStatus.Created, Passenger)
        };
        var handler = new CreatePassengerCommandHandler(new StubCurrentUser(userId), writer);

        var result = await handler.Handle(
            new CreatePassengerCommand(ValidInput()),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(userId, writer.RequestedUserId);
        Assert.DoesNotContain(
            typeof(SavePassengerRequest).GetProperties(),
            property => property.Name == "UserId");
    }

    [Fact]
    public async Task Update_and_delete_map_inaccessible_passenger_to_not_found()
    {
        var writer = new StubPassengerWriter
        {
            UpdateResult = new PassengerWriteResult(PassengerWriteStatus.NotFound, null),
            DeleteResult = new PassengerWriteResult(PassengerWriteStatus.NotFound, null)
        };
        var currentUser = new StubCurrentUser(Guid.NewGuid());
        var passengerId = Guid.NewGuid();

        var update = await new UpdatePassengerCommandHandler(currentUser, writer).Handle(
            new UpdatePassengerCommand(passengerId, ValidInput()),
            CancellationToken.None);
        var delete = await new DeletePassengerCommandHandler(currentUser, writer).Handle(
            new DeletePassengerCommand(passengerId),
            CancellationToken.None);

        Assert.Equal("PassengerNotFound", update.Error?.Code);
        Assert.Equal("PassengerNotFound", delete.Error?.Code);
        Assert.Equal(passengerId, writer.RequestedPassengerId);
    }

    [Fact]
    public async Task Missing_current_user_stops_before_persistence()
    {
        var reader = new StubPassengerReader(
            new PagedPassengerResponse(1, 20, 0, []),
            null);
        var handler = new GetPassengersQueryHandler(new StubCurrentUser(null), reader);

        var result = await handler.Handle(
            new GetPassengersQuery(1, 20),
            CancellationToken.None);

        Assert.Equal("CurrentUserUnavailable", result.Error?.Code);
        Assert.Null(reader.RequestedUserId);
    }

    [Fact]
    public void Validators_enforce_pagination_and_storage_contract()
    {
        var pageResult = new GetPassengersQueryValidator().Validate(new GetPassengersQuery(0, 101));
        var inputResult = new PassengerInputValidator().Validate(new PassengerInput(
            " ",
            DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1),
            3,
            "SỐ-123",
            new string('1', 16),
            new string('A', 51)));

        Assert.False(pageResult.IsValid);
        Assert.Contains(pageResult.Errors, error => error.PropertyName == nameof(GetPassengersQuery.Page));
        Assert.Contains(pageResult.Errors, error => error.PropertyName == nameof(GetPassengersQuery.PageSize));
        Assert.False(inputResult.IsValid);
        Assert.Contains(inputResult.Errors, error => error.PropertyName == nameof(PassengerInput.FullName));
        Assert.Contains(inputResult.Errors, error => error.PropertyName == nameof(PassengerInput.DateOfBirth));
        Assert.Contains(inputResult.Errors, error => error.PropertyName == nameof(PassengerInput.Gender));
        Assert.Contains(inputResult.Errors, error => error.PropertyName == nameof(PassengerInput.IdentityNumber));
        Assert.Contains(inputResult.Errors, error => error.PropertyName == nameof(PassengerInput.PhoneNumber));
        Assert.Contains(inputResult.Errors, error => error.PropertyName == nameof(PassengerInput.Relationship));
    }

    private static PassengerInput ValidInput()
    {
        return new PassengerInput("Passenger", null, null, null, null, null);
    }

    private sealed class StubCurrentUser(Guid? accountId) : ICurrentUserContext
    {
        public Guid? AccountId { get; } = accountId;
    }

    private sealed class StubPassengerReader(
        PagedPassengerResponse page,
        PassengerResponse? passenger) : IPassengerReadService
    {
        public Guid? RequestedUserId { get; private set; }
        public Guid? RequestedPassengerId { get; private set; }
        public int? RequestedPage { get; private set; }
        public int? RequestedPageSize { get; private set; }

        public Task<PagedPassengerResponse> GetPageAsync(
            Guid userId,
            int requestedPage,
            int pageSize,
            CancellationToken cancellationToken)
        {
            RequestedUserId = userId;
            RequestedPage = requestedPage;
            RequestedPageSize = pageSize;
            return Task.FromResult(page);
        }

        public Task<PassengerResponse?> GetByIdAsync(
            Guid userId,
            Guid passengerId,
            CancellationToken cancellationToken)
        {
            RequestedUserId = userId;
            RequestedPassengerId = passengerId;
            return Task.FromResult(passenger);
        }
    }

    private sealed class StubPassengerWriter : IPassengerWriter
    {
        public PassengerWriteResult CreateResult { get; init; } = new(PassengerWriteStatus.Created, Passenger);
        public PassengerWriteResult UpdateResult { get; init; } = new(PassengerWriteStatus.Updated, Passenger);
        public PassengerWriteResult DeleteResult { get; init; } = new(PassengerWriteStatus.Deleted, null);
        public Guid? RequestedUserId { get; private set; }
        public Guid? RequestedPassengerId { get; private set; }

        public Task<PassengerWriteResult> CreateAsync(
            Guid userId,
            PassengerInput input,
            DateOnly utcToday,
            DateTime utcNow,
            CancellationToken cancellationToken)
        {
            RequestedUserId = userId;
            return Task.FromResult(CreateResult);
        }

        public Task<PassengerWriteResult> UpdateAsync(
            Guid userId,
            Guid passengerId,
            PassengerInput input,
            DateOnly utcToday,
            DateTime utcNow,
            CancellationToken cancellationToken)
        {
            RequestedUserId = userId;
            RequestedPassengerId = passengerId;
            return Task.FromResult(UpdateResult);
        }

        public Task<PassengerWriteResult> SoftDeleteAsync(
            Guid userId,
            Guid passengerId,
            DateTime utcNow,
            CancellationToken cancellationToken)
        {
            RequestedUserId = userId;
            RequestedPassengerId = passengerId;
            return Task.FromResult(DeleteResult);
        }
    }
}
