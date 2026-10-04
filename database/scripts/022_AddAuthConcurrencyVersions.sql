USE SystemTourTravel;
GO

IF COL_LENGTH('dbo.Users', 'Version') IS NULL
BEGIN
    ALTER TABLE dbo.Users
        ADD Version INT NOT NULL CONSTRAINT DF_Users_Version DEFAULT (0) WITH VALUES;
END;
GO

IF COL_LENGTH('dbo.Roles', 'Version') IS NULL
BEGIN
    ALTER TABLE dbo.Roles
        ADD Version INT NOT NULL CONSTRAINT DF_Roles_Version DEFAULT (0) WITH VALUES;
END;
GO

IF COL_LENGTH('dbo.Permissions', 'Version') IS NULL
BEGIN
    ALTER TABLE dbo.Permissions
        ADD Version INT NOT NULL CONSTRAINT DF_Permissions_Version DEFAULT (0) WITH VALUES;
END;
GO
