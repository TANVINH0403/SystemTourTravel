# Quy Trinh Phat Trien Module Auth

Tai lieu nay ghi lai cach module Auth duoc lam tu dau den hien tai. Muc tieu khong phai chi liet ke file, ma giai thich thu tu lam, vi sao can tung nhom file, va khi mot request chay vao he thong thi no di qua nhung layer nao.

Baseline hien tai cua module la `1.0.0`, duoc ghi trong `VERSION.md`.

## 1. Boi canh va kien truc ap dung

Project `SystemTourTravel` duoc to chuc theo huong Modular Monolith. Nghia la ung dung van chay trong mot API host, nhung tung mien nghiep vu duoc tach thanh module rieng de de quan ly, de test va tranh tron logic.

Module Auth nam tai:

```text
src/Modules/Auth/
```

Module nay duoc tach thanh cac project/layer:

```text
SystemTourTravel.Modules.Auth.Domain
SystemTourTravel.Modules.Auth.Application
SystemTourTravel.Modules.Auth.Infrastructure
SystemTourTravel.Modules.Auth.Presentation
SystemTourTravel.Modules.Auth.Contracts
```

Huong phu thuoc chinh:

```text
Presentation -> Application -> Domain
Infrastructure -> Application -> Domain
API Host -> Presentation + Infrastructure
```

Y nghia tung layer:

- `Domain`: chua entity va rule cot loi cua Auth, khong phu thuoc ASP.NET Core, EF Core hay database.
- `Application`: chua use case, command, handler, validator va interface abstraction.
- `Infrastructure`: trien khai database, repository, JWT, password hashing, Google auth, SMTP, Redis, health check.
- `Presentation`: controller, request model va attribute phan quyen HTTP.
- `Contracts`: de danh cho public contract cua module neu module khac can tich hop.

Nguyen tac lam module nay la controller mong, nghiep vu di qua MediatR handler, ghi du lieu bang EF Core, validation bang FluentValidation, va cac chi tiet ha tang nam trong Infrastructure.

## 2. Trinh tu lam tu dau den hien tai

### Buoc 1: Chuan hoa nen project

Truoc khi lam Auth, project duoc dinh huong kien truc bang cac tai lieu:

- `AI/AI_ARCHITECTURE_GUIDE.md`: quy uoc Modular Monolith, Clean Architecture, Vertical Slice, CQRS.
- `AI/AI_DEVELOPMENT_WORKFLOW.md`: quy trinh truoc, trong va sau khi tao code.
- `AI/AI_CODING_STANDARD.md`: quy tac code.
- `AI/Prompts/001_ProjectFoundation.md`: prompt nen de tao cau truc du an.

O giai doan nay, viec quan trong la xac dinh Auth la mot module rieng, khong viet truc tiep vao API host.

### Buoc 2: Thiet ke database cho Auth

Database duoc tao truoc de xac dinh cac bang cot loi:

- `database/scripts/001_CreateDatabase.sql`: tao database nen.
- `database/scripts/002_Auth.sql`: tao schema chinh cua Auth.
- `database/scripts/003_User.sql`: phan lien quan user bo sung trong giai doan dau.
- `database/scripts/012_SeedBaseData.sql`: seed du lieu nen.
- `database/scripts/013_AddUserPermissionsAndOperationalPermissions.sql`: bo sung permission van hanh.
- `database/scripts/014_SeedAdminAccount.sql`: tao tai khoan admin mac dinh.
- `database/scripts/015_RecordAuthModuleVersion.sql`: ghi nhan version module.
- `database/scripts/018_RecordAuthModuleVersion_1_2_0.sql`: ghi nhan dot doi Auth identity/API tu User sang Account.
- `database/scripts/019_AddAccountSoftDeleteAudit.sql`: them nguoi xoa, ly do xoa va index phuc vu soft delete.
- `database/scripts/020_RecordAuthModuleVersion_1_3_0.sql`: ghi nhan phien ban soft delete/restore.

File quan trong nhat o buoc nay la `002_Auth.sql`. No tao cac bang:

- `Users`: tai khoan nguoi dung.
- `Roles`: vai tro nhu admin, staff, customer.
- `Permissions`: quyen han chi tiet.
- `UserRoles`: gan role cho user.
- `UserPermissions`: gan permission truc tiep cho user.
- `RolePermissions`: gan permission cho role.
- `ExternalLogins`: lien ket dang nhap ngoai, hien tai co Google.
- `UserOTPs`: luu OTP trong huong ban dau.
- `RefreshTokens`: luu refresh token.

Luu y: code Auth hien dung thuat ngu `Account`, nhung cac bang SQL `Users`, `UserRoles`, `UserPermissions`, `UserOTPs` va cot `UserId` van duoc giu de tuong thich du lieu hien co. EF Core map `Account`/`AccountId` vao cac ten vat ly nay.

Ly do lam database som la de Domain va Infrastructure co cung mot mo hinh du lieu ro rang.

### Buoc 3: Tao cau truc project/layer cho Auth

Sau khi co schema, module duoc tach thanh cac project:

- `SystemTourTravel.Modules.Auth.Domain.csproj`: project domain.
- `SystemTourTravel.Modules.Auth.Application.csproj`: project use case.
- `SystemTourTravel.Modules.Auth.Infrastructure.csproj`: project ha tang.
- `SystemTourTravel.Modules.Auth.Presentation.csproj`: project controller.
- `SystemTourTravel.Modules.Auth.Contracts.csproj`: project contract public.

Trong solution `SystemTourTravel.sln`, cac project nay duoc add vao de build cung API host.

### Buoc 4: Tao Domain entity

Domain duoc tao de bieu dien cac khai niem nghiep vu cua Auth. Cac file nam trong:

```text
src/Modules/Auth/SystemTourTravel.Modules.Auth.Domain/Accounts/
```

Cac file chinh:

- `Account.cs`: bieu dien tai khoan, email, password hash, phone, status, email verification va nghiep vu soft delete/restore.
- Khi soft delete, entity dat `IsDeleted = true`, ghi `DeletedAt`, `DeletedByAccountId`, `DeletionReason` va khoa tai khoan.
- Khi restore, entity xoa cac dau vet soft delete hien tai nhung van giu status `Locked`; Admin/Owner phai mo khoa bang API status neu muon tai khoan dang nhap lai.
- `AccountStatus.cs`: enum trang thai account, gom pending verification, active, locked.
- `Role.cs`: bieu dien vai tro.
- `Permission.cs`: bieu dien quyen.
- `AccountRole.cs`: lien ket account voi role.
- `AccountPermission.cs`: lien ket account voi permission truc tiep.
- `RolePermission.cs`: lien ket role voi permission.
- `RefreshToken.cs`: bieu dien refresh token, expiry, revoked, used, replacement.
- `ExternalLogin.cs`: lien ket account voi provider ngoai nhu Google.
- `AccountOtp.cs`: bieu dien OTP, purpose, email, hash, expiry, attempt count.

Thu tu tu duy khi tao cac file nay:

1. Tao `Account` truoc vi moi chuc nang Auth deu xoay quanh tai khoan xac thuc.
2. Tao `Role`, `Permission` va cac bang lien ket de co RBAC.
3. Tao `RefreshToken` de ho tro login va refresh token.
4. Tao `ExternalLogin` de ho tro Google login.
5. Tao `AccountOtp` de ho tro xac thuc email OTP.

Domain khong biet controller la gi, khong biet EF Core la gi, va khong tu gui email hay tao JWT. Nhung viec do se nam o Application va Infrastructure.

### Buoc 5: Tao Application abstractions

Application can xu ly use case nhung khong duoc phu thuoc truc tiep vao EF Core, Redis, SMTP, JWT implementation. Vi vay cac interface duoc dat trong:

```text
src/Modules/Auth/SystemTourTravel.Modules.Auth.Application/Abstractions/
```

Nhom `Users`:

- `IAccountRepository.cs`: tim user theo email/id, them user, cap nhat user.

Nhom `AccessControl`:

- `IRoleRepository.cs`: thao tac role.
- `IPermissionRepository.cs`: thao tac permission.
- `IAccountRoleRepository.cs`: gan/lay role cua user.
- `IAccountPermissionRepository.cs`: gan/lay permission truc tiep cua user.
- `IRolePermissionRepository.cs`: gan/lay permission cua role.

Nhom `Authentication`:

- `IPasswordHasher.cs`: hash va verify password.
- `IJwtTokenGenerator.cs`: tao access token.
- `IRefreshTokenGenerator.cs`: tao refresh token raw.
- `IRefreshTokenRepository.cs`: luu va tim refresh token.
- `IGoogleIdentityVerifier.cs`: verify Google id token.
- `IExternalLoginRepository.cs`: luu va tim external login.

Nhom `Otp`:

- `IOtpCodeGenerator.cs`: tao ma OTP.
- `IOtpHasher.cs`: hash va verify OTP.
- `IAccountOtpRepository.cs`: luu, tim, consume OTP.

Nhom `Notifications`:

- `IEmailVerificationSender.cs`: gui email verify.
- `ISmsOtpSender.cs`: gui OTP qua SMS neu can.

Nhom `Persistence`:

- `IUnitOfWork.cs`: commit transaction.

Nhom `Monitoring`:

- `IAuthMonitoringService.cs`: log su kien dang nhap that bai, login bat thuong, OTP request.

Cach doc dung: handler trong Application chi goi interface. File implementation that su nam o Infrastructure.

### Buoc 6: Tao common Auth constants va response

Nhom file nay nam tai:

```text
src/Modules/Auth/SystemTourTravel.Modules.Auth.Application/Common/Auth/
```

Cac file:

- `AuthTokenResponse.cs`: response chung cho login, Google login, refresh token.
- `AuthRoleCodes.cs`: ma role mac dinh.
- `AuthPermissionCodes.cs`: ma permission mac dinh.
- `AuthEmailRules.cs`: rule domain email cho customer, staff, admin.
- `AuthModuleVersion.cs`: thong tin version va baseline capability cua module.

Ly do tao nhom `Common/Auth` la vi nhieu use case can dung chung role code, permission code, response token va email rule.

## 3. Chi tiet theo tung nhom file

### 3.1 Register

Folder:

```text
Application/Features/Register/
```

File:

- `RegisterCommand.cs`: input use case dang ky, gom email, password va thong tin can thiet.
- `RegisterCommandValidator.cs`: validate email, password va rule email customer.
- `RegisterCommandHandler.cs`: xu ly dang ky, tao user pending verification, tao OTP, gui email verification.
- `RegisterResponse.cs`: response tra ve sau khi dang ky.

Lien ket voi file khac:

- Dung `Account.cs` de tao user.
- Dung `IAccountRepository.cs` de kiem tra va luu user.
- Dung `IPasswordHasher.cs` de hash password.
- Dung `IOtpCodeGenerator.cs`, `IOtpHasher.cs`, `IAccountOtpRepository.cs` de tao OTP.
- Dung `IEmailVerificationSender.cs` de gui OTP/email.
- Dung `IUnitOfWork.cs` de commit.
- Controller goi qua `AuthController.cs`.

Thu tu lam chuc nang nay:

1. Tao command va validator.
2. Tao handler.
3. Tao response.
4. Dam bao repository va service abstraction da co.
5. Trien khai repository/service o Infrastructure.
6. Tao request model va endpoint trong Presentation.

### 3.2 Confirm register email

Folder:

```text
Application/Features/ConfirmRegisterEmail/
```

File:

- `ConfirmRegisterEmailCommand.cs`: input xac nhan email, gom email va OTP.
- `ConfirmRegisterEmailCommandValidator.cs`: validate email, OTP, rule email customer.
- `ConfirmRegisterEmailCommandHandler.cs`: tim OTP, verify OTP, active user, danh dau OTP da dung.
- `ConfirmRegisterEmailResponse.cs`: response khi xac nhan thanh cong.

Lien ket voi file khac:

- Dung `AccountOtp.cs` de bieu dien OTP.
- Dung `IAccountOtpRepository.cs` de tim va consume OTP.
- Dung `IOtpHasher.cs` de verify OTP.
- Dung `IAccountRepository.cs` de tim va cap nhat user.
- Dung `IUnitOfWork.cs` de commit.
- Endpoint nam trong `AuthController.cs`.

### 3.3 Login bang password

Folder:

```text
Application/Features/Login/
```

File:

- `LoginCommand.cs`: input email va password.
- `LoginCommandValidator.cs`: validate email, password va allowed email domain.
- `LoginCommandHandler.cs`: verify password, check status user, tao access token va refresh token.

Lien ket voi file khac:

- Dung `IAccountRepository.cs` de tim user.
- Dung `IPasswordHasher.cs` de verify password.
- Dung `IJwtTokenGenerator.cs` de tao access token.
- Dung `IRefreshTokenGenerator.cs` va `IRefreshTokenRepository.cs` de tao va luu refresh token.
- Dung `IAccountRoleRepository.cs`, `IAccountPermissionRepository.cs`, `IRolePermissionRepository.cs` de lay role/permission dua vao JWT.
- Dung `IAuthMonitoringService.cs` de log login failure/suspicious login.
- Response dung `AuthTokenResponse.cs`.
- Endpoint nam trong `AuthController.cs`.

### 3.4 Google login

Folder:

```text
Application/Features/GoogleLogin/
```

File:

- `GoogleLoginCommand.cs`: input Google id token.
- `GoogleLoginCommandValidator.cs`: validate id token.
- `GoogleLoginCommandHandler.cs`: verify Google token, tim hoac tao user, tao external login, tao access/refresh token.

Lien ket voi file khac:

- Dung `IGoogleIdentityVerifier.cs` de verify token.
- Dung `IExternalLoginRepository.cs` de tim lien ket provider.
- Dung `ExternalLogin.cs` de luu provider user id.
- Dung `Account.cs` neu can tao user moi.
- Dung JWT va refresh token nhu login password.
- Request model nam trong `GoogleLoginRequest.cs`.
- Endpoint nam trong `AuthController.cs`.

### 3.5 Refresh access token

Folder:

```text
Application/Features/RefreshAccessToken/
```

File:

- `RefreshAccessTokenCommand.cs`: input refresh token.
- `RefreshAccessTokenCommandValidator.cs`: validate token khong rong.
- `RefreshAccessTokenCommandHandler.cs`: verify refresh token, danh dau token cu da dung, tao cap token moi.

Lien ket voi file khac:

- Dung `RefreshToken.cs`.
- Dung `IRefreshTokenRepository.cs`.
- Dung `IRefreshTokenGenerator.cs`.
- Dung `IJwtTokenGenerator.cs`.
- Dung `IAccountRepository.cs` va cac repository role/permission de tao JWT moi.
- Response dung `AuthTokenResponse.cs`.
- Endpoint nam trong `AuthController.cs`.

### 3.6 Logout

Folder:

```text
Application/Features/Logout/
```

File:

- `LogoutCommand.cs`: input refresh token can revoke.
- `LogoutCommandValidator.cs`: validate token.
- `LogoutCommandHandler.cs`: tim refresh token va revoke.

Lien ket voi file khac:

- Dung `IRefreshTokenRepository.cs`.
- Dung `IUnitOfWork.cs`.
- Endpoint nam trong `AuthController.cs`.

### 3.7 Permission management

Folder:

```text
Application/Features/PermissionManagement/
```

File:

- `PermissionManagement.cs`: gom cac command/handler/response nho cho permission management.

Chuc nang:

- Tao permission.
- Cap nhat permission.
- Lay danh sach permission.
- Lay chi tiet permission.

Lien ket voi file khac:

- Dung `Permission.cs`.
- Dung `IPermissionRepository.cs`.
- Bao ve endpoint bang `HasPermissionAttribute`.
- Controller nam trong `PermissionManagementController.cs`.
- Request model nam trong `Requests/PermissionManagement/`.

### 3.8 Role management

Folder:

```text
Application/Features/RoleManagement/
```

File:

- `RoleManagement.cs`: gom cac command/handler/response nho cho role management.

Chuc nang:

- Tao role.
- Cap nhat role.
- Lay danh sach role.
- Gan permission cho role.

Lien ket voi file khac:

- Dung `Role.cs`.
- Dung `Permission.cs`.
- Dung `RolePermission.cs`.
- Dung `IRoleRepository.cs`, `IPermissionRepository.cs`, `IRolePermissionRepository.cs`.
- Controller nam trong `RoleManagementController.cs`.
- Request model nam trong `Requests/RoleManagement/`.

### 3.9 Account va Staff management

Folder:

```text
Application/Features/AccountManagement/
```

File:

- `AccountManagement/`: gom cac use case quan ly tai khoan, role va permission.

Chuc nang:

- Tao staff account.
- Tao Owner account.
- Gan role cho account.
- Gan permission truc tiep cho staff.
- Lay thong tin access cua account/staff.
- Soft delete va restore account/staff theo phan cap Admin/Owner.

Lien ket voi file khac:

- Dung `Account.cs`, `AccountRole.cs`, `AccountPermission.cs`.
- Dung `AuthRoleCodes.cs` de dam bao staff role.
- Dung `AuthPermissionCodes.cs` de check permission quan tri.
- Dung `AuthEmailRules.cs` de bat staff email dung domain.
- Controller nam trong `AccountManagementController.cs`.
- Request model nam trong `Requests/AccountManagement/`.

Nhom file soft delete:

- `AccountManagement/SoftDeleteAccount/`: Admin xoa mem Owner, Staff hoac Customer; khong duoc xoa Admin va khong duoc tu xoa.
- `AccountManagement/RestoreAccount/`: Admin khoi phuc account da xoa.
- `StaffManagement/SoftDeleteStaff/`: Admin hoac Owner xoa mem dung target co role `STAFF`.
- `StaffManagement/RestoreStaff/`: Admin hoac Owner khoi phuc dung target co role `STAFF`.
- Khi xoa, handler thu hoi tat ca refresh token dang con hieu luc va OTP dang con su dung duoc, nhung van giu role/permission de co the khoi phuc.
- Repository doc thong thuong bo qua account da xoa; rieng handler restore dung `GetByIdIncludingDeletedAsync`.
- `ExistsByEmailAsync` van tinh ca account da xoa, vi vay email cu khong duoc dang ky lai.

## 4. Infrastructure duoc lam sau Application

Infrastructure nam tai:

```text
src/Modules/Auth/SystemTourTravel.Modules.Auth.Infrastructure/
```

### 4.1 Dependency injection

File:

- `DependencyInjection.cs`

Day la file noi tat ca implementation vao DI container. API host chi can goi:

```csharp
builder.Services.AddAuthModule(builder.Configuration);
```

File nay dang ky:

- `AuthDbContext`
- MediatR va FluentValidation
- JWT authentication
- repository
- password hasher
- Google verifier
- OTP generator/hasher/repository
- email sender
- SMS sender/logging sender
- authorization policy provider
- health checks
- monitoring service

Neu them service moi trong Auth, thuong se can quay lai file nay de dang ky.

### 4.2 Persistence va EF Core

Folder:

```text
Infrastructure/Persistence/
```

File:

- `AuthDbContext.cs`: DbContext cua module Auth, chua DbSet va ApplyConfiguration.

Folder configuration:

```text
Infrastructure/Persistence/Configurations/
```

File chinh:

- `Users/UserConfiguration.cs`: mapping bang `Users`.
- `Authentication/RefreshTokenConfiguration.cs`: mapping bang `RefreshTokens`.
- `Authentication/ExternalLoginConfiguration.cs`: mapping bang `ExternalLogins`.
- `Otp/AccountOtpConfiguration.cs`: mapping bang `UserOTPs`.
- `AccessControl/RoleConfiguration.cs`: mapping bang `Roles`.
- `AccessControl/PermissionConfiguration.cs`: mapping bang `Permissions`.
- `AccessControl/AccountRoleConfiguration.cs`: mapping bang `UserRoles`.
- `AccessControl/AccountPermissionConfiguration.cs`: mapping bang `UserPermissions`.
- `AccessControl/RolePermissionConfiguration.cs`: mapping bang `RolePermissions`.

Vai tro cua cac file mapping la dam bao EF Core biet entity trong Domain map sang table/column nao trong SQL Server.

### 4.3 Repository

Folder:

```text
Infrastructure/Persistence/Repositories/
```

File chinh:

- `Accounts/AccountRepository.cs`: implementation cua `IAccountRepository`.
- `Authentication/RefreshTokenRepository.cs`: implementation cua `IRefreshTokenRepository`.
- `Authentication/ExternalLoginRepository.cs`: implementation cua `IExternalLoginRepository`.
- `Otp/AccountOtpRepository.cs`: implementation SQL/EF cua `IAccountOtpRepository`.
- `AccessControl/RoleRepository.cs`: implementation cua `IRoleRepository`.
- `AccessControl/PermissionRepository.cs`: implementation cua `IPermissionRepository`.
- `AccessControl/AccountRoleRepository.cs`: implementation cua `IAccountRoleRepository`.
- `AccessControl/AccountPermissionRepository.cs`: implementation cua `IAccountPermissionRepository`.
- `AccessControl/RolePermissionRepository.cs`: implementation cua `IRolePermissionRepository`.

Application handler khong thao tac truc tiep `AuthDbContext`; handler goi interface, repository moi dung EF Core.

### 4.4 Authentication services

Folder:

```text
Infrastructure/Authentication/
```

File:

- `JwtOptions.cs`: config JWT.
- `JwtTokenGenerator.cs`: tao access token, dua user id, role, permission vao claims.
- `RefreshTokenGenerator.cs`: tao refresh token raw.
- `GoogleAuthOptions.cs`: config Google auth.
- `GoogleIdentityVerifier.cs`: verify Google id token.

Nhom nay phuc vu login, Google login va refresh token.

### 4.5 Passwords

Folder:

```text
Infrastructure/Passwords/
```

File:

- `BcryptPasswordHasher.cs`: hash va verify password bang bcrypt.

Register dung file nay de hash password. Login dung file nay de verify password.

### 4.6 OTP, Redis va SMS

Folder:

```text
Infrastructure/Otp/
```

File:

- `NumericOtpCodeGenerator.cs`: tao OTP dang so.
- `Sha256OtpHasher.cs`: hash OTP.
- `AccountOtpRepository.cs`: repository OTP theo database.
- `RedisAccountOtpRepository.cs`: repository OTP bang Redis.
- `LoggingSmsOtpSender.cs`: sender log thay vi gui SMS that.
- `RetryingSmsOtpSender.cs`: retry khi gui SMS.

Ban dau OTP co bang `UserOTPs`. Sau do module bo sung Redis de luu OTP tot hon cho luong xac thuc ngan han. `IAccountOtpRepository` giup handler khong can biet dang luu OTP bang SQL hay Redis.

### 4.7 Emails

Folder:

```text
Infrastructure/Emails/
```

File:

- `SmtpEmailOptions.cs`: config SMTP.
- `SmtpEmailVerificationSender.cs`: gui email verification qua SMTP.
- `LoggingEmailVerificationSender.cs`: fallback/logging sender.

Register dung `IEmailVerificationSender`, implementation that nam o day.

### 4.8 Authorization

Folder:

```text
Infrastructure/Authorization/
```

File:

- `PermissionRequirement.cs`: requirement cho permission.
- `PermissionAuthorizationPolicyProvider.cs`: tao policy dong theo permission code.
- `PermissionAuthorizationHandler.cs`: check claim permission tren user hien tai.

Nhom nay cho phep dung attribute permission o controller ma khong can khai bao tung policy thu cong trong `Program.cs`.

### 4.9 Health checks va monitoring

Folder:

```text
Infrastructure/HealthChecks/
```

File:

- `RedisOptions.cs`: config Redis.
- `RedisConnectionConfiguration.cs`: tao cau hinh ket noi Redis.
- `RedisTcpHealthCheck.cs`: check Redis TCP.
- `SmtpHealthCheck.cs`: check SMTP.

Folder:

```text
Infrastructure/Monitoring/
```

File:

- `LoggingAuthMonitoringService.cs`: log cac su kien dang chu y cua Auth.

Nhom nay duoc them de module khong chi chay duoc, ma con co kha nang quan sat va kiem tra ha tang.

## 5. Presentation va API endpoint

Presentation nam tai:

```text
src/Modules/Auth/SystemTourTravel.Modules.Auth.Presentation/
```

### 5.1 Request model

Folder:

```text
Presentation/Requests/
```

Authentication:

- `RegisterRequest.cs`: HTTP body cho register.
- `LoginRequest.cs`: HTTP body cho login.
- `GoogleLoginRequest.cs`: HTTP body cho Google login.
- `RefreshTokenRequest.cs`: HTTP body cho refresh token.
- `LogoutRequest.cs`: HTTP body cho logout.

Permission management:

- `CreatePermissionRequest.cs`: tao permission.
- `UpdatePermissionRequest.cs`: cap nhat permission.

Role management:

- `CreateRoleRequest.cs`: tao role.
- `UpdateRoleRequest.cs`: cap nhat role.
- `AssignRolePermissionsRequest.cs`: gan permission cho role.

User access management:

- `CreateOwnerAccountRequest.cs`: Admin tao tai khoan Owner.
- `AssignAccountRolesRequest.cs`: gan role cho tai khoan.
- `SoftDeleteAccountRequest.cs`: body ly do khi Admin xoa mem account.

Staff management:

- `CreateStaffAccountRequest.cs`: Admin/Owner tao staff.
- `UpdateStaffStatusRequest.cs`: khoa hoac mo khoa staff.
- `AssignStaffPermissionsRequest.cs`: gan permission nghiep vu truc tiep cho staff.
- `SoftDeleteStaffRequest.cs`: body ly do khi Admin/Owner xoa mem staff.

Request model chi la contract HTTP. No khong nen chua business logic.

### 5.2 Controllers

Folder:

```text
Presentation/Controllers/
```

File:

- `AuthController.cs`: endpoint register, confirm email, login, Google login, refresh token, logout va version info.
- `PermissionManagementController.cs`: endpoint quan ly permission.
- `RoleManagementController.cs`: endpoint quan ly role.
- `AccountManagementController.cs`: endpoint Admin quan ly toan bo tai khoan va tao Owner.
- `StaffManagementController.cs`: endpoint Admin/Owner quan ly rieng tai khoan Staff.

Controller lam cac viec:

1. Nhan request HTTP.
2. Map request sang command/query trong Application.
3. Goi `IMediator.Send`.
4. Tra ve status code phu hop.

Controller khong tu hash password, khong tu query database, khong tu viet SQL va khong chua rule nghiep vu.

Route hien tai da version hoa:

```text
/api/v1/auth
/api/v1/auth/permissions
/api/v1/auth/roles
/api/v1/auth/accounts
/api/v1/auth/staff
```

API danh muc permission co the gan cho Staff:

```text
GET /api/v1/auth/staff/assignable-permissions
-> chi ADMIN/OWNER co AUTH_USER_MANAGE
-> GetAssignableStaffPermissionsQuery
-> IAssignableStaffPermissionReadService
-> AssignableStaffPermissionReadService dung Dapper doc dbo.Permissions
-> loc theo allowlist StaffPermissionRules
-> khong tra cac permission quan tri AUTH_*
```

Frontend goi API nay de tao checkbox va gui cac `permissionId` da chon vao `POST /api/v1/auth/staff` hoac `PUT /api/v1/auth/staff/{staffId}/permissions`.

Endpoint soft delete/restore:

```text
DELETE /api/v1/auth/accounts/{accountId}       # Chi Admin
POST   /api/v1/auth/accounts/{accountId}/restore
DELETE /api/v1/auth/staff/{staffId}            # Admin hoac Owner
POST   /api/v1/auth/staff/{staffId}/restore
```

Hai endpoint `DELETE` nhan body `{ "reason": "..." }`. API list/detail thong thuong khong tra account da xoa. Endpoint restore doc truc tiep theo ID bao gom ban ghi da soft delete va tra account o trang thai `Locked`.

### 5.3 Permission attribute

File:

- `Authorization/HasPermissionAttribute.cs`

File nay giup gan permission len controller/action. Vi du cac controller quan tri se yeu cau permission nhu manage roles hoac manage users.

## 6. Noi module Auth vao API host

API host nam tai:

```text
src/SystemTourTravel.Api/
```

File quan trong:

- `Program.cs`: startup cua ung dung.
- `appsettings.json`: config chung.
- `appsettings.Development.json`: config moi truong dev.
- `SystemTourTravel.Api.csproj`: project API host.

Trong `Program.cs`, Auth duoc noi vao bang:

```csharp
builder.Services.AddAuthModule(builder.Configuration);
```

Ngoai ra API host cau hinh:

- Controllers.
- Authorization.
- Swagger.
- Rate limiter cho login, OTP, forgot password.
- Exception handler cho `ValidationException`.
- HTTPS redirection.
- Rate limiter middleware.
- Authentication middleware.
- Authorization middleware.
- Health checks.
- Map controllers.

Thu tu middleware quan trong:

```text
UseRateLimiter
UseAuthentication
UseAuthorization
MapHealthChecks
MapControllers
```

Neu thieu `UseAuthentication` hoac `UseAuthorization`, RBAC va JWT se khong hoat dong dung.

## 7. Luong chay thuc te cua cac chuc nang chinh

### 7.1 Register

```text
HTTP POST /api/v1/auth/register
-> AuthController
-> RegisterRequest
-> RegisterCommand
-> RegisterCommandValidator
-> RegisterCommandHandler
-> User domain entity
-> IAccountRepository
-> IPasswordHasher
-> IOtpCodeGenerator + IOtpHasher + IAccountOtpRepository
-> IEmailVerificationSender
-> IUnitOfWork
-> RegisterResponse
```

### 7.2 Confirm email OTP

```text
HTTP POST /api/v1/auth/confirm-register-email
-> AuthController
-> ConfirmRegisterEmailCommand
-> ConfirmRegisterEmailCommandValidator
-> ConfirmRegisterEmailCommandHandler
-> IAccountOtpRepository
-> IOtpHasher
-> IAccountRepository
-> User status active
-> IUnitOfWork
-> ConfirmRegisterEmailResponse
```

### 7.3 Login

```text
HTTP POST /api/v1/auth/login
-> AuthController
-> LoginRequest
-> LoginCommand
-> LoginCommandValidator
-> LoginCommandHandler
-> IAccountRepository
-> IPasswordHasher
-> role/permission repositories
-> IJwtTokenGenerator
-> IRefreshTokenGenerator
-> IRefreshTokenRepository
-> IAuthMonitoringService
-> AuthTokenResponse
```

### 7.4 Google login

```text
HTTP POST /api/v1/auth/google-login
-> AuthController
-> GoogleLoginRequest
-> GoogleLoginCommand
-> GoogleLoginCommandValidator
-> GoogleLoginCommandHandler
-> IGoogleIdentityVerifier
-> IExternalLoginRepository
-> IAccountRepository
-> role/permission repositories
-> IJwtTokenGenerator
-> IRefreshTokenGenerator
-> AuthTokenResponse
```

### 7.5 Refresh token

```text
HTTP POST /api/v1/auth/refresh-token
-> AuthController
-> RefreshTokenRequest
-> RefreshAccessTokenCommand
-> RefreshAccessTokenCommandValidator
-> RefreshAccessTokenCommandHandler
-> IRefreshTokenRepository
-> IAccountRepository
-> role/permission repositories
-> IJwtTokenGenerator
-> IRefreshTokenGenerator
-> AuthTokenResponse
```

### 7.6 Quan ly role/permission/user access

```text
HTTP request co JWT
-> UseAuthentication doc JWT
-> UseAuthorization check permission
-> HasPermissionAttribute
-> PermissionAuthorizationPolicyProvider
-> PermissionAuthorizationHandler
-> Controller management
-> Application feature management
-> Repository
-> IUnitOfWork
```

Sau Auth 1.1.0, luong quan ly tai khoan duoc tach ro:

```text
/api/v1/auth/accounts
-> chi ADMIN
-> xem va quan ly tai khoan toan he thong
-> tao OWNER
-> gan role thong thuong

/api/v1/auth/staff
-> ADMIN hoac OWNER
-> backend luon gioi han target co role STAFF
-> query list/detail dung Dapper
-> command tao/khoa/gan quyen dung EF Core
```

Tu Auth 1.2.0, code domain/application va public API dung thuat ngu `Account`. Ten bang SQL legacy `Users` va cot `UserId` van duoc EF Core/Dapper map lai de khong can doi schema vat ly.

### 7.7 Soft delete va restore account

```text
DELETE /api/v1/auth/accounts/{accountId} hoac /staff/{staffId}
-> AccountManagementController/StaffManagementController
-> SoftDeleteAccountRequest/SoftDeleteStaffRequest
-> SoftDeleteAccountCommand/SoftDeleteStaffCommand
-> Validator kiem tra ID va reason
-> Handler kiem tra role actor, target role va rule cam tu xoa
-> IAccountRepository.GetByIdIncludingDeletedAsync
-> Account.SoftDelete
-> IRefreshTokenRepository thu hoi session dang hoat dong
-> IAccountOtpRepository thu hoi OTP
-> IUnitOfWork.SaveChangesAsync
-> HTTP 204
```

Luong restore:

```text
POST /api/v1/auth/accounts/{accountId}/restore hoac /staff/{staffId}/restore
-> RestoreAccountCommand/RestoreStaffCommand
-> Handler tim ca ban ghi da xoa
-> kiem tra Admin/Owner va role cua target
-> Account.Restore
-> status van la Locked
-> IUnitOfWork.SaveChangesAsync
-> HTTP 200
```

Access JWT da phat truoc do la token stateless nen co the con hop le den luc het han. Refresh token bi thu hoi ngay, va moi luong login/refresh deu chan account co `IsDeleted = true`.

## 8. Timeline theo commit hien tai

Lich su commit cua nhanh hien tai cho thay module Auth di qua cac moc:

```text
0cd0e47 add script sql auth user
4e8e08d refectory feature register to change folder
085f4a0 refector dependency register
f33be92 refector architecture register
6b40991 add feaure module auth
cfa2a7f add redis to auth
48579ad add version to route api
```

Dien giai:

- `0cd0e47`: tao nen tai lieu kien truc, project structure va script SQL dau tien cho Auth/User.
- `4e8e08d`, `085f4a0`, `f33be92`: refactor register theo dung cau truc module/layer.
- `6b40991`: mo rong thanh module Auth day du hon, them login, Google login, refresh token, logout, RBAC, management controller, repository, health check, monitoring.
- `cfa2a7f`: them Redis cho OTP va seed admin account.
- `48579ad`: version hoa route API thanh `/api/v1/auth`, them `VERSION.md`, them `AuthModuleVersion`.
- Auth `1.2.0`: doi identity/public API tu User sang Account, tach Account Management va Staff Management.
- Auth `1.3.0`: them soft delete/restore, audit nguoi xoa/ly do, thu hoi refresh token va OTP.

## 9. Cach kiem tra module

Vi tai lieu nay chi mo ta quy trinh, khi them/sua code Auth thi nen kiem tra theo thu tu:

```powershell
dotnet restore
dotnet build
dotnet test
```

Test hien co:

```text
tests/SystemTourTravel.Modules.Auth.Tests/
```

File:

- `SystemTourTravel.Modules.Auth.Tests.csproj`: project test.
- `AuthDatabaseConnectionTests.cs`: test ket noi database/Auth.
- `AccountSoftDeleteTests.cs`: test entity danh dau xoa, chan xoa lap, bat buoc ly do va restore ve `Locked`.

Neu chi them tai lieu Markdown nhu file nay, khong can chay test bat buoc. Chi can kiem tra file ton tai va diff khong dung code.

## 10. Ghi chu hoc tap: khi them chuc nang Auth moi thi lam theo thu tu nao

Khi them mot use case moi vao Auth, nen di theo thu tu:

1. Xac dinh use case thuoc Auth va co can thay doi database khong.
2. Neu co schema moi, cap nhat SQL script/migration theo quy uoc project.
3. Neu co rule nghiep vu moi, cap nhat Domain entity truoc.
4. Tao command/query trong `Application/Features/<UseCase>`.
5. Tao validator bang FluentValidation.
6. Tao handler, chi goi abstraction, khong goi truc tiep EF Core/SMTP/Redis.
7. Neu handler can ha tang moi, tao interface trong `Application/Abstractions`.
8. Trien khai interface trong `Infrastructure`.
9. Dang ky service moi trong `Infrastructure/DependencyInjection.cs`.
10. Tao request model trong `Presentation/Requests`.
11. Tao hoac cap nhat controller action trong `Presentation/Controllers`.
12. Gan permission bang `HasPermissionAttribute` neu la endpoint quan tri.
13. Cap nhat seed permission/role neu endpoint can permission moi.
14. Cap nhat version neu co thay doi API contract hoac behavior dang ke.
15. Chay build/test.

Nguyen tac de nho:

- Controller chi la cua HTTP.
- Application la noi dieu phoi use case.
- Domain giu rule cot loi.
- Infrastructure lam viec voi database, token, Redis, SMTP va service ngoai.
- API host chi cau hinh ung dung va dang ky module.

