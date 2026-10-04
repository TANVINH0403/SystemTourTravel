namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.AccountManagement;

internal static class AccountDetailsReadSql
{
    public const string GetById = """
        SELECT
            u.Id AS AccountId,
            u.Email,
            u.EmailVerified,
            u.Status,
            u.Version,
            u.Created_At AS CreatedAt,
            u.Update_At AS UpdatedAt
        FROM dbo.Users u
        WHERE u.Id = @AccountId
          AND u.IsDeleted = 0;

        SELECT ur.UserId AS AccountId, r.Code
        FROM dbo.UserRoles ur
        INNER JOIN dbo.Users u ON u.Id = ur.UserId AND u.IsDeleted = 0
        INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
        WHERE ur.UserId = @AccountId;

        SELECT up.UserId AS AccountId, p.Id AS PermissionId, p.Code
        FROM dbo.UserPermissions up
        INNER JOIN dbo.Users u ON u.Id = up.UserId AND u.IsDeleted = 0
        INNER JOIN dbo.Permissions p ON p.Id = up.PermissionId AND p.IsActive = 1
        WHERE up.UserId = @AccountId;

        SELECT permissionSource.UserId AS AccountId, permissionSource.Code
        FROM
        (
            SELECT ur.UserId, p.Code
            FROM dbo.UserRoles ur
            INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
            INNER JOIN dbo.RolePermissions rp ON rp.RoleId = ur.RoleId
            INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionId AND p.IsActive = 1
            WHERE ur.UserId = @AccountId

            UNION

            SELECT up.UserId, p.Code
            FROM dbo.UserPermissions up
            INNER JOIN dbo.Permissions p ON p.Id = up.PermissionId AND p.IsActive = 1
            WHERE up.UserId = @AccountId
        ) permissionSource
        INNER JOIN dbo.Users u ON u.Id = permissionSource.UserId AND u.IsDeleted = 0;
        """;
}
