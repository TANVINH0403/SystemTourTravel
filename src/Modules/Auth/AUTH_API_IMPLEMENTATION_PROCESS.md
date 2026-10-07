# Quy trình tạo một API trong module Auth

Tài liệu này trả lời câu hỏi: **muốn có một API chạy hoàn chỉnh thì nên làm những file `.cs` nào, theo thứ tự nào, và khi gọi API dữ liệu thực sự đi qua đâu?** Đây là **thứ tự triển khai nên theo khi làm tính năng mới**, không phải khẳng định thứ tự các commit lịch sử. Các file nền đã có thì **tái sử dụng**, không tạo lại cho mỗi endpoint.

## 1. Cách đọc đường dẫn và hai loại API

Các đường dẫn dưới đây tính từ `src/Modules/Auth/`:

| Ký hiệu | Project/layer | Trách nhiệm |
| --- | --- | --- |
| `Domain/` | `SystemTourTravel.Modules.Auth.Domain/` | Entity, trạng thái và quy tắc bất biến của nghiệp vụ. Không biết HTTP hay EF Core. |
| `Application/` | `SystemTourTravel.Modules.Auth.Application/` | Command/query, validator, handler, response và các interface cần gọi ra ngoài. |
| `Infrastructure/` | `SystemTourTravel.Modules.Auth.Infrastructure/` | EF Core, repository, Dapper SQL, Redis, SMTP, JWT và đăng ký DI. |
| `Presentation/` | `SystemTourTravel.Modules.Auth.Presentation/` | HTTP request model, controller, route, status code và attribute phân quyền. |

`src/SystemTourTravel.Api/Program.cs` là **API host**: cấu hình middleware và gọi `AddAuthModule`. Host không chứa nghiệp vụ của từng API. `database/scripts/` chứa schema/seed SQL khi cần đổi database. `tests/SystemTourTravel.Modules.Auth.Tests/` chứa test.

Trong các bảng, tên `.cs` đứng sau dấu phẩy nhưng không lặp lại thư mục nằm **cùng thư mục với file đứng ngay trước**. Ví dụ `RegisterResponse.cs`, `RegisterCommand.cs` đều thuộc `Application/Features/Register/` khi được liệt kê cùng nhau.

- **API ghi** (POST/PUT/PATCH/DELETE): thường là `Command -> Handler -> Domain -> EF Core/repository -> SaveChanges`. Ví dụ register, đổi mật khẩu, gán role.
- **API đọc** (GET): thường là `Query -> Handler -> I...ReadService -> Dapper/SQL -> DTO`. Ví dụ danh sách account/staff/role. Không load EF entity chỉ để dựng danh sách.
- Không phải GET nào cũng cần Dapper: `GET /api/v1/auth/version` trả metadata tĩnh ngay tại controller. Không tạo query/read service chỉ để đúng khuôn mẫu.

## 2. Thứ tự làm chung khi thêm một API

1. **Chốt hợp đồng HTTP và quyền truy cập.** Xác định route, method, request/response, status code, actor được gọi, trường hợp lỗi và dữ liệu nào cần lưu. Ví dụ `PUT /api/v1/auth/accounts/{accountId}/roles` cần Admin và quyền `AUTH_USER_MANAGE`, nhận `roleIds` cùng `expectedVersion`.
2. **Kiểm tra Domain và database.** Nếu có quy tắc nghiệp vụ mới, bổ sung method vào entity phù hợp. Nếu thêm cột/bảng, sửa mapping và SQL script/migration tương ứng. Nếu entity/bảng hiện có đã đủ thì bỏ qua bước tạo mới. Domain không viết SQL hoặc đọc request HTTP.
3. **Định nghĩa đầu ra và input nội bộ trong Application.** Tạo `...Response.cs`, `...Command.cs` hoặc `...Query.cs` trong `Features/<UseCase>/`. Command/query là ý định của use case, không phải JSON request. Với GET list cần DTO, phân trang/filter.
4. **Viết validator.** `...CommandValidator.cs` hoặc `...QueryValidator.cs` kiểm tra shape/range/format. Kiểm tra quyền, trạng thái entity, trùng dữ liệu và invariant ở handler/domain/database, không chỉ ở validator.
5. **Định nghĩa abstraction thật sự cần dùng.** Đặt `I...Repository`, `I...ReadService`, `IUnitOfWork`, `I...Sender` trong `Application/Abstractions/`; tái sử dụng interface cũ trước khi tạo cái mới.
6. **Viết handler.** Handler điều phối: đọc dữ liệu, kiểm tra điều kiện, gọi domain method, gọi abstraction, lưu transaction và trả `Result<T>`. Handler không biết `SqlConnection`, `DbContext` cụ thể, `HttpRequest` hay status code.
7. **Viết Infrastructure.** Với lệnh ghi, triển khai repository/EF mapping; với truy vấn đọc, triển khai Dapper service và SQL tách riêng nếu dài. Tích hợp SMTP, Redis, Google, JWT chỉ khi use case cần. Cập nhật `Infrastructure/DependencyInjection.cs` để DI nối interface với implementation.
8. **Viết HTTP adapter.** Tạo `Presentation/Requests/...Request.cs` khi có JSON body; thêm action trong controller phù hợp. Action map request sang command/query, `mediator.Send(...)`, áp dụng `[Authorize]`/`[HasPermission]`/rate limit và map `Result` sang HTTP. GET đơn giản có thể dùng `[FromQuery]` trực tiếp, không buộc tạo request class.
9. **Kiểm tra host, schema và test.** `Program.cs` thường không cần sửa cho mỗi endpoint; chỉ sửa khi thêm middleware/cấu hình toàn API. Chạy SQL script nếu schema đổi, rồi build, unit test, integration test và thử HTTP với cả trường hợp thành công/lỗi/không đủ quyền.

> Thứ tự ở trên là thứ tự **viết code**. Khi request chạy, controller không tự tạo repository; DI đã nối các interface ở lúc khởi động. Validation pipeline chạy trước handler, rồi handler gọi implementation Infrastructure qua interface.

## 3. Ví dụ đầy đủ: POST `/api/v1/auth/register`

Mục tiêu: tạo account CUSTOMER chưa xác minh, lưu OTP và gửi mã qua email. Không cấp access token ngay ở bước này.

| Thứ tự làm | File `.cs` | Vai trò |
| --- | --- | --- |
| 1 | `Domain/Accounts/Account.cs` | `RegisterWithPassword` tạo account ở trạng thái `PendingVerification`; giữ invariant của account. |
| 2 | `Domain/Accounts/AccountRole.cs`, `Domain/Accounts/AccountOtp.cs` | Biểu diễn role của account và OTP đăng ký. Các entity này dùng lại cho những use case khác. |
| 3 | `Application/Features/Register/RegisterResponse.cs` | Định nghĩa đầu ra: `AccountId`, `Email`, `OtpExpiresAt`. |
| 4 | `Application/Features/Register/RegisterCommand.cs` | Đầu vào nội bộ của use case: email, username, password, xác nhận password. |
| 5 | `Application/Features/Register/RegisterCommandValidator.cs` | Kiểm tra domain email CUSTOMER, độ dài username, độ mạnh password và xác nhận password. |
| 6 | `Application/Abstractions/Accounts/IAccountRepository.cs`, `Application/Abstractions/AccessControl/IRoleRepository.cs`, `IAccountRoleRepository.cs` | Cho handler tìm email/role CUSTOMER và thêm account/role mà không phụ thuộc EF cụ thể. |
| 7 | `Application/Abstractions/Otp/IAccountOtpRepository.cs`, `IOtpCodeGenerator.cs`, `IOtpHasher.cs`; `Application/Abstractions/Notifications/IEmailVerificationSender.cs`; `Application/Abstractions/Persistence/IUnitOfWork.cs` | Hợp đồng lưu OTP, tạo/hash mã, gửi email và lưu thay đổi. |
| 8 | `Application/Features/Register/RegisterCommandHandler.cs` | Kiểm tra email đã tồn tại và role mặc định; hash password; gọi ba entity tạo dữ liệu; thêm qua repository, lưu, gửi email, trả `RegisterResponse`. |
| 9 | `Infrastructure/Persistence/AuthDbContext.cs`, `Configurations/Accounts/AccountConfiguration.cs`, `Configurations/Otp/AccountOtpConfiguration.cs` | Mapping entity vào bảng SQL Server. Chỉ sửa nếu schema/mapping cần đổi. |
| 10 | `Infrastructure/Persistence/Repositories/Accounts/AccountRepository.cs`, `Repositories/AccessControl/RoleRepository.cs`, `AccountRoleRepository.cs` | Triển khai các interface ghi/đọc aggregate bằng EF Core. |
| 11 | `Infrastructure/Otp/NumericOtpCodeGenerator.cs`, `Sha256OtpHasher.cs`, `RedisAccountOtpRepository.cs` hoặc `Persistence/Repositories/Otp/AccountOtpRepository.cs`; `Infrastructure/Passwords/BcryptPasswordHasher.cs`, `Emails/SmtpEmailVerificationSender.cs` | Cơ chế thật cho mã OTP, password và email. Repository OTP được DI chọn theo cấu hình Redis; không có nghĩa cả hai đều chạy trong một request. |
| 12 | `Infrastructure/DependencyInjection.cs` | Đăng ký DbContext, repository, OTP, hasher, sender, MediatR và FluentValidation. Nhiều đăng ký này đã tồn tại, không thêm lại cho từng API. |
| 13 | `Presentation/Requests/Authentication/RegisterRequest.cs` | Shape JSON công khai mà client gửi; file này hiện còn chứa một số request model Auth khác. |
| 14 | `Presentation/Controllers/AuthController.cs` | `[HttpPost("register")]`, rate limit, map `RegisterRequest -> RegisterCommand`, gọi MediatR và trả `201`/lỗi. |
| 15 | `tests/SystemTourTravel.Modules.Auth.Tests/` | Test validator, quy tắc domain, handler và luồng persistence/OTP phù hợp. |

**Luồng chạy thực tế** (khác thứ tự viết file):

```text
HTTP POST /api/v1/auth/register
  -> AuthController.Register (model binding thành RegisterRequest)
  -> mediator.Send(RegisterCommand)
  -> ValidationBehavior -> RegisterCommandValidator
  -> RegisterCommandHandler
  -> IAccountRepository / IRoleRepository -> EF repositories -> SQL Server
  -> BcryptPasswordHasher + NumericOtpCodeGenerator + Sha256OtpHasher
  -> Account + AccountRole + AccountOtp (Domain)
  -> IAccountOtpRepository -> Redis hoặc SQL theo cấu hình
  -> IUnitOfWork -> AuthDbContext.SaveChangesAsync -> SQL Server
  -> IEmailVerificationSender -> SMTP
  -> RegisterResponse -> controller trả HTTP 201
```

**Lưu ý thực tế:** `Username` hiện được validate/đưa vào command nhưng handler không lưu nó vào `Account`; đừng suy ra có cột username chỉ từ request. OTP gửi sau khi lưu account; lỗi SMTP là một tình huống phải kiểm thử và xử lý vận hành. `RegisterResponse` chưa phải xác minh email; bước tiếp theo là API `register/confirm-email`.

## 4. Ví dụ API đọc: GET `/api/v1/auth/accounts`

API này chỉ cho Admin có quyền đọc account; hỗ trợ `search`, `roleCode`, `status`, `page`, `pageSize`.

| Thứ tự làm | File `.cs` | Vai trò |
| --- | --- | --- |
| 1 | `Application/Features/AccountManagement/GetAccount/GetAccounts/AccountListItemResponse.cs`, `PagedAccountResponse.cs` | Định nghĩa từng dòng và trang dữ liệu trả về. |
| 2 | `Application/Features/AccountManagement/GetAccount/GetAccounts/GetAccountsQuery.cs`, `GetAccountsQueryValidator.cs` | Input nội bộ và giới hạn page/pageSize/filter. |
| 3 | `Application/Abstractions/Accounts/IAccountReadService.cs` | Hợp đồng truy vấn, không lộ Dapper lên Application. |
| 4 | `Application/Features/AccountManagement/GetAccount/GetAccounts/GetAccountsQueryHandler.cs` | Gọi read service và bọc `Result<PagedAccountResponse>`; không viết SQL ở controller. |
| 5 | `Infrastructure/ReadModels/AccountManagement/AccountReadModels.cs`, `AccountReadSql.cs`, `AccountReadService.cs` | Row model, SQL parameterized và Dapper query; lọc account chưa xóa, đếm tổng, phân trang và nạp role cho các dòng của trang. |
| 6 | `Infrastructure/DependencyInjection.cs` | Nối `IAccountReadService` với `AccountReadService`. |
| 7 | `Presentation/Controllers/AccountManagementController.cs` | Nhận `[FromQuery]`, kiểm tra role/permission qua attribute, gửi query và trả HTTP 200. Không cần `GetAccountsRequest.cs` riêng. |

Runtime: `JWT authentication -> [Authorize(Roles=Admin)] -> [HasPermission(ReadAccounts)] -> controller -> query -> validator -> handler -> IAccountReadService -> Dapper/SQL -> PagedAccountResponse`. Phần kiểm tra JWT/quyền là middleware/authorization trước action; không phải logic Dapper. GET này không tạo/sửa entity và không gọi `SaveChanges`.

## 5. Ví dụ API ghi có RBAC và concurrency: PUT `/api/v1/auth/accounts/{accountId}/roles`

| Thứ tự làm | File `.cs` | Vai trò |
| --- | --- | --- |
| 1 | `Domain/Accounts/Account.cs`, `AccountRole.cs`, `Role.cs` | Account có `Version`; `AccountRole` biểu diễn liên kết; role phải tồn tại và active. Tái sử dụng entity hiện có. |
| 2 | `Application/Features/AccountManagement/AssignAccountRoles/AccountRolesResponse.cs`, `AssignAccountRolesCommand.cs`, `AssignAccountRolesCommandValidator.cs` | Đầu ra, `AccountId` + danh sách `RoleIds` + `ExpectedVersion`, và validation input. |
| 3 | `Application/Abstractions/Accounts/IAccountRepository.cs`, `Abstractions/AccessControl/IRoleRepository.cs`, `IAccountRoleRepository.cs`, `Abstractions/Persistence/IUnitOfWork.cs` | Hợp đồng lấy account/role, thay tập role và lưu. |
| 4 | `Application/Features/AccountManagement/AssignAccountRoles/AssignAccountRolesCommandHandler.cs` | Chỉ Admin; không đổi role của account Admin/Owner; từ chối role protected/inactive; so `ExpectedVersion`; thay các `AccountRole`, tăng `Account.Version`, lưu và trả response. |
| 5 | `Infrastructure/Persistence/Repositories/Accounts/AccountRepository.cs`, `Repositories/AccessControl/RoleRepository.cs`, `AccountRoleRepository.cs`; `AuthDbContext.cs` | EF Core thực thi ghi và optimistic concurrency. Mapping/script version phải tồn tại trên DB triển khai. |
| 6 | `Presentation/Requests/AccountManagement/AssignAccountRolesRequest.cs`, `Presentation/Controllers/AccountManagementController.cs` | JSON body và route; `[Authorize(Roles=Admin)]` + `[HasPermission(ManageAccounts)]`; chuyển lỗi concurrency thành HTTP 409. |

FE lấy `version` từ API đọc trước, gửi lại thành `expectedVersion`. Nếu dữ liệu đã bị request khác sửa, client cần tải lại rồi quyết định gửi lại; không âm thầm ghi đè. `Presentation/Authorization/HasPermissionAttribute.cs` đặt policy; `Infrastructure/Authorization/PermissionAuthorizationPolicyProvider.cs` và `PermissionAuthorizationHandler.cs` kiểm tra permission. Những file phân quyền này là nền dùng chung, không tạo bản riêng cho mỗi API.

## 6. Áp dụng cho các API Auth còn lại

Sau khi hiểu ba ví dụ trên, thay tên feature trong quy trình chung. Mỗi dòng chỉ ra **nơi bắt đầu tìm file**, không có nghĩa mọi API đều cần thêm entity, SQL script hoặc request class mới.

| Controller | Route/nhóm route | Feature trong `Application/Features/` |
| --- | --- | --- |
| `AuthController` | `POST login`, `google-login` | `Login/`, `GoogleLogin/` (thêm JWT, refresh token và Google verifier cho luồng Google). |
| `AuthController` | `POST register/confirm-email`, `register/resend-otp` | `ConfirmRegisterEmail/`, `PasswordRecovery/ResendRegisterOtp/`. |
| `AuthController` | `POST forgot-password`, `reset-password`, `change-password` | `PasswordRecovery/ForgotPassword/`, `ResetPassword/`, `ChangePassword/`. |
| `AuthController` | `POST refresh-token`, `logout`; `GET me` | `RefreshAccessToken/`, `Logout/`, `AccountManagement/GetAccount/GetCurrentAccount/`. |
| `AuthController` | `GET version` | Metadata tĩnh trong controller; không có MediatR handler riêng. |
| `AccountManagementController` | `GET /`, `GET /{accountId}` | `AccountManagement/GetAccount/GetAccounts/`, `GetAccountById/`; đọc qua read service/Dapper. |
| `AccountManagementController` | `POST /owners`, `PATCH /{accountId}/status`, `PUT /{accountId}/roles` | `AccountManagement/CreateOwnerAccount/`, `UpdateAccountStatus/`, `AssignAccountRoles/`. |
| `AccountManagementController` | `DELETE /{accountId}`, `POST /{accountId}/restore` | `AccountManagement/SoftDeleteAccount/`, `RestoreAccount/`. |
| `StaffManagementController` | `GET /`, `GET /{staffId}`, `GET /assignable-permissions`, `GET /{staffId}/permissions` | `StaffManagement/GetStaffs/`, `GetStaffById/`, `GetAssignableStaffPermissions/`, `GetStaffPermissions/`. |
| `StaffManagementController` | `POST /`, `PUT /{staffId}/permissions`, `PATCH /{staffId}/status`, `DELETE /{staffId}`, `POST /{staffId}/restore` | `StaffManagement/CreateStaffAccount/`, `AssignStaffPermissions/`, `UpdateStaffStatus/`, `SoftDeleteStaff/`, `RestoreStaff/`. |
| `RoleManagementController` | `GET /`, `POST /`, `PUT /{roleId}`, `PATCH /{roleId}/status`, `PUT /{roleId}/permissions` | `RoleManagement/GetRoles/`, `CreateRole/`, `UpdateRole/`, `UpdateRoleStatus/`, `AssignRole/`. |
| `PermissionManagementController` | `GET /`, `POST /`, `PUT /{permissionId}`, `PATCH /{permissionId}/status` | `PermissionManagement/GetPermission/`, `CreatePermission/`, `UpdatePermission/`, `UpdatePermissionStatus/`. |

Với các dòng `Staff`, `Role`, `Permission`, xem controller để biết prefix route thực tế. API nào chỉ đọc thì tìm `I...ReadService` và `Infrastructure/ReadModels/<nhóm>/`; API nào thay đổi trạng thái thì tìm entity, repository EF và `IUnitOfWork`.

## 7. Checklist tự làm một API mới

- [ ] Viết rõ actor, route, request/response, mã lỗi, quyền và trường hợp cạnh tranh.
- [ ] Xác định command hay query; chỉ đổi Domain/schema khi có quy tắc hoặc dữ liệu mới.
- [ ] Tạo response, command/query, validator và handler cùng một folder feature.
- [ ] Tái sử dụng abstraction; triển khai EF cho ghi hoặc Dapper cho read projection và đăng ký DI.
- [ ] Thêm request model nếu cần body; controller mỏng, map HTTP status và permission đúng.
- [ ] Kiểm tra SQL script/mapping/seed nếu schema hoặc quyền mới thay đổi.
- [ ] Test success, validation, không đủ quyền, not found, conflict/concurrency và hiệu ứng dữ liệu; build + test module.

Lệnh kiểm tra: `dotnet build SystemTourTravel.sln --no-restore` và `dotnet test tests/SystemTourTravel.Modules.Auth.Tests/SystemTourTravel.Modules.Auth.Tests.csproj --no-restore`.
