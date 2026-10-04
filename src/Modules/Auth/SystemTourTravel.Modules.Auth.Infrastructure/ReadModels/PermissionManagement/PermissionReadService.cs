using Dapper;
using Microsoft.Data.SqlClient;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Features.PermissionManagement;

namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.PermissionManagement;

public sealed class PermissionReadService(string connectionString) : IPermissionReadService
{
    public async Task<IReadOnlyCollection<PermissionResponse>> GetPermissionsAsync(
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            PermissionReadSql.GetPermissions,
            new { IncludeInactive = includeInactive },
            cancellationToken: cancellationToken);
        var permissions = await connection.QueryAsync<PermissionListRow>(command);

        return permissions.Select(permission => new PermissionResponse(
                permission.Id,
                permission.Code,
                permission.Name,
                permission.Group,
                permission.Description,
                permission.IsActive,
                permission.IsSystem,
                permission.Version))
            .ToArray();
    }
}
