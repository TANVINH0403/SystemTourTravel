using Dapper;
using Microsoft.Data.SqlClient;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Features.RoleManagement;

namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.RoleManagement;

public sealed class RoleReadService(string connectionString) : IRoleReadService
{
    public async Task<IReadOnlyCollection<RoleResponse>> GetRolesAsync(
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            RoleReadSql.GetRoles,
            new { IncludeInactive = includeInactive },
            cancellationToken: cancellationToken);
        using var result = await connection.QueryMultipleAsync(command);
        var roles = (await result.ReadAsync<RoleListRow>()).ToArray();
        var permissions = (await result.ReadAsync<RolePermissionCodeRow>())
            .ToLookup(row => row.RoleId);

        return roles.Select(role => new RoleResponse(
                role.Id,
                role.Code,
                role.RoleName,
                role.Description,
                role.IsActive,
                role.IsSystem,
                permissions[role.Id]
                    .Select(permission => permission.Code)
                    .OrderBy(code => code)
                    .ToArray(),
                role.Version))
            .ToArray();
    }
}
