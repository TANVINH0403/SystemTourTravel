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

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Code = 'AUTH_USER_READ')
BEGIN
    INSERT INTO dbo.Permissions (Code, Name, [Group], Description)
    VALUES ('AUTH_USER_READ', N'Xem tai khoan', 'AUTH', N'Cho phep xem thong tin tai khoan nguoi dung');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Code = 'AUTH_USER_MANAGE')
BEGIN
    INSERT INTO dbo.Permissions (Code, Name, [Group], Description)
    VALUES ('AUTH_USER_MANAGE', N'Quan ly tai khoan', 'AUTH', N'Cho phep khoa, mo khoa va quan ly tai khoan');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE Code = 'AUTH_ROLE_MANAGE')
BEGIN
    INSERT INTO dbo.Permissions (Code, Name, [Group], Description)
    VALUES ('AUTH_ROLE_MANAGE', N'Quan ly vai tro', 'AUTH', N'Cho phep quan ly vai tro va quyen');
END
GO

INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.Id, p.Id
FROM dbo.Roles r
CROSS JOIN dbo.Permissions p
WHERE r.Code = 'ADMIN'
  AND p.Code IN ('AUTH_USER_READ', 'AUTH_USER_MANAGE', 'AUTH_ROLE_MANAGE')
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.RolePermissions rp
      WHERE rp.RoleId = r.Id
        AND rp.PermissionId = p.Id
  );
GO
