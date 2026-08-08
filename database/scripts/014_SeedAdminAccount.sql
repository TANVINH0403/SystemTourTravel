USE SystemTourTravel;
GO

DECLARE @AdminEmail VARCHAR(255) = '<CHANGE_ME_ADMIN_EMAIL>';
DECLARE @AdminPasswordHash VARCHAR(500) = '<CHANGE_ME_BCRYPT_PASSWORD_HASH>';
DECLARE @AdminEmailDomain VARCHAR(100) = '@admin.systemtourtravel.local';
DECLARE @Now DATETIME2(0) = SYSUTCDATETIME();
DECLARE @AdminRoleId INT;
DECLARE @AdminUserId UNIQUEIDENTIFIER;

IF @AdminEmail LIKE '<CHANGE_ME_%' OR @AdminPasswordHash LIKE '<CHANGE_ME_%'
BEGIN
    RAISERROR('Set @AdminEmail and @AdminPasswordHash before running this script.', 16, 1);
    RETURN;
END

IF LOWER(@AdminEmail) NOT LIKE '%' + @AdminEmailDomain
BEGIN
    RAISERROR('Admin email must use @admin.systemtourtravel.local domain.', 16, 1);
    RETURN;
END

SELECT @AdminRoleId = Id
FROM dbo.Roles
WHERE Code = 'ADMIN';

IF @AdminRoleId IS NULL
BEGIN
    RAISERROR('ADMIN role is not configured. Run 012_SeedBaseData.sql first.', 16, 1);
    RETURN;
END

IF EXISTS (
    SELECT 1
    FROM dbo.UserRoles ur
    WHERE ur.RoleId = @AdminRoleId
)
BEGIN
    PRINT 'Admin account already exists. Seed skipped.';
    RETURN;
END

SELECT @AdminUserId = Id
FROM dbo.Users
WHERE Email = @AdminEmail;

IF @AdminUserId IS NULL
BEGIN
    SET @AdminUserId = NEWID();

    INSERT INTO dbo.Users
    (
        Id,
        Email,
        EmailVerified,
        PasswordHash,
        PhoneNumber,
        Status,
        Created_At,
        Updated_At,
        IsDeleted,
        Deleted_At
    )
    VALUES
    (
        @AdminUserId,
        LOWER(@AdminEmail),
        1,
        @AdminPasswordHash,
        NULL,
        1,
        @Now,
        NULL,
        0,
        NULL
    );
END
ELSE
BEGIN
    UPDATE dbo.Users
    SET
        EmailVerified = 1,
        PasswordHash = COALESCE(PasswordHash, @AdminPasswordHash),
        Status = 1,
        Updated_At = @Now,
        IsDeleted = 0,
        Deleted_At = NULL
    WHERE Id = @AdminUserId;
END

INSERT INTO dbo.UserRoles (UserId, RoleId, Create_At)
VALUES (@AdminUserId, @AdminRoleId, @Now);

PRINT 'Admin account seeded.';
GO
