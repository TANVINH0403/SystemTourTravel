namespace SystemTourTravel.Modules.Auth.Infrastructure.ReadModels.AccountManagement;

internal static class AccountReadSql
{
    public const string GetPagedAccounts = """
        SELECT COUNT(*)
        FROM dbo.Users u
        WHERE u.IsDeleted = 0
          AND (@Search IS NULL OR u.Email LIKE @Search)
          AND (@Status IS NULL OR u.Status = @Status)
          AND
          (
              @RoleCode IS NULL
              OR EXISTS
              (
                  SELECT 1
                  FROM dbo.UserRoles ur
                  INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
                  WHERE ur.UserId = u.Id AND r.Code = @RoleCode
              )
          );

        SELECT
            u.Id AS AccountId,
            u.Email,
            u.EmailVerified,
            u.Status,
            u.Version,
            u.Created_At AS CreatedAt,
            u.Update_At AS UpdatedAt
        FROM dbo.Users u
        WHERE u.IsDeleted = 0
          AND (@Search IS NULL OR u.Email LIKE @Search)
          AND (@Status IS NULL OR u.Status = @Status)
          AND
          (
              @RoleCode IS NULL
              OR EXISTS
              (
                  SELECT 1
                  FROM dbo.UserRoles ur
                  INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
                  WHERE ur.UserId = u.Id AND r.Code = @RoleCode
              )
          )
        ORDER BY u.Created_At DESC, u.Id
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        """;

    public const string GetRolesByAccountIds = """
        SELECT ur.UserId AS AccountId, r.Code
        FROM dbo.UserRoles ur
        INNER JOIN dbo.Roles r ON r.Id = ur.RoleId AND r.IsActive = 1
        WHERE ur.UserId IN @AccountIds;
        """;
}
