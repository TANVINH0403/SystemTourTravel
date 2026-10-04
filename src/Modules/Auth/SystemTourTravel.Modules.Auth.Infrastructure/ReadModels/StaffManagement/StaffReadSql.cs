namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.StaffManagement;

internal static class StaffReadSql
{
    public const string GetPagedStaff = """
        SELECT COUNT(DISTINCT u.Id)
        FROM dbo.Users u
        INNER JOIN dbo.UserRoles ur ON ur.UserId = u.Id
        INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
        WHERE u.IsDeleted = 0
          AND r.Code = @StaffRoleCode
          AND (@Search IS NULL OR u.Email LIKE @Search)
          AND (@Status IS NULL OR u.Status = @Status);

        SELECT DISTINCT
            u.Id AS AccountId,
            u.Email,
            u.EmailVerified,
            u.Status,
            u.Version,
            u.Created_At AS CreatedAt,
            u.Update_At AS UpdatedAt
        FROM dbo.Users u
        INNER JOIN dbo.UserRoles ur ON ur.UserId = u.Id
        INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
        WHERE u.IsDeleted = 0
          AND r.Code = @StaffRoleCode
          AND (@Search IS NULL OR u.Email LIKE @Search)
          AND (@Status IS NULL OR u.Status = @Status)
        ORDER BY u.Created_At DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        """;

    public const string GetStaffById = """
        SELECT
            u.Id AS AccountId,
            u.Email,
            u.EmailVerified,
            u.Status,
            u.Version,
            u.Created_At AS CreatedAt,
            u.Update_At AS UpdatedAt
        FROM dbo.Users u
        WHERE u.Id = @StaffId
          AND u.IsDeleted = 0
          AND EXISTS
          (
              SELECT 1
              FROM dbo.UserRoles ur
              INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
              WHERE ur.UserId = u.Id AND r.Code = @StaffRoleCode
          );
        """;

    public const string GetAccessDetailsByAccountIds = """
        SELECT ur.UserId AS AccountId, r.Code
        FROM dbo.UserRoles ur
        INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
        WHERE ur.UserId IN @AccountIds;

        SELECT up.UserId AS AccountId, p.Id AS PermissionId, p.Code
        FROM dbo.UserPermissions up
        INNER JOIN dbo.Permissions p ON p.Id = up.PermissionId AND p.IsActive = 1
        WHERE up.UserId IN @AccountIds;

        SELECT permissionSource.UserId AS AccountId, permissionSource.Code
        FROM
        (
            SELECT ur.UserId, p.Code
            FROM dbo.UserRoles ur
            INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
            INNER JOIN dbo.RolePermissions rp ON rp.RoleId = ur.RoleId
            INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionId AND p.IsActive = 1
            WHERE ur.UserId IN @AccountIds

            UNION

            SELECT up.UserId, p.Code
            FROM dbo.UserPermissions up
            INNER JOIN dbo.Permissions p ON p.Id = up.PermissionId AND p.IsActive = 1
            WHERE up.UserId IN @AccountIds
        ) permissionSource;
        """;

}
