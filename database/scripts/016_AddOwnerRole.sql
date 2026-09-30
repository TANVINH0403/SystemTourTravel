USE SystemTourTravel;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Code = 'OWNER')
BEGIN
    INSERT INTO dbo.Roles (Code, Role_Name, Description)
    VALUES ('OWNER', N'Chủ doanh nghiệp', N'Quản lý hoạt động kinh doanh và nhân viên');
END
GO

INSERT INTO dbo.RolePermissions (RoleId, PermissionId, Create_At)
SELECT r.Id, p.Id, SYSUTCDATETIME()
FROM dbo.Roles r
CROSS JOIN dbo.Permissions p
WHERE r.Code = 'OWNER'
  AND p.Code IN
  (
      'AUTH_USER_READ',
      'AUTH_USER_MANAGE',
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
  )
  AND NOT EXISTS
  (
      SELECT 1
      FROM dbo.RolePermissions rp
      WHERE rp.RoleId = r.Id
        AND rp.PermissionId = p.Id
  );
GO
