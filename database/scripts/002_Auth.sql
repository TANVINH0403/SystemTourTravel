USE SystemTourTravel;
GO

-- AUTH MODULE
-- User status: 0 = PendingVerification, 1 = Active, 2 = Locked

CREATE TABLE dbo.Roles
(
    Id INT IDENTITY(1,1) NOT NULL,
    Code VARCHAR(50) NOT NULL,
    Role_Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL,
    IsActive BIT NOT NULL,
    IsSystem BIT NOT NULL,
    Version INT NOT NULL CONSTRAINT DF_Roles_Version DEFAULT (0),

    CONSTRAINT PK_Roles PRIMARY KEY (Id),
    CONSTRAINT UQ_Roles_Code UNIQUE (Code)
);
GO

ALTER TABLE dbo.Roles
ADD CONSTRAINT DF_Roles_IsActive DEFAULT (1) FOR IsActive;
GO

ALTER TABLE dbo.Roles
ADD CONSTRAINT DF_Roles_IsSystem DEFAULT (0) FOR IsSystem;
GO

CREATE TABLE dbo.Permissions
(
    Id INT IDENTITY(1,1) NOT NULL,
    Code VARCHAR(50) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    [Group] VARCHAR(50) NOT NULL,
    Description NVARCHAR(255) NULL,
    IsActive BIT NOT NULL,
    IsSystem BIT NOT NULL,
    Version INT NOT NULL CONSTRAINT DF_Permissions_Version DEFAULT (0),

    CONSTRAINT PK_Permissions PRIMARY KEY (Id),
    CONSTRAINT UQ_Permissions_Code UNIQUE (Code)
);
GO

ALTER TABLE dbo.Permissions
ADD CONSTRAINT DF_Permissions_IsActive DEFAULT (1) FOR IsActive;
GO

ALTER TABLE dbo.Permissions
ADD CONSTRAINT DF_Permissions_IsSystem DEFAULT (0) FOR IsSystem;
GO

CREATE TABLE dbo.RolePermissions
(
    RoleId INT NOT NULL,
    PermissionId INT NOT NULL,
    Create_At DATETIME2(0) NOT NULL,

    CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId),

    CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId)
        REFERENCES dbo.Roles(Id),

    CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId)
        REFERENCES dbo.Permissions(Id)
);
GO

ALTER TABLE dbo.RolePermissions
ADD CONSTRAINT DF_RolePermissions_Create_At DEFAULT (SYSUTCDATETIME()) FOR Create_At;
GO

CREATE TABLE dbo.Users
(
    Id UNIQUEIDENTIFIER NOT NULL,
    Email VARCHAR(255) NOT NULL,
    EmailVerified BIT NOT NULL,
    PasswordHash VARCHAR(500) NULL,
    PhoneNumber VARCHAR(15) NULL,
    Status TINYINT NOT NULL,
    Created_At DATETIME2(0) NOT NULL,
    Update_At DATETIME2(0) NULL,
    IsDeleted BIT NOT NULL,
    Version INT NOT NULL CONSTRAINT DF_Users_Version DEFAULT (0),
    Deleted_At DATETIME2(0) NULL,
    DeletedByAccountId UNIQUEIDENTIFIER NULL,
    DeletionReason NVARCHAR(500) NULL,

    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Status CHECK (Status IN (0, 1, 2)),
    CONSTRAINT FK_Users_DeletedByAccount FOREIGN KEY (DeletedByAccountId)
        REFERENCES dbo.Users(Id)
);
GO

ALTER TABLE dbo.Users
ADD CONSTRAINT DF_Users_EmailVerified DEFAULT (0) FOR EmailVerified;
GO

ALTER TABLE dbo.Users
ADD CONSTRAINT DF_Users_Status DEFAULT (0) FOR Status;
GO

ALTER TABLE dbo.Users
ADD CONSTRAINT DF_Users_IsDeleted DEFAULT (0) FOR IsDeleted;
GO

ALTER TABLE dbo.Users
ADD CONSTRAINT DF_Users_Created_At DEFAULT (SYSUTCDATETIME()) FOR Created_At;
GO

CREATE INDEX IX_Users_IsDeleted_Status_CreatedAt
ON dbo.Users (IsDeleted, Status, Created_At DESC);
GO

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

CREATE TABLE dbo.UserPermissions
(
    UserId UNIQUEIDENTIFIER NOT NULL,
    PermissionId INT NOT NULL,
    Create_At DATETIME2(0) NOT NULL,

    CONSTRAINT PK_UserPermissions PRIMARY KEY (UserId, PermissionId),

    CONSTRAINT FK_UserPermissions_Users FOREIGN KEY (UserId)
        REFERENCES dbo.Users(Id),

    CONSTRAINT FK_UserPermissions_Permissions FOREIGN KEY (PermissionId)
        REFERENCES dbo.Permissions(Id)
);
GO

ALTER TABLE dbo.UserPermissions
ADD CONSTRAINT DF_UserPermissions_Create_At DEFAULT (SYSUTCDATETIME()) FOR Create_At;
GO

CREATE TABLE dbo.ExternalLogins
(
    Id UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    Provider VARCHAR(50) NOT NULL,
    ProviderUserId VARCHAR(255) NOT NULL,
    ProviderEmail VARCHAR(255) NULL,
    ProviderEmailVerified BIT NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL,
    LastLoginAt DATETIME2(0) NULL,

    CONSTRAINT PK_ExternalLogins PRIMARY KEY (Id),

    CONSTRAINT FK_ExternalLogins_Users FOREIGN KEY (UserId)
        REFERENCES dbo.Users(Id),

    CONSTRAINT CK_ExternalLogins_Provider CHECK (Provider IN ('GOOGLE', 'FACEBOOK')),
    CONSTRAINT UQ_ExternalLogins_Provider_User UNIQUE (Provider, ProviderUserId)
);
GO

ALTER TABLE dbo.ExternalLogins
ADD CONSTRAINT DF_ExternalLogins_ProviderEmailVerified DEFAULT (0) FOR ProviderEmailVerified;
GO

ALTER TABLE dbo.ExternalLogins
ADD CONSTRAINT DF_ExternalLogins_CreatedAt DEFAULT (SYSUTCDATETIME()) FOR CreatedAt;
GO

CREATE INDEX IX_ExternalLogins_UserId
ON dbo.ExternalLogins (UserId);
GO

CREATE TABLE dbo.UserOTPs
(
    Id UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER NULL,
    Purpose VARCHAR(50) NOT NULL,
    Email VARCHAR(255) NOT NULL,
    CodeHash VARCHAR(256) NOT NULL,
    ExpiresAt DATETIME2(0) NOT NULL,
    UsedAt DATETIME2(0) NULL,
    AttemptCount INT NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL,

    CONSTRAINT PK_UserOTPs PRIMARY KEY (Id),

    CONSTRAINT FK_UserOTPs_Users FOREIGN KEY (UserId)
        REFERENCES dbo.Users(Id),

    CONSTRAINT CK_UserOTPs_Purpose CHECK (Purpose IN ('REGISTER', 'RESET_PASSWORD')),
    CONSTRAINT CK_UserOTPs_AttemptCount CHECK (AttemptCount >= 0)
);
GO

ALTER TABLE dbo.UserOTPs
ADD CONSTRAINT DF_UserOTPs_AttemptCount DEFAULT (0) FOR AttemptCount;
GO

ALTER TABLE dbo.UserOTPs
ADD CONSTRAINT DF_UserOTPs_CreatedAt DEFAULT (SYSUTCDATETIME()) FOR CreatedAt;
GO

CREATE INDEX IX_UserOTPs_Email_Purpose_ExpiresAt
ON dbo.UserOTPs (Email, Purpose, ExpiresAt);
GO

CREATE INDEX IX_UserOTPs_UserId
ON dbo.UserOTPs (UserId)
WHERE UserId IS NOT NULL;
GO

CREATE TABLE dbo.RefreshTokens
(
    Id UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    TokenHash VARCHAR(256) NOT NULL,
    JwtId VARCHAR(100) NOT NULL,
    ExpiresAt DATETIME2(0) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL,
    IsUsed BIT NOT NULL,
    IsRevoked BIT NOT NULL,
    ReplacedByTokenHash VARCHAR(256) NULL,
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

CREATE INDEX IX_RefreshTokens_UserId_IsRevoked
ON dbo.RefreshTokens (UserId, IsRevoked);
GO
