namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.PermissionManagement;

internal static class PermissionReadSql
{
    public const string GetPermissions = """
        SELECT
            p.Id,
            p.Code,
            p.Name,
            p.[Group],
            p.Description,
            p.IsActive,
            p.IsSystem,
            p.Version
        FROM dbo.Permissions p
        WHERE @IncludeInactive = 1 OR p.IsActive = 1
        ORDER BY p.[Group], p.Code;
        """;
}
