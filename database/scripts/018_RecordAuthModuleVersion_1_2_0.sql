USE SystemTourTravel;
GO

DECLARE @ModuleCode VARCHAR(50) = 'AUTH';
DECLARE @Version VARCHAR(20) = '1.2.0';
DECLARE @Description NVARCHAR(255) = N'Renamed the Auth identity model and management API from User to Account.';
DECLARE @Now DATETIME2(0) = SYSUTCDATETIME();

IF EXISTS (SELECT 1 FROM dbo.ModuleVersions WHERE ModuleCode = @ModuleCode)
BEGIN
    UPDATE dbo.ModuleVersions
    SET Version = @Version,
        Description = @Description,
        Applied_At = @Now
    WHERE ModuleCode = @ModuleCode;
END
ELSE
BEGIN
    INSERT INTO dbo.ModuleVersions (ModuleCode, Version, Description, Applied_At)
    VALUES (@ModuleCode, @Version, @Description, @Now);
END;
GO
