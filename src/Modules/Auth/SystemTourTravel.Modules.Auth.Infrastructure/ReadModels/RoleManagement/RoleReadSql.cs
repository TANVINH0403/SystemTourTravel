namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.RoleManagement;

internal static class RoleReadSql
{
    public const string GetRoles = """
        SELECT
            r.Id,
            r.Code,
            r.Role_Name AS RoleName,
            r.Description,
            r.IsActive,
            r.IsSystem,
            r.Version
        FROM dbo.Roles r
        WHERE @IncludeInactive = 1 OR r.IsActive = 1
        ORDER BY r.Code;

        SELECT rp.RoleId, p.Code
        FROM dbo.RolePermissions rp
        INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionId
        ORDER BY rp.RoleId, p.Code;
        """;
}
