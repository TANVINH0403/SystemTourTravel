# Huong Dan Frontend Cho Module Auth

Tai lieu nay mo ta cach bieu dien module Auth tren giao dien frontend admin/user. Muc tieu la de sau nay lam FE co the nhin vao day va biet can tao man nao, goi API nao, luu token ra sao, va hien thi RBAC/permission nhu the nao.

Backend Auth hien tai co route prefix:

```text
/api/v1/auth
```

## 1. Tong quan FE can ho tro

Module Auth tren FE nen chia thanh 4 nhom man hinh:

1. Xac thuc nguoi dung:
   - Dang nhap password.
   - Dang nhap Google.
   - Dang ky customer.
   - Xac nhan email bang OTP.
   - Refresh token.
   - Logout.

2. Phan quyen va route guard:
   - Luu access token/refresh token.
   - Decode hoac luu roles tu response.
   - Kiem tra permission de an/hien menu, nut, action.
   - Xu ly `401 Unauthorized`, `403 Forbidden`, `429 Too Many Requests`.

3. Quan ly nhan vien:
   - Tao tai khoan staff.
   - Gan role cho user.
   - Xem quyen truc tiep cua user.
   - Gan permission truc tiep cho staff.

4. Quan ly RBAC:
   - Xem/tai danh sach permission.
   - Tao/cap nhat permission.
   - Xem/tai danh sach role.
   - Tao/cap nhat role.
   - Gan permission cho role.

Trong FE hien tai, admin app da co `StaffManagement.jsx`, `AdminLayout.jsx`, `ProtectedRoute.jsx`, nhung dang dung mock role `admin/staff`. Khi noi backend Auth, nen chuyen sang check permission that tu JWT/response.

## 2. Auth state tren FE

Sau login/register Google/refresh token, backend tra ve `AuthTokenResponse`:

```json
{
  "accountId": "guid",
  "email": "admin@admin.tourtravel",
  "roles": ["ADMIN"],
  "accessToken": "jwt",
  "accessTokenExpiresAt": "2026-08-08T10:00:00Z",
  "refreshToken": "raw-refresh-token",
  "refreshTokenExpiresAt": "2026-08-15T10:00:00Z"
}
```

FE nen luu:

- `accessToken`: dung cho header `Authorization`.
- `refreshToken`: dung de lay access token moi.
- `accountId`, `email`, `roles`: dung hien thi tai khoan hien tai.
- `accessTokenExpiresAt`, `refreshTokenExpiresAt`: dung biet khi nao refresh/logout.
- `permissions`: nen lay bang cach decode JWT claim `"permission"` hoac backend can bo sung endpoint profile neu sau nay muon tranh decode JWT tren FE.

Header cho API can auth:

```http
Authorization: Bearer <accessToken>
```

Luu y:

- FE khong nen chi dua vao role de hien/chan action.
- Backend dang check permission claim `"permission"`.
- Role chi la nhom quyen; permission moi la quyen that su.

## 3. Cac permission frontend can biet

Permission constants hien tai:

```text
AUTH_ROLE_MANAGE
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

Y nghia tren FE:

| Permission | FE nen cho phep |
|---|---|
| `AUTH_ROLE_MANAGE` | Vao man Role/Permission, tao/sua role, gan permission cho role. |
| `AUTH_USER_READ` | Xem danh sach/thong tin user neu backend co endpoint read users. |
| `AUTH_USER_MANAGE` | Vao man Nhan vien, tao staff, gan role, gan permission, khoa/mo khoa user neu co endpoint. |
| `DASHBOARD_READ` | Vao dashboard admin/staff. |
| `TOUR_READ` | Xem danh sach/chi tiet tour trong admin. |
| `TOUR_MANAGE` | Tao/sua/xoa/quan ly tour. |
| `BOOKING_READ` | Xem booking. |
| `BOOKING_MANAGE` | Xac nhan/huy/cap nhat booking. |
| `CUSTOMER_READ` | Xem customer. |
| `CUSTOMER_MANAGE` | Cap nhat/quan ly customer. |
| `PAYMENT_READ` | Xem payment. |
| `PAYMENT_MANAGE` | Xu ly/quan ly payment. |
| `REFUND_READ` | Xem refund. |
| `REFUND_MANAGE` | Xu ly refund. |
| `PROMOTION_READ` | Xem promotion. |
| `PROMOTION_MANAGE` | Tao/sua/quan ly promotion. |

Hien tai backend Auth moi gan truc tiep controller guard cho:

```text
AUTH_ROLE_MANAGE
AUTH_USER_MANAGE
```

Cac permission tour/booking/customer/payment/refund/promotion da seed san de cac module FE/backend tuong ung dung sau.

## 4. Doi tuong va quyen mac dinh

### ADMIN

Role `ADMIN` duoc seed co tat ca permission.

FE nen coi admin la nguoi co the:

- Vao man nhan vien.
- Vao man role/permission.
- Tao staff.
- Gan permission cho role.
- Gan permission truc tiep cho staff.
- Xem va quan ly cac phan van hanh khac neu endpoint tuong ung da co.

### STAFF

Role `STAFF` duoc seed cac permission mac dinh:

```text
DASHBOARD_READ
TOUR_READ
BOOKING_READ
BOOKING_MANAGE
CUSTOMER_READ
PAYMENT_READ
REFUND_READ
PROMOTION_READ
```

Staff moi tao tu man admin tu dong co role `STAFF`. Admin khong can chon cac quyen mac dinh nay.

Neu admin muon staff co them quyen, FE gui them `permissionIds` trong API tao staff hoac gan permission truc tiep.

Staff khong duoc gan truc tiep:

```text
AUTH_ROLE_MANAGE
AUTH_USER_MANAGE
```

Backend se tra loi loi `PermissionNotAssignableToStaff` neu FE gui 2 quyen nay cho staff.

### CUSTOMER

Customer tu dang ky se co role `CUSTOMER`. Seed hien tai khong gan permission quan tri cho role nay.

FE customer nen co khu rieng nhu:

- Dang ky.
- Xac nhan email OTP.
- Dang nhap.
- Xem profile/booking ca nhan neu sau nay co API.

Khong nen cho customer vao admin layout.

## 5. Man hinh xac thuc

### 5.1 Dang nhap password

Route backend:

```http
POST /api/v1/auth/login
```

Request:

```json
{
  "email": "admin@admin.tourtravel",
  "password": "Password123"
}
```

Response thanh cong: `AuthTokenResponse`.

FE behavior:

- Form gom email/password.
- Validate email format, password khong rong.
- Khi thanh cong, luu token va user state.
- Dieu huong theo permission:
  - Co `DASHBOARD_READ`: vao admin dashboard.
  - Customer: vao trang customer/home.
- Neu `401`: hien "Email hoac mat khau khong dung".
- Neu `403 AccountNotActive`: hien "Tai khoan chua kich hoat hoac da bi khoa".
- Neu `429`: hien "Thu qua nhieu lan, vui long thu lai sau".

### 5.2 Dang nhap Google

Route backend:

```http
POST /api/v1/auth/google-login
```

Request:

```json
{
  "idToken": "<google-id-token>"
}
```

Response thanh cong: `AuthTokenResponse`.

FE behavior:

- Lay `idToken` tu Google Identity.
- Gui `idToken` len backend.
- Backend se verify token va tao/link user neu hop le.
- Neu loi `GoogleTokenInvalid` hoac `GoogleEmailNotVerified`, hien message dang nhap Google that bai.

### 5.3 Dang ky customer

Route backend:

```http
POST /api/v1/auth/register
```

Request:

```json
{
  "email": "customer@gmail.com",
  "password": "Password123",
  "confirmPassword": "Password123"
}
```

Rule hien tai:

- Customer email phai co domain `@gmail.com`.
- Password toi thieu 8 ky tu.
- Confirm password phai trung password.

Response:

```json
{
  "accountId": "guid",
  "email": "customer@gmail.com",
  "otpExpiresAt": "2026-08-08T10:05:00Z"
}
```

FE behavior:

- Sau khi register thanh cong, dieu huong sang man xac nhan OTP.
- Luu tam `email` va `otpExpiresAt`.
- Hien countdown OTP dua vao `otpExpiresAt`.
- Neu `409 EmailAlreadyExists`: hien "Email da ton tai".

### 5.4 Xac nhan email OTP

Route backend:

```http
POST /api/v1/auth/register/confirm-email
```

Request:

```json
{
  "email": "customer@gmail.com",
  "otpCode": "123456"
}
```

Response:

```json
{
  "accountId": "guid",
  "email": "customer@gmail.com"
}
```

FE behavior:

- Form gom email readonly va OTP code.
- Neu thanh cong, thong bao kich hoat tai khoan va dua ve login.
- Neu loi, hien "OTP khong hop le hoac da het han".
- Neu `429`, hien cooldown.

### 5.5 Refresh token

Route backend:

```http
POST /api/v1/auth/refresh-token
```

Request:

```json
{
  "refreshToken": "<refresh-token>"
}
```

Response thanh cong: `AuthTokenResponse`.

FE behavior:

- Khi API tra `401` do access token het han, goi refresh token mot lan.
- Neu refresh thanh cong, cap nhat token va retry request cu.
- Neu refresh fail, clear auth state va dua ve login.

### 5.6 Logout

Route backend:

```http
POST /api/v1/auth/logout
```

Request:

```json
{
  "refreshToken": "<refresh-token>"
}
```

Response:

```json
{
  "isSuccess": true
}
```

FE behavior:

- Goi API logout neu co refresh token.
- Clear local auth state du API thanh cong hay that bai.
- Dieu huong ve login.

## 6. Route guard va menu theo permission

FE nen thay `requiredRole` bang `requiredPermission`.

Vi du:

```jsx
<ProtectedRoute requiredPermission="DASHBOARD_READ">
  <AdminDashboard />
</ProtectedRoute>
```

Helper:

```js
function hasPermission(user, permissionCode) {
  return user?.permissions?.includes(permissionCode);
}
```

Menu admin nen hien theo permission:

| Menu | Permission can co |
|---|---|
| Dashboard | `DASHBOARD_READ` |
| Quan ly Tour | `TOUR_READ` hoac `TOUR_MANAGE` |
| Booking | `BOOKING_READ` hoac `BOOKING_MANAGE` |
| Khach hang | `CUSTOMER_READ` hoac `CUSTOMER_MANAGE` |
| Hoan tien | `REFUND_READ` hoac `REFUND_MANAGE` |
| Nhan vien | `AUTH_USER_MANAGE` |
| Role & Permission | `AUTH_ROLE_MANAGE` |
| Audit Logs | tuy backend sau nay, co the can permission rieng |

Action button nen check permission rieng:

| Button/action | Permission |
|---|---|
| Them tour | `TOUR_MANAGE` |
| Sua tour | `TOUR_MANAGE` |
| Xac nhan booking | `BOOKING_MANAGE` |
| Xu ly refund | `REFUND_MANAGE` |
| Them nhan vien | `AUTH_USER_MANAGE` |
| Sua quyen staff | `AUTH_USER_MANAGE` |
| Tao role | `AUTH_ROLE_MANAGE` |
| Gan permission cho role | `AUTH_ROLE_MANAGE` |

Neu user khong co permission:

- Khong hien menu/action.
- Neu truy cap truc tiep URL, hien trang `Khong co quyen truy cap` hoac redirect ve dashboard.

## 7. Man hinh Quan ly Nhan vien

Man hien tai tuong ung component:

```text
Frontend/admin/src/features/admin/components/StaffManagement.jsx
```

Nen mo rong man nay thanh cac phan:

### 7.1 Danh sach staff

Bang nen co cot:

```text
Ho ten/Email
Vai tro
Quyen mac dinh
Quyen cap them
Tong quyen hieu luc
Trang thai
Thao tac
```

Backend hien tai da tach ro hai nhom endpoint:

- `AccountManagementController`: Admin xem va quan ly toan bo tai khoan qua `/api/v1/auth/accounts`.
- `StaffManagementController`: Admin/Owner quan ly tai khoan Staff qua `/api/v1/auth/staff`.

### 7.2 Tao staff

Truoc khi hien form, FE lay danh sach permission co the gan cho Staff:

```http
GET /api/v1/auth/staff/assignable-permissions
```

Can role `ADMIN` hoac `OWNER` va permission:

```text
AUTH_USER_MANAGE
```

Response:

```json
[
  {
    "permissionId": 6,
    "code": "TOUR_MANAGE",
    "name": "Quan ly tour",
    "group": "TOUR",
    "description": "Cho phep tao, cap nhat va quan ly tour"
  }
]
```

FE nhom checkbox theo `group`, hien thi `name` va gui cac `permissionId` da chon vao API tao Staff. Endpoint nay khong tra `AUTH_ROLE_MANAGE`, `AUTH_USER_READ`, `AUTH_USER_MANAGE`; FE khong hardcode ID permission.

Route backend:

```http
POST /api/v1/auth/staff
```

Can permission:

```text
AUTH_USER_MANAGE
```

Request:

```json
{
  "email": "staff-tour@staff.tourtravel",
  "password": "Password123",
  "confirmPassword": "Password123",
  "permissionIds": []
}
```

Rule FE:

- Email bat buoc domain `@staff.tourtravel`.
- Password toi thieu 8 ky tu.
- Confirm password trung password.
- `permissionIds` khong duoc `null`; neu khong chon them quyen thi gui `[]`.
- Khong cho chon `AUTH_ROLE_MANAGE` va `AUTH_USER_MANAGE`.

Form nen hien:

```text
Email nhan vien
Mat khau
Nhap lai mat khau

Quyen mac dinh cua STAFF
- Xem dashboard
- Xem tour
- Xem booking
- Quan ly booking
- Xem khach hang
- Xem thanh toan
- Xem hoan tien
- Xem khuyen mai

Quyen cap them
[ ] Quan ly tour
[ ] Quan ly khach hang
[ ] Quan ly thanh toan
[ ] Quan ly hoan tien
[ ] Quan ly khuyen mai
```

Response:

```json
{
  "accountId": "guid",
  "email": "staff-tour@staff.tourtravel",
  "roles": ["STAFF"],
  "directPermissionIds": [3],
  "directPermissions": ["TOUR_MANAGE"],
  "effectivePermissions": [
    "BOOKING_MANAGE",
    "BOOKING_READ",
    "CUSTOMER_READ",
    "DASHBOARD_READ",
    "PAYMENT_READ",
    "PROMOTION_READ",
    "REFUND_READ",
    "TOUR_MANAGE",
    "TOUR_READ"
  ]
}
```

FE nen hien sau khi tao:

- Vai tro: `STAFF`.
- Quyen cap them: `directPermissions`.
- Tong quyen hieu luc: `effectivePermissions`.

### 7.3 Gan role cho account

Route backend:

```http
PUT /api/v1/auth/accounts/{accountId}/roles
```

Request:

```json
{
  "roleIds": [2]
}
```

Rule:

- `roleIds` khong duoc `null`.
- Backend khong cho gan role `ADMIN` qua API nay.

FE nen khong hien `ADMIN` trong dropdown role co the gan.

### 7.4 Xem permission truc tiep cua staff

Route backend:

```http
GET /api/v1/auth/staff/{staffId}/permissions
```

Response:

```json
{
  "accountId": "guid",
  "directPermissionIds": [3],
  "directPermissions": ["TOUR_MANAGE"],
  "effectivePermissions": ["DASHBOARD_READ", "TOUR_READ", "TOUR_MANAGE"]
}
```

FE nen phan biet:

- `directPermissions`: quyen gan rieng cho staff.
- `effectivePermissions`: tong quyen staff that su co khi login.

### 7.5 Gan permission truc tiep cho staff

Route backend:

```http
PUT /api/v1/auth/staff/{staffId}/permissions
```

Request:

```json
{
  "permissionIds": [3, 15]
}
```

Rule:

- `permissionIds` khong duoc `null`; neu xoa het quyen truc tiep thi gui `[]`.
- Chi account co role `STAFF` moi duoc gan permission truc tiep.
- Khong duoc gan `AUTH_ROLE_MANAGE`, `AUTH_USER_MANAGE`.

FE nen dung checkbox grouped by permission group:

```text
TOUR
[ ] TOUR_MANAGE

CUSTOMER
[ ] CUSTOMER_MANAGE

PAYMENT
[ ] PAYMENT_MANAGE
```

Khong hien hoac disable admin-only permissions.

### 7.6 Xoa mem va khoi phuc account

Xoa mem account toan he thong, chi Admin:

```http
DELETE /api/v1/auth/accounts/{accountId}
Content-Type: application/json

{
  "reason": "Nhan vien da nghi viec"
}
```

Xoa mem Staff, Admin hoac Owner:

```http
DELETE /api/v1/auth/staff/{staffId}
Content-Type: application/json

{
  "reason": "Nhan vien da nghi viec"
}
```

Rule giao dien:

- Khong hien nut xoa tren chinh tai khoan dang dang nhap.
- Owner chi hien nut xoa cho Staff; khong hien cho Admin, Owner hoac Customer.
- Admin khong duoc xoa account co role `ADMIN`.
- Bat buoc nhap ly do, toi da 500 ky tu, va hien hop thoai xac nhan truoc khi goi API.
- API thanh cong tra `204`; FE xoa dong khoi danh sach hien tai.
- Backend giu role/permission, khoa account, thu hoi refresh token va OTP. Access token hien tai co the chi mat tac dung sau khi het han, nen FE van phai xu ly `401/403` binh thuong.

Khoi phuc:

```http
POST /api/v1/auth/accounts/{accountId}/restore
POST /api/v1/auth/staff/{staffId}/restore
```

Account sau restore van co status `Locked`. FE phai hien nut `Mo khoa` rieng; restore khong dong nghia voi cho phep dang nhap ngay. API list/detail thong thuong khong tra account da xoa, vi vay FE chi goi restore khi dang co `accountId` tu man hinh/audit phu hop; backend chua co API thung rac liet ke account da xoa.

## 8. Man hinh Role & Permission

Man nay chi danh cho user co:

```text
AUTH_ROLE_MANAGE
```

Nen tach thanh 2 tab:

```text
Roles
Permissions
```

### 8.1 Permissions tab

Routes:

```http
GET /api/v1/auth/permissions
POST /api/v1/auth/permissions
PUT /api/v1/auth/permissions/{permissionId}
```

Permission response:

```json
{
  "id": 1,
  "code": "TOUR_MANAGE",
  "name": "Quan ly tour",
  "group": "TOUR",
  "description": "Cho phep tao, cap nhat va quan ly tour"
}
```

Create request:

```json
{
  "code": "REPORT_READ",
  "name": "Xem bao cao",
  "group": "REPORT",
  "description": "Cho phep xem bao cao"
}
```

Update request:

```json
{
  "name": "Xem bao cao",
  "group": "REPORT",
  "description": "Cho phep xem bao cao"
}
```

FE rule:

- `code`, `name`, `group` required khi create.
- `name`, `group` required khi update.
- `code` nen uppercase, khong cho sua code sau khi tao.
- Neu `409 PermissionCodeAlreadyExists`, hien "Ma quyen da ton tai".

### 8.2 Roles tab

Routes:

```http
GET /api/v1/auth/roles
POST /api/v1/auth/roles
PUT /api/v1/auth/roles/{roleId}
PUT /api/v1/auth/roles/{roleId}/permissions
```

Role response:

```json
{
  "id": 2,
  "code": "STAFF",
  "roleName": "Nhan vien",
  "description": "Tai khoan nhan vien van hanh he thong",
  "permissions": ["DASHBOARD_READ", "TOUR_READ", "BOOKING_MANAGE"]
}
```

Create role request:

```json
{
  "code": "OPERATOR",
  "roleName": "Nhan vien van hanh",
  "description": "Role cho nhan vien van hanh"
}
```

Assign role permissions request:

```json
{
  "permissionIds": [1, 2, 3]
}
```

FE rule:

- `permissionIds` khong duoc `null`; neu role khong co permission thi gui `[]`.
- Can can than khi sua role `ADMIN` hoac `STAFF` vi anh huong tat ca user co role do.
- Nen hien canh bao truoc khi thay doi permission cua role he thong.

## 9. UI hien thi RBAC de nguoi dung de hieu

Tren man tao/sua staff, nen chia quyen thanh 3 nhom:

```text
Quyen mac dinh tu role STAFF
Quyen cap them rieng cho nhan vien nay
Tong quyen hieu luc
```

Vi du:

```text
Nhan vien: staff-tour@staff.tourtravel
Role: STAFF

Quyen mac dinh:
- DASHBOARD_READ
- TOUR_READ
- BOOKING_READ
- BOOKING_MANAGE

Quyen cap them:
- TOUR_MANAGE

Tong quyen hieu luc:
- DASHBOARD_READ
- TOUR_READ
- TOUR_MANAGE
- BOOKING_READ
- BOOKING_MANAGE
```

Khong nen de admin hieu nham `permissionIds` la toan bo quyen. Trong API tao staff:

```text
permissionIds = quyen cap them truc tiep
effectivePermissions = tong quyen that su
```

## 10. Error handling FE

Backend hay tra error dang:

```json
{
  "code": "EmailAlreadyExists",
  "message": "Email already exists."
}
```

FE nen map cac code quan trong:

| Error code/status | UI message |
|---|---|
| `InvalidCredentials` | Email hoac mat khau khong dung. |
| `AccountNotActive` | Tai khoan chua kich hoat hoac da bi khoa. |
| `EmailAlreadyExists` | Email da ton tai. |
| `DefaultRoleMissing` | He thong chua cau hinh role mac dinh. Bao admin ky thuat. |
| `StaffRoleMissing` | He thong chua cau hinh role STAFF. |
| `PermissionNotFound` | Mot hoac nhieu quyen khong ton tai. Hay tai lai danh sach quyen. |
| `PermissionNotAssignableToStaff` | Khong the gan quyen quan tri user/role cho staff. |
| `AdminRoleNotAssignable` | Khong the gan role admin tu giao dien nay. |
| `CannotDeleteSelf` | Khong the xoa tai khoan dang dang nhap. |
| `AccountAlreadyDeleted` / `StaffAlreadyDeleted` | Tai khoan da duoc xoa truoc do. |
| `AccountNotDeleted` / `StaffNotDeleted` | Tai khoan khong o trang thai da xoa. |
| `AdminAccountDeletionProtected` | Khong the xoa tai khoan Admin. |
| `RoleCodeAlreadyExists` | Ma role da ton tai. |
| `PermissionCodeAlreadyExists` | Ma permission da ton tai. |
| `401` | Phien dang nhap het han hoac token khong hop le. |
| `403` | Ban khong co quyen thuc hien thao tac nay. |
| `429` | Thao tac qua nhieu lan, vui long thu lai sau. |

## 11. De xuat cau truc code FE

Nen them/cap nhat cac file:

```text
src/services/authApi.js
src/context/AuthContext.jsx
src/components/common/ProtectedRoute.jsx
src/features/auth/LoginPage.jsx
src/features/auth/RegisterPage.jsx
src/features/auth/ConfirmEmailPage.jsx
src/features/admin/components/StaffManagement.jsx
src/features/admin/components/RolePermissionManagement.jsx
```

`authApi.js` nen gom:

```js
login(payload)
googleLogin(payload)
register(payload)
confirmRegisterEmail(payload)
refreshToken(payload)
logout(payload)
getPermissions()
createPermission(payload)
updatePermission(id, payload)
getRoles()
createRole(payload)
updateRole(id, payload)
assignRolePermissions(roleId, payload)
createStaff(payload)
assignAccountRoles(accountId, payload)
getStaffPermissions(staffId)
assignStaffPermissions(staffId, payload)
```

`AuthContext` nen expose:

```js
user
roles
permissions
accessToken
isAuthenticated
login
logout
hasPermission(permissionCode)
hasAnyPermission(permissionCodes)
```

## 12. Backend Auth API hien da co cho FE

Sau lan bo sung API Auth, FE co the dung cac endpoint nay de lam auth va quan ly staff/user:

```text
GET  /api/v1/auth/me
POST /api/v1/auth/login
POST /api/v1/auth/google-login
POST /api/v1/auth/register
POST /api/v1/auth/register/confirm-email
POST /api/v1/auth/register/resend-otp
POST /api/v1/auth/forgot-password
POST /api/v1/auth/reset-password
POST /api/v1/auth/change-password
POST /api/v1/auth/refresh-token
POST /api/v1/auth/logout

GET   /api/v1/auth/accounts
GET   /api/v1/auth/accounts/{accountId}
POST  /api/v1/auth/accounts/owners
PATCH /api/v1/auth/accounts/{accountId}/status
PUT   /api/v1/auth/accounts/{accountId}/roles
DELETE /api/v1/auth/accounts/{accountId}
POST   /api/v1/auth/accounts/{accountId}/restore

GET   /api/v1/auth/staff
GET   /api/v1/auth/staff/assignable-permissions
GET   /api/v1/auth/staff/{staffId}
POST  /api/v1/auth/staff
PATCH /api/v1/auth/staff/{staffId}/status
GET   /api/v1/auth/staff/{staffId}/permissions
PUT   /api/v1/auth/staff/{staffId}/permissions
DELETE /api/v1/auth/staff/{staffId}
POST   /api/v1/auth/staff/{staffId}/restore

GET  /api/v1/auth/roles
POST /api/v1/auth/roles
PUT  /api/v1/auth/roles/{roleId}
PUT  /api/v1/auth/roles/{roleId}/permissions

GET  /api/v1/auth/permissions
POST /api/v1/auth/permissions
PUT  /api/v1/auth/permissions/{permissionId}
```

Nhung API co the bo sung sau neu san pham can:

- API cap nhat profile user.
- API cap nhat thong tin staff ngoai role/permission/status.
- API liet ke account/staff da xoa neu can man hinh thung rac va khoi phuc sau khi reload.
- API audit login/session neu can theo doi bao mat.

## 13. Flow giao dien nen lam theo thu tu

Neu lam frontend Auth tu dau, nen lam theo thu tu nay de tranh roi:

### Buoc 1: Auth API client

Tao `authApi.js` truoc, gom cac ham goi backend. Buoc nay chua can UI dep, chi can request/response dung.

Can co:

```js
const AUTH_BASE = "/api/v1/auth";
```

Ham login vi du:

```js
async function login(payload) {
  return api.post(`${AUTH_BASE}/login`, payload);
}
```

Tat ca API can auth phai tu dong gan:

```http
Authorization: Bearer <accessToken>
```

### Buoc 2: AuthContext

Sau khi co API client, sua `AuthContext.jsx`.

AuthContext nen quan ly:

```text
accountId
email
roles
permissions
accessToken
refreshToken
accessTokenExpiresAt
refreshTokenExpiresAt
```

Khi login thanh cong:

1. Luu token.
2. Lay role tu response `roles`.
3. Lay permission bang decode JWT claim `"permission"`.
4. Cap nhat auth state.
5. Redirect theo permission.

### Buoc 3: ProtectedRoute theo permission

Sua `ProtectedRoute.jsx` tu `requiredRole` sang `requiredPermission`.

Vi du cu:

```jsx
<ProtectedRoute requiredRole="staff">
```

Nen doi thanh:

```jsx
<ProtectedRoute requiredPermission="DASHBOARD_READ">
```

Hoac:

```jsx
<ProtectedRoute anyPermissions={["TOUR_READ", "TOUR_MANAGE"]}>
```

### Buoc 4: AdminLayout hien menu theo permission

`AdminLayout.jsx` khong nen hien tat ca menu cho moi staff. Menu nao khong co permission thi an.

Vi du:

```js
const navItems = [
  {
    path: "/",
    label: "Dashboard",
    permissions: ["DASHBOARD_READ"]
  },
  {
    path: "/tours",
    label: "Quan ly Tour",
    permissions: ["TOUR_READ", "TOUR_MANAGE"]
  },
  {
    path: "/staff",
    label: "Nhan vien",
    permissions: ["AUTH_USER_MANAGE"]
  }
];
```

Logic:

```js
visibleNavItems = navItems.filter(item => hasAnyPermission(item.permissions));
```

### Buoc 5: Man login/register/OTP

Lam cac man authentication truoc vi cac man admin phu thuoc token.

Thu tu:

1. Login.
2. Register customer.
3. Confirm email OTP.
4. Logout.
5. Auto refresh token.

### Buoc 6: Man Staff Management

Sau khi auth state va route guard hoat dong, moi lam man staff. Man nay can permission:

```text
AUTH_USER_MANAGE
```

Neu user khong co permission nay:

- Khong hien menu `Nhan vien`.
- Neu vao truc tiep URL, hien trang `Khong co quyen`.

### Buoc 7: Man Role & Permission

Lam cuoi cung vi day la man quan tri he thong. Man nay can permission:

```text
AUTH_ROLE_MANAGE
```

Nen chi admin thay man nay.

## 14. Wireframe man tao staff

Khi admin bam `Them nhan vien`, FE nen mo modal hoac drawer.

De xuat layout:

```text
+------------------------------------------------------+
| Tao tai khoan nhan vien                              |
+------------------------------------------------------+
| Email nhan vien                                      |
| [ staff-tour@staff.tourtravel                    ]   |
| Goi y: email phai ket thuc bang @staff.tourtravel    |
|                                                      |
| Mat khau                                             |
| [ ********                                      ]    |
|                                                      |
| Nhap lai mat khau                                    |
| [ ********                                      ]    |
|                                                      |
| Quyen mac dinh cua STAFF                             |
| [readonly] Dashboard: Xem dashboard                  |
| [readonly] Tour: Xem tour                            |
| [readonly] Booking: Xem va quan ly booking           |
| [readonly] Customer: Xem khach hang                  |
| [readonly] Payment: Xem thanh toan                   |
| [readonly] Refund: Xem hoan tien                     |
| [readonly] Promotion: Xem khuyen mai                 |
|                                                      |
| Quyen cap them                                       |
| [ ] TOUR_MANAGE        Quan ly tour                  |
| [ ] CUSTOMER_MANAGE    Quan ly khach hang            |
| [ ] PAYMENT_MANAGE     Quan ly thanh toan            |
| [ ] REFUND_MANAGE      Quan ly hoan tien             |
| [ ] PROMOTION_MANAGE   Quan ly khuyen mai            |
|                                                      |
| Khong the cap cho staff                              |
| [-] AUTH_ROLE_MANAGE   Chi danh cho admin            |
| [-] AUTH_USER_MANAGE   Chi danh cho admin            |
|                                                      |
|                             [Huy] [Tao nhan vien]    |
+------------------------------------------------------+
```

Sau khi submit, FE build payload:

```js
{
  email,
  password,
  confirmPassword,
  permissionIds: selectedExtraPermissionIds
}
```

Neu khong chon quyen cap them:

```js
permissionIds: []
```

Khong bao gio gui:

```js
permissionIds: null
```

## 15. Mapping permission thanh label tren UI

FE nen co mot config rieng de hien thi permission dep hon.

Vi du:

```js
export const PERMISSIONS = {
  AUTH_ROLE_MANAGE: {
    label: "Quan ly vai tro va quyen",
    group: "AUTH",
    level: "adminOnly"
  },
  AUTH_USER_MANAGE: {
    label: "Quan ly tai khoan nhan vien",
    group: "AUTH",
    level: "adminOnly"
  },
  DASHBOARD_READ: {
    label: "Xem dashboard",
    group: "DASHBOARD",
    level: "staffDefault"
  },
  TOUR_READ: {
    label: "Xem tour",
    group: "TOUR",
    level: "staffDefault"
  },
  TOUR_MANAGE: {
    label: "Quan ly tour",
    group: "TOUR",
    level: "assignableToStaff"
  }
};
```

Nen chia 3 loai:

```text
staffDefault
assignableToStaff
adminOnly
```

Y nghia:

- `staffDefault`: staff co san tu role `STAFF`, hien readonly.
- `assignableToStaff`: admin co the tick de cap them cho staff.
- `adminOnly`: khong cho tick khi tao/sua staff.

Danh sach `staffDefault`:

```text
DASHBOARD_READ
TOUR_READ
BOOKING_READ
BOOKING_MANAGE
CUSTOMER_READ
PAYMENT_READ
REFUND_READ
PROMOTION_READ
```

Danh sach `assignableToStaff` nen bat dau voi:

```text
TOUR_MANAGE
CUSTOMER_MANAGE
PAYMENT_MANAGE
REFUND_MANAGE
PROMOTION_MANAGE
```

Danh sach `adminOnly`:

```text
AUTH_ROLE_MANAGE
AUTH_USER_MANAGE
```

## 16. Trang khong co quyen

Nen co component rieng:

```text
AccessDeniedPage
```

No hien khi:

- User da login nhung thieu permission.
- API tra `403`.
- User vao truc tiep URL cua man khong co quyen.

Noi dung nen ngan gon:

```text
Khong co quyen truy cap
Tai khoan cua ban khong co quyen thuc hien chuc nang nay.
Vui long lien he quan tri vien neu ban can duoc cap them quyen.
```

Button:

```text
Quay ve Dashboard
```

Neu user khong co `DASHBOARD_READ`, button dua ve trang home/login tuy app.

## 17. Bang permission trong man Role & Permission

Tab `Permissions` nen co table:

```text
Code | Ten quyen | Nhom | Mo ta | Dang duoc su dung | Thao tac
```

Vi du:

```text
TOUR_MANAGE | Quan ly tour | TOUR | Cho phep tao, cap nhat va quan ly tour | Co | Sua
```

Filter nen co:

- Search theo code/name.
- Filter theo group: `AUTH`, `TOUR`, `BOOKING`, `CUSTOMER`, `PAYMENT`, `REFUND`, `PROMOTION`, `DASHBOARD`.

Khi tao permission moi:

- Code uppercase.
- Group uppercase.
- Khong tao trung code.

## 18. Bang role trong man Role & Permission

Tab `Roles` nen co table:

```text
Code | Ten role | Mo ta | So permission | Permission chinh | Thao tac
```

Vi du:

```text
ADMIN | Quan tri vien | Tai khoan quan tri he thong | 16 | Tat ca quyen | Sua / Gan quyen
STAFF | Nhan vien | Tai khoan nhan vien van hanh | 8 | Dashboard, Tour read, Booking manage | Sua / Gan quyen
CUSTOMER | Khach hang | Tai khoan khach hang dat tour | 0 | - | Sua
```

Khi gan permission cho role, FE nen hien checklist theo group.

Can canh bao:

```text
Ban dang thay doi quyen cua role STAFF. Tat ca nhan vien co role STAFF se bi anh huong sau lan dang nhap/refresh token tiep theo.
```

Ly do: permission duoc dua vao JWT khi login/refresh. Neu role permission thay doi, access token cu co the van giu claim cu cho den khi het han hoac refresh.

## 19. Xu ly token va permission thay doi

Permission nam trong JWT. Vi vay co diem can hieu:

```text
User dang login -> token co permission cu
Admin sua role/permission -> database thay doi
Token cu cua user co the chua doi ngay
User login lai hoac refresh token -> token moi co permission moi
```

FE nen xu ly:

- Sau khi admin sua quyen cua chinh minh, nen thong bao dang nhap lai neu can.
- Sau khi admin sua quyen staff, staff co the can logout/login lai hoac doi access token moi.
- Khi API tra `403`, FE nen clear cache permission va co the goi refresh token mot lan neu nghi token cu.

## 20. Checklist khi bat dau code FE Auth

Checklist ngan gon:

- [ ] Tao `authApi.js` cho tat ca endpoint `/api/v1/auth`.
- [ ] Sua `AuthContext` de luu token, roles, permissions.
- [ ] Them decode JWT de lay claim `"permission"`.
- [ ] Sua `ProtectedRoute` dung permission thay vi role.
- [ ] Sua `AdminLayout` an/hien menu theo permission.
- [ ] Lam login password.
- [ ] Lam register customer.
- [ ] Lam confirm OTP.
- [ ] Lam refresh token interceptor.
- [ ] Lam logout.
- [ ] Lam form tao staff, gui `permissionIds: []` khi khong chon quyen them.
- [ ] Lam UI hien `directPermissions` va `effectivePermissions`.
- [ ] Lam tab Permissions.
- [ ] Lam tab Roles.
- [ ] Them AccessDeniedPage cho `403`.
- [ ] Map error code backend sang message tieng Viet.
