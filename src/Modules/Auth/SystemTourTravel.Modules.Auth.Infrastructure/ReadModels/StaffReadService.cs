using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;
using SystemTourTravel.Modules.Auth.Application.Common.Auth;
using SystemTourTravel.Modules.Auth.Application.Features.StaffManagement;
using SystemTourTravel.Modules.Auth.Domain.Users;

namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels;

public sealed class StaffReadService(string connectionString) : IStaffReadService
{
    public async Task<PagedStaffResponse> GetStaffsAsync(
        string? search,
        UserStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT COUNT(DISTINCT u.Id)
            FROM dbo.Users u
            INNER JOIN dbo.UserRoles ur ON ur.UserId = u.Id
            INNER JOIN dbo.Roles r ON r.Id = ur.RoleId
            WHERE u.IsDeleted = 0
              AND r.Code = @StaffRoleCode
              AND (@Search IS NULL OR u.Email LIKE @Search)
              AND (@Status IS NULL OR u.Status = @Status);

            SELECT DISTINCT
                u.Id AS UserId,
                u.Email,
                u.EmailVerified,
                u.Status,
                u.Created_At AS CreatedAt,
                u.Update_At AS UpdatedAt
            FROM dbo.Users u
            INNER JOIN dbo.UserRoles ur ON ur.UserId = u.Id
            INNER JOIN dbo.Roles r ON r.Id = ur.RoleId
            WHERE u.IsDeleted = 0
              AND r.Code = @StaffRoleCode
              AND (@Search IS NULL OR u.Email LIKE @Search)
              AND (@Status IS NULL OR u.Status = @Status)
            ORDER BY u.Created_At DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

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

        var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);
        using var result = await connection.QueryMultipleAsync(command);
        var totalCount = await result.ReadSingleAsync<int>();
        var rows = (await result.ReadAsync<StaffRow>()).ToArray();
        var items = await LoadResponsesAsync(connection, rows, cancellationToken);

        return new PagedStaffResponse(page, pageSize, totalCount, items);
    }

    public async Task<StaffResponse?> GetStaffByIdAsync(
        Guid staffId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                u.Id AS UserId,
                u.Email,
                u.EmailVerified,
                u.Status,
                u.Created_At AS CreatedAt,
                u.Update_At AS UpdatedAt
            FROM dbo.Users u
            WHERE u.Id = @StaffId
              AND u.IsDeleted = 0
              AND EXISTS
              (
                  SELECT 1
                  FROM dbo.UserRoles ur
                  INNER JOIN dbo.Roles r ON r.Id = ur.RoleId
                  WHERE ur.UserId = u.Id AND r.Code = @StaffRoleCode
              );
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            sql,
            new { StaffId = staffId, StaffRoleCode = AuthRoleCodes.Staff },
            cancellationToken: cancellationToken);
        var row = await connection.QuerySingleOrDefaultAsync<StaffRow>(command);

        if (row is null)
        {
            return null;
        }

        var responses = await LoadResponsesAsync(connection, [row], cancellationToken);
        return responses.Single();
    }

    private static async Task<IReadOnlyCollection<StaffResponse>> LoadResponsesAsync(
        IDbConnection connection,
        IReadOnlyCollection<StaffRow> rows,
        CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        const string sql = """
            SELECT ur.UserId, r.Code
            FROM dbo.UserRoles ur
            INNER JOIN dbo.Roles r ON r.Id = ur.RoleId
            WHERE ur.UserId IN @UserIds;

            SELECT up.UserId, p.Id AS PermissionId, p.Code
            FROM dbo.UserPermissions up
            INNER JOIN dbo.Permissions p ON p.Id = up.PermissionId
            WHERE up.UserId IN @UserIds;

            SELECT permissionSource.UserId, permissionSource.Code
            FROM
            (
                SELECT ur.UserId, p.Code
                FROM dbo.UserRoles ur
                INNER JOIN dbo.RolePermissions rp ON rp.RoleId = ur.RoleId
                INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionId
                WHERE ur.UserId IN @UserIds

                UNION

                SELECT up.UserId, p.Code
                FROM dbo.UserPermissions up
                INNER JOIN dbo.Permissions p ON p.Id = up.PermissionId
                WHERE up.UserId IN @UserIds
            ) permissionSource;
            """;

        var userIds = rows.Select(row => row.UserId).ToArray();
        var command = new CommandDefinition(sql, new { UserIds = userIds }, cancellationToken: cancellationToken);
        using var result = await connection.QueryMultipleAsync(command);
        var roles = (await result.ReadAsync<RoleRow>()).ToLookup(row => row.UserId);
        var directPermissions = (await result.ReadAsync<PermissionRow>()).ToLookup(row => row.UserId);
        var effectivePermissions = (await result.ReadAsync<PermissionCodeRow>()).ToLookup(row => row.UserId);

        return rows.Select(row => new StaffResponse(
            row.UserId,
            row.Email,
            row.EmailVerified,
            ((UserStatus)row.Status).ToString(),
            row.CreatedAt,
            row.UpdatedAt,
            roles[row.UserId].Select(item => item.Code).OrderBy(code => code).ToArray(),
            directPermissions[row.UserId].Select(item => item.PermissionId).OrderBy(id => id).ToArray(),
            directPermissions[row.UserId].Select(item => item.Code).OrderBy(code => code).ToArray(),
            effectivePermissions[row.UserId]
                .Select(item => item.Code)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(code => code)
                .ToArray()))
            .ToArray();
    }

    private sealed class StaffRow
    {
        public Guid UserId { get; init; }
        public string Email { get; init; } = string.Empty;
        public bool EmailVerified { get; init; }
        public byte Status { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
    }

    private sealed class RoleRow
    {
        public Guid UserId { get; init; }
        public string Code { get; init; } = string.Empty;
    }

    private sealed class PermissionRow
    {
        public Guid UserId { get; init; }
        public int PermissionId { get; init; }
        public string Code { get; init; } = string.Empty;
    }

    private sealed class PermissionCodeRow
    {
        public Guid UserId { get; init; }
        public string Code { get; init; } = string.Empty;
    }
}
