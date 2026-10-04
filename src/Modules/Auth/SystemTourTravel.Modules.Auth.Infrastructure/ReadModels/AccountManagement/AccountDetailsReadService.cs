using Dapper;
using Microsoft.Data.SqlClient;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;
using SystemTourTravel.Modules.Auth.Application.Features.AccountManagement.GetAccount;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.AccountManagement;

public sealed class AccountDetailsReadService(string connectionString) : IAccountDetailsReadService
{
    public async Task<AccountResponse?> GetByIdAsync(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            AccountDetailsReadSql.GetById,
            new { AccountId = accountId },
            cancellationToken: cancellationToken);
        using var result = await connection.QueryMultipleAsync(command);
        var account = await result.ReadSingleOrDefaultAsync<AccountDetailsRow>();
        var roles = (await result.ReadAsync<AccountRoleRow>()).ToArray();
        var directPermissions = (await result.ReadAsync<AccountDirectPermissionRow>()).ToArray();
        var effectivePermissions = (await result.ReadAsync<AccountEffectivePermissionRow>()).ToArray();

        if (account is null)
        {
            return null;
        }

        return new AccountResponse(
            account.AccountId,
            account.Email,
            account.EmailVerified,
            ((AccountStatus)account.Status).ToString(),
            account.CreatedAt,
            account.UpdatedAt,
            roles.Select(item => item.Code).OrderBy(code => code).ToArray(),
            directPermissions.Select(item => item.PermissionId).OrderBy(id => id).ToArray(),
            directPermissions.Select(item => item.Code).OrderBy(code => code).ToArray(),
            effectivePermissions
                .Select(item => item.Code)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(code => code)
                .ToArray(),
            account.Version);
    }
}
