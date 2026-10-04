using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.StaffManagement;

public sealed class StaffReadService(string connectionString) : IStaffReadService
{
    public async Task<PagedStaffResponse> GetStaffsAsync(
        string? search,
        AccountStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var parameters = new
        {
            StaffRoleCode = AuthRoleCodes.Staff,
            Search = string.IsNullOrWhiteSpace(search) ? null : $"%{search.Trim().ToLowerInvariant()}%",
            Status = status is null ? null : (byte?)status.Value,
            Offset = (page - 1) * pageSize,
            PageSize = pageSize
        };

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            StaffReadSql.GetPagedStaff,
            parameters,
            cancellationToken: cancellationToken);
        int totalCount;
        StaffListRow[] rows;

        using (var result = await connection.QueryMultipleAsync(command))
        {
            totalCount = await result.ReadSingleAsync<int>();
            rows = (await result.ReadAsync<StaffListRow>()).ToArray();
        }

        var items = await LoadResponsesAsync(connection, rows, cancellationToken);

        return new PagedStaffResponse(page, pageSize, totalCount, items);
    }

    public async Task<StaffResponse?> GetStaffByIdAsync(
        Guid staffId,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            StaffReadSql.GetStaffById,
            new { StaffId = staffId, StaffRoleCode = AuthRoleCodes.Staff },
            cancellationToken: cancellationToken);
        var row = await connection.QuerySingleOrDefaultAsync<StaffListRow>(command);

        if (row is null)
        {
            return null;
        }

        var responses = await LoadResponsesAsync(connection, [row], cancellationToken);
        return responses.Single();
    }

    private static async Task<IReadOnlyCollection<StaffResponse>> LoadResponsesAsync(
        IDbConnection connection,
        IReadOnlyCollection<StaffListRow> rows,
        CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var accountIds = rows.Select(row => row.AccountId).ToArray();
        var command = new CommandDefinition(
            StaffReadSql.GetAccessDetailsByAccountIds,
            new { AccountIds = accountIds },
            cancellationToken: cancellationToken);
        using var result = await connection.QueryMultipleAsync(command);
        var roles = (await result.ReadAsync<StaffRoleRow>()).ToLookup(row => row.AccountId);
        var directPermissions = (await result.ReadAsync<StaffDirectPermissionRow>()).ToLookup(row => row.AccountId);
        var effectivePermissions = (await result.ReadAsync<StaffEffectivePermissionRow>()).ToLookup(row => row.AccountId);

        return rows.Select(row => MapResponse(
                row,
                roles[row.AccountId],
                directPermissions[row.AccountId],
                effectivePermissions[row.AccountId]))
            .ToArray();
    }

    private static StaffResponse MapResponse(
        StaffListRow row,
        IEnumerable<StaffRoleRow> roles,
        IEnumerable<StaffDirectPermissionRow> directPermissions,
        IEnumerable<StaffEffectivePermissionRow> effectivePermissions)
    {
        var directPermissionItems = directPermissions.ToArray();

        return new StaffResponse(
            row.AccountId,
            row.Email,
            row.EmailVerified,
            ((AccountStatus)row.Status).ToString(),
            row.CreatedAt,
            row.UpdatedAt,
            roles.Select(item => item.Code).OrderBy(code => code).ToArray(),
            directPermissionItems.Select(item => item.PermissionId).OrderBy(id => id).ToArray(),
            directPermissionItems.Select(item => item.Code).OrderBy(code => code).ToArray(),
            effectivePermissions
                .Select(item => item.Code)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(code => code)
                .ToArray(),
            row.Version);
    }
}
