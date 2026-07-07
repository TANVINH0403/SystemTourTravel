USE SystemTourTravel;
GO

-- 1. Roles
CREATE TABLE dbo.Roles
(
    Id INT IDENTITY(1,1) NOT NULL,
    Code VARCHAR(50) NOT NULL,
    Role_Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL,

    CONSTRAINT PK_Roles PRIMARY KEY (Id),
    CONSTRAINT UQ_Roles_Code UNIQUE (Code)
);
GO

-- 2. Users
CREATE TABLE dbo.Users
(
    Id UNIQUEIDENTIFIER NOT NULL,
    Email VARCHAR(255) NOT NULL,
    PasswordHash VARCHAR(500) NOT NULL,
    PhoneNumber VARCHAR(15) NULL,
    Status TINYINT NOT NULL,
    Created_At DATETIME2(0) NOT NULL,
    Update_At DATETIME2(0) NULL,
    IsDeleted BIT NOT NULL,
    Deleted_At DATETIME2(0) NULL,

    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Status CHECK (Status IN (0, 1, 2))
);
GO

ALTER TABLE dbo.Users
ADD CONSTRAINT DF_Users_Status DEFAULT (1) FOR Status;
GO

ALTER TABLE dbo.Users
ADD CONSTRAINT DF_Users_IsDeleted DEFAULT (0) FOR IsDeleted;
GO

ALTER TABLE dbo.Users
ADD CONSTRAINT DF_Users_Created_At DEFAULT (SYSUTCDATETIME()) FOR Created_At;
GO

-- 3. UserRoles
CREATE TABLE dbo.UserRoles
(
    UserId UNIQUEIDENTIFIER NOT NULL,
    RoleId INT NOT NULL,
    Create_At DATETIME2(0) NOT NULL,

    CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),

    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId)
        REFERENCES dbo.Users(Id),

    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId)
        REFERENCES dbo.Roles(Id)
);
GO

ALTER TABLE dbo.UserRoles
ADD CONSTRAINT DF_UserRoles_Create_At DEFAULT (SYSUTCDATETIME()) FOR Create_At;
GO

-- 4. RefreshTokens
CREATE TABLE dbo.RefreshTokens
(
    Id UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    TokenHash VARCHAR(128) NOT NULL,
    JwtId VARCHAR(100) NOT NULL,
    ExpiresAt DATETIME2(0) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL,
    IsUsed BIT NOT NULL,
    IsRevoked BIT NOT NULL,
    ReplacedByTokenHash VARCHAR(128) NULL,
    RevokedAt DATETIME2(0) NULL,

    CONSTRAINT PK_RefreshTokens PRIMARY KEY (Id),

    CONSTRAINT FK_RefreshTokens_Users FOREIGN KEY (UserId)
        REFERENCES dbo.Users(Id),

    CONSTRAINT UQ_RefreshTokens_TokenHash UNIQUE (TokenHash)
);
GO

ALTER TABLE dbo.RefreshTokens
ADD CONSTRAINT DF_RefreshTokens_IsUsed DEFAULT (0) FOR IsUsed;
GO

ALTER TABLE dbo.RefreshTokens
ADD CONSTRAINT DF_RefreshTokens_IsRevoked DEFAULT (0) FOR IsRevoked;
GO

ALTER TABLE dbo.RefreshTokens
ADD CONSTRAINT DF_RefreshTokens_CreatedAt DEFAULT (SYSUTCDATETIME()) FOR CreatedAt;
GO