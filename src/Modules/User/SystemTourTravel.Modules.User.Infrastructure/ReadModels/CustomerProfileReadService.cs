using Dapper;
using Microsoft.Data.SqlClient;
using SystemTourTravel.Modules.User.Application.Abstractions.Profiles;
using SystemTourTravel.Modules.User.Application.Profiles;

namespace SystemTourTravel.Modules.User.Infrastructure.ReadModels;

public sealed class CustomerProfileReadService(string connectionString) : ICustomerProfileReadService
{
    public async Task<CustomerProfileResponse?> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                FullName,
                DateOfBirth,
                AvatarUrl,
                Gender,
                Address,
                IdentityNumber
            FROM dbo.CustomerProfiles
            WHERE UserId = @UserId;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var row = await connection.QuerySingleOrDefaultAsync<CustomerProfileRow>(
            new CommandDefinition(sql, new { UserId = userId }, cancellationToken: cancellationToken));

        return row is null
            ? null
            : new CustomerProfileResponse(
                row.FullName,
                row.DateOfBirth is null ? null : DateOnly.FromDateTime(row.DateOfBirth.Value),
                row.AvatarUrl,
                row.Gender,
                row.Address,
                row.IdentityNumber);
    }

    internal sealed class CustomerProfileRow
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? AvatarUrl { get; set; }
        public byte? Gender { get; set; }
        public string? Address { get; set; }
        public string? IdentityNumber { get; set; }
    }
}
