using Dapper;
using Microsoft.Data.SqlClient;
using SystemTourTravel.Modules.User.Application.Abstractions.Passengers;
using SystemTourTravel.Modules.User.Application.Passengers;

namespace SystemTourTravel.Modules.User.Infrastructure.ReadModels;

public sealed class PassengerReadService(string connectionString) : IPassengerReadService
{
    public async Task<PagedPassengerResponse> GetPageAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Passengers
            WHERE UserId = @UserId
              AND IsDeleted = 0;

            SELECT
                Id,
                FullName,
                DateOfBirth,
                Gender,
                IdentityNumber,
                PhoneNumber,
                Relationship,
                Created_At AS CreatedAt,
                Update_At AS UpdatedAt
            FROM dbo.Passengers
            WHERE UserId = @UserId
              AND IsDeleted = 0
            ORDER BY Created_At DESC, Id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        var parameters = new
        {
            UserId = userId,
            Offset = (long)(page - 1) * pageSize,
            PageSize = pageSize
        };

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        using var result = await connection.QueryMultipleAsync(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
        var totalCount = await result.ReadSingleAsync<int>();
        var rows = (await result.ReadAsync<PassengerRow>()).ToArray();

        return new PagedPassengerResponse(
            page,
            pageSize,
            totalCount,
            rows.Select(Map).ToArray());
    }

    public async Task<PassengerResponse?> GetByIdAsync(
        Guid userId,
        Guid passengerId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                Id,
                FullName,
                DateOfBirth,
                Gender,
                IdentityNumber,
                PhoneNumber,
                Relationship,
                Created_At AS CreatedAt,
                Update_At AS UpdatedAt
            FROM dbo.Passengers
            WHERE Id = @PassengerId
              AND UserId = @UserId
              AND IsDeleted = 0;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var row = await connection.QuerySingleOrDefaultAsync<PassengerRow>(
            new CommandDefinition(
                sql,
                new { PassengerId = passengerId, UserId = userId },
                cancellationToken: cancellationToken));

        return row is null ? null : Map(row);
    }

    private static PassengerResponse Map(PassengerRow row)
    {
        return new PassengerResponse(
            row.Id,
            row.FullName,
            row.DateOfBirth is null ? null : DateOnly.FromDateTime(row.DateOfBirth.Value),
            row.Gender,
            row.IdentityNumber,
            row.PhoneNumber,
            row.Relationship,
            AsUtc(row.CreatedAt),
            row.UpdatedAt is null ? null : AsUtc(row.UpdatedAt.Value));
    }

    private static DateTime AsUtc(DateTime value)
    {
        return DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }

    internal sealed class PassengerRow
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public byte? Gender { get; set; }
        public string? IdentityNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Relationship { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
