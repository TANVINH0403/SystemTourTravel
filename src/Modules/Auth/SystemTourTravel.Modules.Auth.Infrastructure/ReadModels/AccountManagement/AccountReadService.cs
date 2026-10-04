using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount.GetAccounts;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.AccountManagement;

public sealed class AccountReadService(string connectionString) : IAccountReadService
{
    public async Task<PagedAccountResponse> GetAccountsAsync(
        string? search,
        string? roleCode,
        AccountStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var parameters = new
        {
            Search = string.IsNullOrWhiteSpace(search)
                ? null
                : $"%{search.Trim().ToLowerInvariant()}%",
            RoleCode = string.IsNullOrWhiteSpace(roleCode)
                ? null
                : roleCode.Trim().ToUpperInvariant(),
            Status = status is null ? null : (byte?)status.Value,
            Offset = (page - 1) * pageSize,
            PageSize = pageSize
        };

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            AccountReadSql.GetPagedAccounts,
            parameters,
            cancellationToken: cancellationToken);
        int totalCount;
        AccountListRow[] rows;

        using (var result = await connection.QueryMultipleAsync(command))
        {
            totalCount = await result.ReadSingleAsync<int>();
            rows = (await result.ReadAsync<AccountListRow>()).ToArray();
        }

        var roles = await LoadRolesAsync(connection, rows, cancellationToken);
        var items = rows.Select(row => MapResponse(row, roles[row.AccountId])).ToArray();

        return new PagedAccountResponse(page, pageSize, totalCount, items);
    }

    private static async Task<ILookup<Guid, AccountRoleRow>> LoadRolesAsync(
        IDbConnection connection,
        IReadOnlyCollection<AccountListRow> rows,
        CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return Array.Empty<AccountRoleRow>().ToLookup(row => row.AccountId);
        }

        var command = new CommandDefinition(
            AccountReadSql.GetRolesByAccountIds,
            new { AccountIds = rows.Select(row => row.AccountId).ToArray() },
            cancellationToken: cancellationToken);
        var roleRows = await connection.QueryAsync<AccountRoleRow>(command);

        return roleRows.ToLookup(row => row.AccountId);
    }

    private static AccountListItemResponse MapResponse(
        AccountListRow row,
        IEnumerable<AccountRoleRow> roles)
    {
        return new AccountListItemResponse(
            row.AccountId,
            row.Email,
            row.EmailVerified,
            ((AccountStatus)row.Status).ToString(),
            row.CreatedAt,
            row.UpdatedAt,
            roles.Select(item => item.Code).OrderBy(code => code).ToArray(),
            row.Version);
    }
}
