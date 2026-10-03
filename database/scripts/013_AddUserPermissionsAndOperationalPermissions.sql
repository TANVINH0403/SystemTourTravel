USE SystemTourTravel;
GO

IF OBJECT_ID('dbo.UserPermissions', 'U') IS NULL
BEGIN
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

    ALTER TABLE dbo.UserPermissions
    ADD CONSTRAINT DF_UserPermissions_Create_At DEFAULT (SYSUTCDATETIME()) FOR Create_At;
END
GO

DECLARE @Permissions TABLE
(
    Code VARCHAR(50) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    [Group] VARCHAR(50) NOT NULL,
    Description NVARCHAR(255) NULL
);

INSERT INTO @Permissions (Code, Name, [Group], Description)
VALUES
    ('DASHBOARD_READ', N'Xem dashboard', 'DASHBOARD', N'Cho phep xem dashboard quan tri'),
    ('TOUR_READ', N'Xem tour', 'TOUR', N'Cho phep xem du lieu tour'),
    ('TOUR_MANAGE', N'Quan ly tour', 'TOUR', N'Cho phep tao, cap nhat va quan ly tour'),
    ('BOOKING_READ', N'Xem dat cho', 'BOOKING', N'Cho phep xem thong tin dat cho'),
    ('BOOKING_MANAGE', N'Quan ly dat cho', 'BOOKING', N'Cho phep cap nhat va xu ly dat cho'),
    ('CUSTOMER_READ', N'Xem khach hang', 'CUSTOMER', N'Cho phep xem thong tin khach hang'),
    ('CUSTOMER_MANAGE', N'Quan ly khach hang', 'CUSTOMER', N'Cho phep cap nhat va quan ly khach hang'),
    ('PAYMENT_READ', N'Xem thanh toan', 'PAYMENT', N'Cho phep xem giao dich thanh toan'),
    ('PAYMENT_MANAGE', N'Quan ly thanh toan', 'PAYMENT', N'Cho phep xu ly va quan ly thanh toan'),
    ('REFUND_READ', N'Xem hoan tien', 'REFUND', N'Cho phep xem yeu cau hoan tien'),
    ('REFUND_MANAGE', N'Quan ly hoan tien', 'REFUND', N'Cho phep xu ly yeu cau hoan tien'),
    ('PROMOTION_READ', N'Xem khuyen mai', 'PROMOTION', N'Cho phep xem chuong trinh khuyen mai'),
    ('PROMOTION_MANAGE', N'Quan ly khuyen mai', 'PROMOTION', N'Cho phep tao, cap nhat va quan ly khuyen mai');

INSERT INTO dbo.Permissions (Code, Name, [Group], Description, IsActive, IsSystem)
SELECT p.Code, p.Name, p.[Group], p.Description, 1, 1
FROM @Permissions p
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Permissions existing
    WHERE existing.Code = p.Code
);
GO

INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.Id, p.Id
FROM dbo.Roles r
CROSS JOIN dbo.Permissions p
WHERE r.Code = 'ADMIN'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.RolePermissions rp
      WHERE rp.RoleId = r.Id
        AND rp.PermissionId = p.Id
  );
GO

INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.Id, p.Id
FROM dbo.Roles r
CROSS JOIN dbo.Permissions p
WHERE r.Code = 'STAFF'
  AND p.Code IN (
      'DASHBOARD_READ',
      'TOUR_READ',
      'BOOKING_READ',
      'BOOKING_MANAGE',
      'CUSTOMER_READ',
      'PAYMENT_READ',
      'REFUND_READ',
      'PROMOTION_READ'
  )
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.RolePermissions rp
      WHERE rp.RoleId = r.Id
        AND rp.PermissionId = p.Id
  );
GO
