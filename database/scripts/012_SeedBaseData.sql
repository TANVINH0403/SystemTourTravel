USE SystemTourTravel;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Code = 'CUSTOMER')
BEGIN
    INSERT INTO dbo.Roles (Code, Role_Name, Description)
    VALUES ('CUSTOMER', N'Khach hang', N'Tai khoan khach hang dat tour');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Code = 'STAFF')
BEGIN
    INSERT INTO dbo.Roles (Code, Role_Name, Description)
    VALUES ('STAFF', N'Nhan vien', N'Tai khoan nhan vien van hanh he thong');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Code = 'ADMIN')
BEGIN
    INSERT INTO dbo.Roles (Code, Role_Name, Description)
    VALUES ('ADMIN', N'Quan tri vien', N'Tai khoan quan tri he thong');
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
    ('AUTH_USER_READ', N'Xem tai khoan', 'AUTH', N'Cho phep xem thong tin tai khoan nguoi dung'),
    ('AUTH_USER_MANAGE', N'Quan ly tai khoan', 'AUTH', N'Cho phep khoa, mo khoa, gan vai tro va gan quyen cho tai khoan'),
    ('AUTH_ROLE_MANAGE', N'Quan ly vai tro', 'AUTH', N'Cho phep quan ly vai tro va quyen'),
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

INSERT INTO dbo.Permissions (Code, Name, [Group], Description)
SELECT p.Code, p.Name, p.[Group], p.Description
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
