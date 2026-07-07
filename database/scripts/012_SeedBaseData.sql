USE SystemTourTravel;
GO

INSERT INTO dbo.Roles (Code, Role_Name, Description)
VALUES
    ('CUSTOMER', N'Khách hàng', N'Tài khoản khách hàng đặt tour'),
    ('STAFF', N'Nhân viên', N'Tài khoản nhân viên vận hành hệ thống'),
    ('ADMIN', N'Quản trị viên', N'Tài khoản quản trị hệ thống');
GO