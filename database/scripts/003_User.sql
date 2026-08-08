USE SystemTourTravel;
GO

-- USER MODULE - CORE

CREATE TABLE dbo.CustomerProfiles
(
    UserId UNIQUEIDENTIFIER NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    DateOfBirth DATE NULL,
    AvatarUrl NVARCHAR(500) NULL,
    Gender TINYINT NULL,
    Address NVARCHAR(255) NULL,
    IdentityNumber VARCHAR(30) NULL,

    CONSTRAINT PK_CustomerProfiles PRIMARY KEY (UserId),

    CONSTRAINT FK_CustomerProfiles_Users FOREIGN KEY (UserId)
        REFERENCES dbo.Users(Id),

    CONSTRAINT CK_CustomerProfiles_Gender CHECK (
        Gender IS NULL OR Gender IN (0, 1, 2)
    ),

    CONSTRAINT CK_CustomerProfiles_DateOfBirth CHECK (
        DateOfBirth IS NULL OR DateOfBirth <= CONVERT(date, SYSUTCDATETIME())
    )
);
GO

CREATE UNIQUE INDEX UQ_CustomerProfiles_IdentityNumber
ON dbo.CustomerProfiles (IdentityNumber)
WHERE IdentityNumber IS NOT NULL;
GO

CREATE TABLE dbo.Passengers
(
    Id UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    DateOfBirth DATE NULL,
    Gender TINYINT NULL,
    IdentityNumber VARCHAR(30) NULL,
    PhoneNumber VARCHAR(15) NULL,
    Relationship NVARCHAR(50) NULL,
    Created_At DATETIME2(0) NOT NULL,
    Update_At DATETIME2(0) NULL,
    IsDeleted BIT NOT NULL,
    Deleted_At DATETIME2(0) NULL,

    CONSTRAINT PK_Passengers PRIMARY KEY (Id),

    CONSTRAINT FK_Passengers_Users FOREIGN KEY (UserId)
        REFERENCES dbo.Users(Id),

    CONSTRAINT CK_Passengers_Gender CHECK (
        Gender IS NULL OR Gender IN (0, 1, 2)
    ),

    CONSTRAINT CK_Passengers_DateOfBirth CHECK (
        DateOfBirth IS NULL OR DateOfBirth <= CONVERT(date, SYSUTCDATETIME())
    )
);
GO

ALTER TABLE dbo.Passengers
ADD CONSTRAINT DF_Passengers_Created_At DEFAULT (SYSUTCDATETIME()) FOR Created_At;
GO

ALTER TABLE dbo.Passengers
ADD CONSTRAINT DF_Passengers_IsDeleted DEFAULT (0) FOR IsDeleted;
GO

CREATE INDEX IX_Passengers_UserId_IsDeleted
ON dbo.Passengers (UserId, IsDeleted);
GO