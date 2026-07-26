USE SystemTourTravel;
GO

IF OBJECT_ID('dbo.ModuleVersions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ModuleVersions
    (
        ModuleCode VARCHAR(50) NOT NULL,
        Version VARCHAR(20) NOT NULL,
        Description NVARCHAR(255) NULL,
        Applied_At DATETIME2(0) NOT NULL,

        CONSTRAINT PK_ModuleVersions PRIMARY KEY (ModuleCode)
    );
END
GO

DECLARE @ModuleCode VARCHAR(50) = 'AUTH';
DECLARE @Version VARCHAR(20) = '1.0.0';
DECLARE @Description NVARCHAR(255) = N'Auth baseline: login, Google login, refresh token, OTP, Redis OTP, RBAC, permission/role/staff management.';
DECLARE @Now DATETIME2(0) = SYSUTCDATETIME();

IF EXISTS (
    SELECT 1
    FROM dbo.ModuleVersions
    WHERE ModuleCode = @ModuleCode
)
BEGIN
    UPDATE dbo.ModuleVersions
    SET
        Version = @Version,
        Description = @Description,
        Applied_At = @Now
    WHERE ModuleCode = @ModuleCode;
END
ELSE
BEGIN
    INSERT INTO dbo.ModuleVersions (ModuleCode, Version, Description, Applied_At)
    VALUES (@ModuleCode, @Version, @Description, @Now);
END
GO
