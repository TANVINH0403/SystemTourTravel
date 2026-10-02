USE SystemTourTravel;
GO

IF COL_LENGTH('dbo.Roles', 'IsActive') IS NULL
BEGIN
    ALTER TABLE dbo.Roles
    ADD IsActive BIT NOT NULL
        CONSTRAINT DF_Roles_IsActive DEFAULT (1) WITH VALUES;
END
GO

IF COL_LENGTH('dbo.Roles', 'IsSystem') IS NULL
BEGIN
    ALTER TABLE dbo.Roles
    ADD IsSystem BIT NOT NULL
        CONSTRAINT DF_Roles_IsSystem DEFAULT (0) WITH VALUES;
END
GO

IF COL_LENGTH('dbo.Permissions', 'IsActive') IS NULL
BEGIN
    ALTER TABLE dbo.Permissions
    ADD IsActive BIT NOT NULL
        CONSTRAINT DF_Permissions_IsActive DEFAULT (1) WITH VALUES;
END
GO

IF COL_LENGTH('dbo.Permissions', 'IsSystem') IS NULL
BEGIN
    ALTER TABLE dbo.Permissions
    ADD IsSystem BIT NOT NULL
        CONSTRAINT DF_Permissions_IsSystem DEFAULT (0) WITH VALUES;
END
GO

UPDATE dbo.Roles
SET IsActive = 1,
    IsSystem = 1
WHERE Code IN ('ADMIN', 'OWNER', 'STAFF', 'CUSTOMER');
GO

UPDATE dbo.Permissions
SET IsActive = 1,
    IsSystem = 1
WHERE Code IN
(
    'AUTH_USER_READ',
    'AUTH_USER_MANAGE',
    'AUTH_ROLE_MANAGE',
    'DASHBOARD_READ',
    'TOUR_READ',
    'TOUR_MANAGE',
    'BOOKING_READ',
    'BOOKING_MANAGE',
    'CUSTOMER_READ',
    'CUSTOMER_MANAGE',
    'PAYMENT_READ',
    'PAYMENT_MANAGE',
    'REFUND_READ',
    'REFUND_MANAGE',
    'PROMOTION_READ',
    'PROMOTION_MANAGE'
);
GO

USE SystemTourTravel;

SELECT Id, Code, IsActive, IsSystem
FROM dbo.Roles
ORDER BY Id;

SELECT Id, Code, IsActive, IsSystem
FROM dbo.Permissions
ORDER BY Id;

SELECT * FROM Users