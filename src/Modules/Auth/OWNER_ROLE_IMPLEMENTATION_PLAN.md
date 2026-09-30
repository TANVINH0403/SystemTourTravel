# Kế Hoạch Thêm Role OWNER

## 1. Mục tiêu và quyết định kiến trúc

Tài liệu này mô tả cách thêm role `OWNER` vào SystemTourTravel theo cấu trúc code hiện tại.

Hệ thống chỉ phục vụ **một công ty**, do đó:

- Không tạo bảng `Organizations` hoặc `OrganizationMembers`.
- Không thêm `OrganizationId` vào `Users` hay JWT.
- `ADMIN` quản trị kỹ thuật, tài khoản và RBAC.
- `OWNER` quản lý hoạt động kinh doanh và toàn bộ `STAFF` của công ty.
- `STAFF` thực hiện nghiệp vụ theo permission được giao.
- `CUSTOMER` chỉ sử dụng chức năng khách hàng và dữ liệu của chính mình.
- `Departments` và `StaffProfiles` là phần mở rộng nhân sự, không phải điều kiện bắt buộc để đưa `OWNER` vào hoạt động.

Phân cấp mong muốn:

```text
ADMIN
  └── Quản trị hệ thống, OWNER, role và permission

OWNER
  └── Quản lý nghiệp vụ và tài khoản STAFF

STAFF
  └── Thực hiện nghiệp vụ được giao

CUSTOMER
  └── Đặt tour và quản lý dữ liệu cá nhân
```

## 2. Quyền của OWNER

Permission đề xuất cho role `OWNER`:

```text
AUTH_USER_READ
AUTH_USER_MANAGE
DASHBOARD_READ
TOUR_READ
TOUR_MANAGE
BOOKING_READ
BOOKING_MANAGE
CUSTOMER_READ
CUSTOMER_MANAGE
PAYMENT_READ
PAYMENT_MANAGE
REFUND_READ
REFUND_MANAGE
PROMOTION_READ
PROMOTION_MANAGE
```

Không cấp cho Owner:

```text
AUTH_ROLE_MANAGE
```

Owner được phép:

- Xem, tạo, khóa và mở khóa tài khoản Staff.
- Gán hoặc thu hồi permission nghiệp vụ của Staff.
- Sử dụng tất cả chức năng quản lý kinh doanh.

Owner không được phép:

- Tạo, sửa, khóa hoặc gán quyền cho Admin.
- Tạo hoặc quản lý Owner khác.
- Gán role `ADMIN` hoặc `OWNER`.
- Tạo/sửa role và permission hệ thống.
- Gán permission nhóm `AUTH` cho Staff.
- Tự thay đổi role hoặc nâng quyền của mình.

Quy tắc cốt lõi:

```text
Permission xác định hành động được làm.
Role của target xác định Owner được làm hành động đó với ai.
```

## 3. Trạng thái code trước khi triển khai

Đã có:

- Các bảng `Roles`, `Permissions`, `RolePermissions`, `UserRoles`, `UserPermissions`.
- JWT tự thêm role vào `ClaimTypes.Role` và permission vào claim `permission`.
- `HasPermissionAttribute` bảo vệ API theo permission.
- Admin được seed toàn bộ permission.
- Staff có permission nghiệp vụ mặc định và có thể nhận direct permission.
- Feature tạo Staff, gán role, gán permission, xem user và khóa/mở khóa user.
- `AuthRoleCodes.Owner = "OWNER"` đã được thêm vào `AuthRoleCodes.cs`.

Các vấn đề cần xử lý:

- Database chưa seed role và permission cho Owner.
- Chưa có API tạo Owner.
- `AuthEmailRules` chưa nhận biết email Owner.
- Handler chưa biết người gọi là Admin hay Owner.
- Owner có `AUTH_USER_READ` hiện sẽ xem được tất cả user.
- Owner có `AUTH_USER_MANAGE` hiện có thể khóa user không phải Staff.
- `AssignAccountRoles` mới chặn `ADMIN`, chưa chặn việc gán `OWNER`.
- Direct permission mới chặn `AUTH_ROLE_MANAGE`, `AUTH_USER_MANAGE`; chưa chặn `AUTH_USER_READ`.

Các mục trên đã được xử lý trong lần triển khai Auth `1.1.0`; chúng được giữ lại để giải thích lý do của từng thay đổi bên dưới.

## 4. Bước 1 - Thêm role OWNER vào database

Không chạy lại hoặc sửa lịch sử của các script đã áp dụng. Tạo file mới:

```text
database/scripts/016_AddOwnerRole.sql
```

Script phải idempotent, chạy nhiều lần không tạo dữ liệu trùng:

1. Thêm `OWNER` nếu chưa tồn tại.
2. Lấy `RoleId` của `OWNER`.
3. Gán các permission ở mục 2 nếu quan hệ chưa tồn tại.
4. Tuyệt đối không gán `AUTH_ROLE_MANAGE`.

Mẫu logic:

```sql
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Code = 'OWNER')
BEGIN
    INSERT INTO dbo.Roles (Code, Role_Name, Description)
    VALUES ('OWNER', N'Chủ doanh nghiệp', N'Quản lý hoạt động kinh doanh và nhân viên');
END;

INSERT INTO dbo.RolePermissions (RoleId, PermissionId, Create_At)
SELECT r.Id, p.Id, SYSUTCDATETIME()
FROM dbo.Roles r
CROSS JOIN dbo.Permissions p
WHERE r.Code = 'OWNER'
  AND p.Code IN (/* danh sách permission OWNER */)
  AND NOT EXISTS
  (
      SELECT 1
      FROM dbo.RolePermissions rp
      WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id
  );
```

## 5. Bước 2 - Bổ sung email Owner

Sửa:

```text
Application/Common/Auth/AuthEmailRules.cs
```

Đề xuất:

```csharp
public const string OwnerDomain = "@owner.tourtravel";

public static bool IsOwnerEmail(string email)
{
    return HasDomain(email, OwnerDomain);
}
```

Thêm `IsOwnerEmail(email)` vào `IsAllowedLoginEmail`. Đồng thời cập nhật:

- `LoginCommandValidator.cs`
- `ForgotPasswordCommandValidator.cs`
- `ResetPasswordCommandValidator.cs`
- Validator tạo Owner mới.

Owner không được tự đăng ký qua endpoint customer `/register`.

## 6. Bước 3 - Xác định người đang gọi API

Các handler hiện chỉ nhận `UserId` của target nên chưa phân biệt được Admin và Owner.

Tạo abstraction:

```text
Application/Abstractions/Authentication/ICurrentUserContext.cs
```

```csharp
public interface ICurrentUserContext
{
    Guid UserId { get; }
    IReadOnlyCollection<string> Roles { get; }
    bool IsInRole(string roleCode);
}
```

Tạo implementation đọc dữ liệu từ `HttpContext.User`:

```text
Infrastructure/Authentication/HttpCurrentUserContext.cs
```

Đăng ký `IHttpContextAccessor` và `ICurrentUserContext` trong `DependencyInjection.cs`.

Không nhận actor ID hoặc actor role từ request body/query vì client có thể giả mạo.

## 7. Bước 4 - Tạo quy tắc quản lý user dùng chung

Tạo:

```text
Application/Features/AccountManagement/AccountManagementRules.cs
```

Quy tắc:

```text
ADMIN có thể quản lý OWNER, STAFF và CUSTOMER.
OWNER chỉ quản lý STAFF.
OWNER không quản lý chính mình.
OWNER không được gán role cho user.
STAFF và CUSTOMER không được dùng AccountManagement.
Không được gán ADMIN qua API thông thường.
Chỉ Admin được tạo hoặc gán OWNER.
```

Error code đề xuất:

```text
TargetUserNotManageable
CannotManageSelf
OwnerCanOnlyManageStaff
OwnerRoleNotAssignable
AdminRoleNotAssignable
PermissionNotAssignableToStaff
```

## 8. Bước 5 - Tạo tài khoản Owner

Tạo feature:

```text
Application/Features/AccountManagement/CreateOwnerAccount/
├── CreateOwnerAccountCommand.cs
├── CreateOwnerAccountCommandValidator.cs
├── CreateOwnerAccountCommandHandler.cs
└── OwnerAccountResponse.cs
```

Command chỉ nhận:

```text
Email
Password
ConfirmPassword
```

Không nhận `RoleIds` hoặc `PermissionIds`. Handler tự lấy role `OWNER` đã seed.

Luồng xử lý:

```text
Xác nhận actor có role ADMIN
-> normalize và validate email Owner
-> kiểm tra email chưa tồn tại
-> lấy role OWNER
-> hash password
-> tạo User và xác nhận email
-> tạo UserRole OWNER
-> SaveChanges
-> trả OwnerAccountResponse
```

Tạo request:

```text
Presentation/Requests/AccountManagement/CreateOwnerAccountRequest.cs
```

Thêm endpoint:

```http
POST /api/v1/auth/users/owner
Authorization: Bearer <admin-access-token>
```

```json
{
  "email": "owner@owner.tourtravel",
  "password": "StrongPassword123!",
  "confirmPassword": "StrongPassword123!"
}
```

Endpoint cần cả permission `AUTH_USER_MANAGE` và role `ADMIN`.

## 9. Bước 6 - Giới hạn Owner chỉ quản lý Staff

Đây là phần bắt buộc. Chỉ seed `OWNER` và cấp permission mà không sửa handler sẽ làm Owner quản lý được user vượt quá phạm vi.

### 9.1 Danh sách và chi tiết user

Các file cần xem lại:

```text
GetUser/GetUser/GetUserQueryHandle.cs
GetAccount/GetAccountById/GetAccountByIdQueryHandler.cs
UserRepository.cs
```

Hành vi yêu cầu:

```text
ADMIN -> xem tất cả user.
OWNER -> chỉ xem user có role STAFF.
STAFF/CUSTOMER -> 403.
```

Không dựa vào việc FE tự gửi `roleCode=STAFF`. Backend phải tự áp điều kiện.

Thiết kế endpoint rõ ràng:

```http
GET /api/v1/auth/users              # Admin xem toàn bộ
GET /api/v1/auth/users/{id}         # Admin xem bất kỳ user
GET /api/v1/auth/staff              # Admin và Owner xem Staff
GET /api/v1/auth/staff/{staffId}    # Admin và Owner xem một Staff
```

Repository nên lọc role bằng join tại database thay vì lấy tất cả user rồi gọi nhiều query để lọc role.

### 9.2 Khóa/mở khóa user

Sửa `UpdateAccountStatusCommandHandler.cs` để lấy role target trước khi gọi `Lock`/`Unlock`:

```text
ADMIN -> được quản lý OWNER, STAFF, CUSTOMER.
OWNER -> chỉ được quản lý STAFF.
OWNER -> không được khóa chính mình, ADMIN hoặc OWNER.
```

### 9.3 Gán role

Sửa `AssignAccountRolesCommandHandler.cs` và endpoint tương ứng thành Admin-only.

- `ADMIN` chỉ được tạo bằng seed.
- `OWNER` chỉ được tạo bằng `CreateOwnerAccount`.
- Owner không cần gán role vì `CreateStaffAccount` tự gán `STAFF`.

### 9.4 Gán direct permission

Các file:

```text
AssignUserPermissions/UserAccessRules.cs
AssignUserPermissions/AssignUserPermissionsCommandHandler.cs
CreateStaffAccount/CreateStaffAccountCommandHandler.cs
```

Đổi `AdminOnlyPermissionCodes` thành `NonStaffAssignablePermissionCodes` và chặn:

```text
AUTH_ROLE_MANAGE
AUTH_USER_READ
AUTH_USER_MANAGE
```

Owner chỉ gán permission nghiệp vụ cho target có role `STAFF`.

## 10. API sau khi hoàn thành

| Method | Endpoint | ADMIN | OWNER | Mục đích |
|---|---|---:|---:|---|
| `POST` | `/api/v1/auth/users/owner` | Có | Không | Tạo Owner |
| `GET` | `/api/v1/auth/users` | Có | Không | Xem toàn bộ user |
| `GET` | `/api/v1/auth/users/{id}` | Có | Không | Xem bất kỳ user |
| `GET` | `/api/v1/auth/staff` | Có | Có | Xem danh sách Staff |
| `GET` | `/api/v1/auth/staff/{id}` | Có | Có | Xem một Staff |
| `POST` | `/api/v1/auth/users/staff` | Có | Có | Tạo Staff |
| `PUT` | `/api/v1/auth/staff/{id}/status` | Có | Có | Khóa/mở khóa Staff |
| `PUT` | `/api/v1/auth/staff/{id}/permissions` | Có | Có | Gán quyền nghiệp vụ |
| `PUT` | `/api/v1/auth/users/{id}/roles` | Có | Không | Gán role thường |
| `GET/POST/PUT` | `/api/v1/auth/roles/...` | Có | Không | Quản lý role |
| `GET/POST/PUT` | `/api/v1/auth/permissions/...` | Có | Không | Quản lý permission |

Controller kiểm tra JWT/permission/role; Application handler vẫn phải kiểm tra actor-target để ngăn truyền ID của Admin vào endpoint Staff.

## 11. Department và StaffProfile - giai đoạn sau

Không cần hai bảng này để đưa Owner vào hoạt động. Khi cần quản lý nhân viên theo phòng ban, tạo script riêng:

```text
database/scripts/018_AddDepartmentsAndStaffProfiles.sql
```

Cấu trúc đề xuất:

```text
Departments
├── Id INT IDENTITY PRIMARY KEY
├── Code VARCHAR(50) UNIQUE
├── Name NVARCHAR(100)
├── Description NVARCHAR(255) NULL
├── Status TINYINT
├── Created_At DATETIME2
└── Updated_At DATETIME2 NULL

StaffProfiles
├── UserId UNIQUEIDENTIFIER PRIMARY KEY, FK -> Users.Id
├── EmployeeCode VARCHAR(50) UNIQUE
├── DepartmentId INT NULL, FK -> Departments.Id
├── Position NVARCHAR(100) NULL
├── StartedAt DATE NULL
├── Created_At DATETIME2
└── Updated_At DATETIME2 NULL
```

Không thêm `DepartmentId` vào `Users`, vì `Users` chứa cả Admin, Owner, Staff và Customer.

Về ownership module, `Departments`/`StaffProfiles` thuộc User/Staff domain hơn là Auth domain. Auth chỉ quản lý credential, role và permission.

## 12. Version và tài liệu

Sau khi code hoàn thành:

- Nâng `AuthModuleVersion` từ `1.0.0` lên `1.1.0`.
- Thêm capability `Owner role and staff-scoped user management`.
- Tạo `017_RecordAuthModuleVersion_1_1_0.sql` thay vì sửa script version cũ.
- Cập nhật `AUTH_DEVELOPMENT_PROCESS.md`.
- Cập nhật `Frontend/admin/AUTH_MODULE_FRONTEND_GUIDE.md` theo endpoint thực tế.

## 13. Test plan

### Database

- Chạy `016_AddOwnerRole.sql` hai lần không tạo dữ liệu trùng.
- Có đúng một role code `OWNER`.
- Owner có `AUTH_USER_READ`, `AUTH_USER_MANAGE` và permission nghiệp vụ.
- Owner không có `AUTH_ROLE_MANAGE`.

### Đăng nhập

- Owner đăng nhập thành công.
- JWT có role `OWNER`.
- JWT có đúng permission và không có `AUTH_ROLE_MANAGE`.
- Refresh token giữ đúng role/permission mới nhất.

### Ma trận bảo mật

| Actor | Hành động | Kết quả |
|---|---|---|
| Admin | Tạo Owner | Thành công |
| Owner | Tạo Owner | `403` |
| Owner | Xem danh sách Staff | Thành công |
| Owner | Xem Admin hoặc Owner khác | `403` |
| Owner | Khóa Staff | Thành công |
| Owner | Khóa Admin/Owner/Customer | `403` |
| Owner | Gán role cho Staff | `403` |
| Owner | Gán `TOUR_MANAGE` cho Staff | Thành công |
| Owner | Gán một permission `AUTH_*` cho Staff | Thất bại |
| Staff | Dùng API quản lý user | `403` |
| Customer | Dùng API quản lý user | `403` |

### Build và test

```powershell
dotnet build SystemTourTravel.sln
dotnet test SystemTourTravel.sln --no-build
```

Nên bổ sung unit test cho:

- `CreateOwnerAccountCommandHandler`.
- `UserManagementRules`.
- `GetAccountsQueryHandler` khi actor là Owner.
- `GetAccountByIdQueryHandler` khi target không phải Staff.
- `UpdateAccountStatusCommandHandler` với từng cặp actor/target role.
- `AssignUserPermissionsCommandHandler` với permission nhóm `AUTH`.

## 14. Thứ tự triển khai

```text
1. Chốt rule ADMIN / OWNER / STAFF / CUSTOMER.
2. Tạo 016_AddOwnerRole.sql.
3. Bổ sung email rule cho Owner.
4. Tạo ICurrentUserContext.
5. Tạo UserManagementRules.
6. Tạo CreateOwnerAccount feature và endpoint Admin-only.
7. Tách API xem toàn bộ user và API quản lý Staff.
8. Bảo vệ UpdateStatus theo actor-target.
9. Chuyển AssignAccountRoles thành Admin-only.
10. Chặn toàn bộ AUTH_* khi gán trực tiếp cho Staff.
11. Viết test và kiểm tra bằng Postman.
12. Nâng Auth module lên 1.1.0.
13. Làm Departments/StaffProfiles nếu nghiệp vụ cần phòng ban.
```

## 15. Tiêu chí hoàn thành

- Role `OWNER` tồn tại trong database và có đúng permission.
- Chỉ Admin tạo hoặc quản lý Owner.
- Owner đăng nhập và nhận đúng JWT claims.
- Owner quản lý được Staff nhưng không quản lý Admin, Owner khác hoặc Customer.
- Owner không truy cập được RoleManagement và PermissionManagement.
- Owner không gán được permission `AUTH_*` cho Staff.
- Staff và Customer không truy cập được API quản lý user.
- Script database chạy lặp lại an toàn.
- Build và test thành công.

Kết luận: với hệ thống một công ty, phần quan trọng không phải chỉ thêm `OWNER` vào bảng `Roles`, mà là kiểm soát đúng quan hệ giữa người thực hiện và tài khoản mục tiêu:

```text
ADMIN quản lý hệ thống.
OWNER quản lý STAFF.
STAFF thực hiện nghiệp vụ.
CUSTOMER quản lý dữ liệu cá nhân.
```
