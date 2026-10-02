# Tài Liệu API Module Auth Dành Cho Frontend

Đối chiếu với source code hiện tại ngày **03/10/2026**. Tài liệu mô tả **37 API** của 5 controller Auth, không mô tả chức năng dự kiến như thể đã triển khai.

Mục tiêu: khi làm FE, biết **API làm gì, dùng ở màn hình nào, ai được gọi, gửi dữ liệu gì và xử lý kết quả ra sao**.

## 1. Phạm Vi Và Quy Ước

### 1.1. Module Auth chịu trách nhiệm gì?

- Đăng ký, xác minh email, đăng nhập, quản lý token và mật khẩu.
- Quản lý tài khoản đăng nhập: xem, khóa/mở khóa, xóa mềm, khôi phục, gán role.
- Tạo tài khoản OWNER và STAFF theo các luồng riêng.
- Quản lý danh mục role, permission và gán quyền.

Auth **không phải module hồ sơ cá nhân, hồ sơ nhân viên hay CRM khách hàng**. Dữ liệu như địa chỉ, avatar, thông tin nhân sự, lịch sử mua tour không được các API dưới đây quản lý. `GET /me` là thông tin tài khoản và quyền truy cập, không phải API chỉnh sửa hồ sơ.

### 1.2. Gửi request

```text
Base URL: {apiBaseUrl}/api/v1/auth
Authorization: Bearer {accessToken}
Content-Type: application/json       (khi có JSON body)
```

- `apiBaseUrl` là địa chỉ API host, không chứa sẵn `/api/v1/auth` nếu ghép theo mẫu trên.
- API ghi **Công khai** không yêu cầu access token. Refresh/logout vẫn cần `refreshToken` trong body.
- API được bảo vệ lấy danh tính người thao tác từ JWT. Không gửi `actorId`, role người gọi hay permission người gọi để tự chứng minh quyền.
- Response thành công thường trả trực tiếp DTO hoặc array, **không bọc trong `data` hay `value`**.
- Các ví dụ ID, email, mật khẩu dưới đây chỉ minh họa. Phải thay ID bằng giá trị API thực tế trả về.
- Ngày giờ nghiệp vụ dùng UTC. FE chuyển sang múi giờ hiển thị; thời điểm hết hạn phải lấy từ response, không tự cố định thời lượng token.
- `204 No Content` không có body: không gọi `response.json()` vô điều kiện.

### 1.3. Các loại ID

| Tên | Kiểu | Lấy từ đâu và dùng làm gì? |
| --- | --- | --- |
| `accountId` | GUID dạng chuỗi | Login, `/me`, danh sách/chi tiết account, kết quả tạo tài khoản. |
| `staffId` trên URL | GUID dạng chuỗi | Chính là `accountId` của tài khoản STAFF, không phải ID nhân viên ở một bảng khác. |
| `roleId` | Số nguyên | Trường **`id`** trong response danh mục role. |
| `permissionId` | Số nguyên | Trường **`id`** trong danh mục permission, hoặc **`permissionId`** trong danh sách quyền được gán cho staff. |

Phân biệt **tài khoản đang đăng nhập** và **tài khoản đang quản lý**. Ví dụ Admin khóa Staff: Bearer là token Admin, ID trên URL là ID Staff. Không lấy `accountId` từ login Admin để thay cho ID Staff.

### 1.4. Điều kiện phân quyền

| Ký hiệu dùng trong tài liệu | Điều kiện backend yêu cầu |
| --- | --- |
| **Công khai** | Không yêu cầu access token. |
| **Đăng nhập** | Access token hợp lệ, không yêu cầu một role cụ thể. |
| **Account Read** | Role `ADMIN` **và** permission `AUTH_USER_READ`. |
| **Account Write** | Role `ADMIN` **và** permission `AUTH_USER_MANAGE`. |
| **Staff Read** | Role `ADMIN` **hoặc** `OWNER`, đồng thời có `AUTH_USER_READ`. |
| **Staff Write** | Role `ADMIN` **hoặc** `OWNER`, đồng thời có `AUTH_USER_MANAGE`. |
| **RBAC Manage** | Đăng nhập và có permission `AUTH_ROLE_MANAGE`. |

**Lưu ý quan trọng:**

- Nhóm `/staff` là API **quản lý staff**, không có nghĩa tài khoản mang role `STAFF` được gọi nhóm này.
- Controller Role/Permission hiện kiểm tra `AUTH_ROLE_MANAGE`, **không giới hạn cứng chỉ role ADMIN**. Một account khác có quyền này trong JWT cũng có thể qua kiểm tra permission.
- Có `AUTH_USER_READ` nhưng không có role phù hợp vẫn không qua được controller Account/Staff.
- Các permission code vẫn là `AUTH_USER_READ`, `AUTH_USER_MANAGE`; FE không tự đổi thành `AUTH_ACCOUNT_*` dù tên nghiệp vụ đã đổi thành Account.
- FE dùng role và `effectivePermissions` để điều khiển giao diện; backend vẫn là nơi quyết định cho phép hay từ chối request.

## 2. Chọn Đúng API Theo Màn Hình

| Màn hình/tác vụ FE | Nhóm API nên dùng | Tránh nhầm |
| --- | --- | --- |
| Đăng ký khách hàng | `/register`, `/register/confirm-email`, `/register/resend-otp` | Không dùng để tạo staff/owner. |
| Đăng nhập mọi role bằng mật khẩu | `/login` | Không có endpoint login riêng cho từng role. |
| Đăng nhập Google của khách hàng | `/google-login` | Gửi Google ID token, không gửi access token của API này. |
| Khôi phục phiên, menu và quyền người hiện tại | `/refresh-token`, `/me` | Không gọi `/accounts/{id}` để thay `/me` cho mọi role. |
| Quản lý toàn bộ tài khoản của Admin | `/accounts` | Có thể bao gồm cả CUSTOMER, không chỉ nhân viên. |
| Quản lý nhân viên của Admin/Owner | `/staff` | Không dùng danh sách Account rồi chỉ lọc bằng FE để giới hạn Owner. |
| Checkbox quyền khi tạo/sửa staff | `/staff/assignable-permissions` | Đây là danh sách được chọn, không phải quyền đã gán. |
| Xem quyền của một staff | `/staff/{staffId}/permissions` | Phải phân biệt quyền trực tiếp với quyền hiệu lực. |
| Cấu hình vai trò/vị trí | `/roles` | Gán role cho account là endpoint thuộc `/accounts`. |
| Quản lý danh mục quyền | `/permissions` | Tạo permission không tạo ra một chức năng/API mới. |

## 3. Authentication: 12 API

### A01. `POST /api/v1/auth/register`

- **Công dụng/FE:** form đăng ký tài khoản CUSTOMER bằng email và mật khẩu. Tạo tài khoản chờ xác minh, gán role CUSTOMER và gửi OTP đăng ký.
- **Quyền:** Công khai.
- **Body:** `{"email":"customer.demo@gmail.com","username":"Customer Demo","password":"DemoPass123!","confirmPassword":"DemoPass123!"}`.
- **Ràng buộc:** email `@gmail.com`, tối đa 255 ký tự; `username` bắt buộc, tối đa 100. Password dài 8-100, có chữ hoa, chữ thường, số, ký tự đặc biệt và không chứa dấu cách. Hai mật khẩu phải khớp.
- **Thành công:** `201` với `{ accountId, email, otpExpiresAt }`. **Chưa có token**; chuyển sang màn hình OTP.
- **Lỗi đáng chú ý:** `409 EmailAlreadyExists`; `500` nếu role CUSTOMER chưa được cấu hình hoạt động.
- **Giới hạn hiện tại:** request yêu cầu `username` nhưng handler chưa lưu giá trị này vào account/profile. FE không coi đây là chức năng lưu tên hiển thị đã hoàn chỉnh.

### A02. `POST /api/v1/auth/register/confirm-email`

- **Công dụng/FE:** xác minh email bằng OTP nhận sau đăng ký; nút xác nhận ở màn hình OTP.
- **Quyền:** Công khai.
- **Body:** `{"email":"customer.demo@gmail.com","otpCode":"123456"}`. OTP là **chuỗi 6 chữ số** để giữ số 0 ở đầu nếu có.
- **Thành công:** `200` với `{ accountId, email }`. Email được xác minh; tài khoản chưa bị khóa sẽ chuyển sang Active. **Không tự đăng nhập và không trả token**.
- **FE tiếp theo:** chuyển về login hoặc thực hiện luồng login riêng.
- **Lỗi đáng chú ý:** `400 OtpInvalidOrExpired` khi mã sai, hết hạn hoặc không còn dùng được. OTP đăng ký và OTP reset mật khẩu không dùng thay thế cho nhau.

### A03. `POST /api/v1/auth/register/resend-otp`

- **Công dụng/FE:** nút gửi lại OTP trên màn hình xác minh đăng ký.
- **Quyền:** Công khai.
- **Body:** `{"email":"customer.demo@gmail.com"}`; áp dụng email khách hàng `@gmail.com`.
- **Thành công:** `200` với `{ email, otpExpiresAt }`. FE cập nhật thời gian hết hạn theo lần gửi mới.
- **Lỗi đáng chú ý:** `404 AccountNotFound`, `400 AccountAlreadyActive` nếu email đã xác minh.
- **Không dùng cho:** gửi lại mã quên mật khẩu; trường hợp đó gọi `/forgot-password`.

### A04. `POST /api/v1/auth/login`

- **Công dụng/FE:** đăng nhập email/password cho ADMIN, OWNER, STAFF, CUSTOMER qua cùng một endpoint.
- **Quyền:** Công khai.
- **Body:** `{"email":"staff.demo@staff.tourtravel","password":"DemoPass123!"}`.
- **Email hiện hỗ trợ:** `@gmail.com`, `@staff.tourtravel`, `@owner.tourtravel`, `@admin.tourtravel`. Password bắt buộc, tối đa 100 ký tự.
- **Thành công:** `200 AuthTokenResponse`, xem mục 8. FE lưu bộ token mới, gọi `/me`, rồi quyết định màn hình theo quyền thực tế.
- **Lỗi đáng chú ý:** `401 InvalidCredentials`; `403 AccountNotActive` nếu đúng mật khẩu nhưng chưa đủ điều kiện đăng nhập, ví dụ chưa xác minh hoặc bị khóa.
- Tài khoản đã xóa mềm không được login; không mặc định mọi tài khoản không đăng nhập được đều trả cùng một mã lỗi nghiệp vụ.

### A05. `POST /api/v1/auth/google-login`

- **Công dụng/FE:** nút đăng nhập Google dành cho khách hàng. Backend xác minh danh tính Google, tìm/liên kết tài khoản hiện có hoặc tạo CUSTOMER mới khi phù hợp.
- **Quyền:** Công khai.
- **Body:** `{"idToken":"<google-id-token>"}`. FE nhận token này từ luồng đăng nhập Google.
- **Điều kiện:** email Google đã xác minh, thuộc `@gmail.com`; tài khoản bị khóa/xóa không được dùng luồng này để vượt hạn chế.
- **Thành công:** `200 AuthTokenResponse`; không cần đi qua OTP đăng ký cho tài khoản mới từ Google.
- **Lỗi đáng chú ý:** `401 GoogleTokenInvalid` hoặc `GoogleEmailNotVerified`; `400 EmailDomainNotAllowed`; `403 AccountNotActive`.
- **Lưu ý tích hợp:** tài khoản Google thuần chưa có password hiện gặp giới hạn refresh token nêu ở mục 11; không giả định phiên Google đã hoạt động giống hoàn toàn phiên email/password.

### A06. `POST /api/v1/auth/forgot-password`

- **Công dụng/FE:** form quên mật khẩu, yêu cầu OTP để đặt mật khẩu mới.
- **Quyền:** Công khai.
- **Body:** `{"email":"customer.demo@gmail.com"}`. Validator chấp nhận bốn miền email của luồng login.
- **Thành công:** `200` với `{ email, otpExpiresAt }`.
- **Quy tắc quan trọng:** backend chỉ gửi OTP khi tìm thấy tài khoản đủ điều kiện đăng nhập bằng mật khẩu. Email không tồn tại hoặc tài khoản không phù hợp vẫn có thể nhận response `200` giống nhau để tránh lộ sự tồn tại tài khoản.
- **Thông báo FE phù hợp:** "Nếu tài khoản đủ điều kiện, mã xác nhận sẽ được gửi đến email." Không khẳng định `200` luôn đồng nghĩa email đã được gửi.

### A07. `POST /api/v1/auth/reset-password`

- **Công dụng/FE:** đặt mật khẩu mới bằng OTP sau khi quên mật khẩu; không yêu cầu biết mật khẩu cũ.
- **Quyền:** Công khai.
- **Body:** `{"email":"customer.demo@gmail.com","otpCode":"123456","newPassword":"NewDemoPass123!","confirmPassword":"NewDemoPass123!"}`.
- **Ràng buộc hiện tại:** mật khẩu mới 8-100 ký tự, xác nhận phải khớp; OTP bắt buộc, validator cho tối đa 20 ký tự dù mã được sinh là mã số.
- **Thành công:** `200 {"isSuccess":true}`. OTP được đánh dấu đã dùng. FE chuyển về login, **không có token mới trong response**.
- **Lỗi đáng chú ý:** `400 OtpInvalidOrExpired`.
- Handler hiện **không thu hồi toàn bộ refresh token cũ** khi reset password; không hiển thị cam kết "đã đăng xuất tất cả thiết bị".

### A08. `POST /api/v1/auth/change-password`

- **Công dụng/FE:** trang bảo mật của người đang đăng nhập, đổi mật khẩu khi biết mật khẩu hiện tại.
- **Quyền:** Đăng nhập; thao tác trên **chính account trong JWT**.
- **Body:** `{"currentPassword":"DemoPass123!","newPassword":"NewDemoPass123!","confirmPassword":"NewDemoPass123!"}`. Không gửi `accountId`.
- **Ràng buộc:** mật khẩu mới 8-100 ký tự, xác nhận phải khớp.
- **Thành công:** `200 {"isSuccess":true}`; không cấp token mới.
- **Lỗi đáng chú ý:** `400 InvalidCurrentPassword`, `404 AccountNotFound`. Tài khoản Google thuần không có password hiện tại để dùng luồng này.
- Không phải API Admin đổi mật khẩu thay người khác. Handler cũng chưa thu hồi các refresh token cũ khi đổi mật khẩu.

### A09. `POST /api/v1/auth/refresh-token`

- **Công dụng/FE:** tự gia hạn phiên khi access token sắp/hết hạn, tránh bắt người dùng login lại liên tục.
- **Quyền:** Công khai về Bearer; bắt buộc chứng minh phiên bằng refresh token còn hợp lệ.
- **Body:** `{"refreshToken":"<current-refresh-token>"}`.
- **Thành công:** `200 AuthTokenResponse`. Backend đánh dấu token cũ đã dùng và tạo **cả access token lẫn refresh token mới**.
- **FE bắt buộc:** thay toàn bộ bộ token và thời gian hết hạn, không chỉ thay `accessToken`. Mỗi lúc chỉ thực hiện một lần refresh; các request khác chờ kết quả chung.
- **Lỗi đáng chú ý:** `401 RefreshTokenInvalid` khi token không hợp lệ/hết hạn/đã dùng hoặc account không đủ điều kiện. Khi đó kết thúc phiên và yêu cầu login; không refresh lặp vô hạn.
- Token mới lấy role/quyền theo dữ liệu hiện hành. Xem giới hạn riêng với tài khoản Google thuần ở mục 11.

### A10. `POST /api/v1/auth/logout`

- **Công dụng/FE:** nút đăng xuất, thu hồi refresh token được gửi lên.
- **Quyền:** Công khai về Bearer; body phải có refresh token của phiên cần kết thúc.
- **Body:** `{"refreshToken":"<current-refresh-token>"}`.
- **Thành công:** `200 {"isSuccess":true}`. FE xóa token, auth state và cache dữ liệu nhạy cảm của người dùng.
- **Lỗi đáng chú ý:** `400 RefreshTokenInvalid` nếu không tìm thấy token.
- Không phải "đăng xuất mọi thiết bị". Access token đã phát hành cũng không bị xóa khỏi mọi nơi ngay lập tức; xem mục 10.

### A11. `GET /api/v1/auth/me`

- **Công dụng/FE:** lấy thông tin và quyền của người đang đăng nhập để dựng menu, kiểm tra nút thao tác và hiển thị tài khoản hiện tại.
- **Quyền:** Đăng nhập, dùng được cho các role, không cần `AUTH_USER_READ`.
- **Input:** chỉ Bearer, không body và không `accountId` trên URL/query.
- **Thành công:** `200 AccountResponse`, gồm `accountId`, email, trạng thái, roles, quyền trực tiếp và `effectivePermissions`.
- **Lỗi đáng chú ý:** `401` nếu không xác thực được; `404 AccountNotFound` nếu account không còn được tìm thấy, ví dụ đã xóa mềm.
- Đây là đọc dữ liệu hiện tại từ backend. Nó **không cấp lại JWT**, không chỉnh profile và không thay thế `/refresh-token`.

### A12. `GET /api/v1/auth/version`

- **Công dụng/FE:** thông tin kỹ thuật để kiểm tra phiên bản module khi tích hợp hoặc hỗ trợ lỗi.
- **Quyền:** Công khai. Không có body/query bắt buộc.
- **Thành công:** `200` với `{ module, version, releasedAt, capabilities }`.
- Không dùng danh sách `capabilities` để thay thế kiểm tra role/permission của tài khoản; đây là thông tin module, không phải quyền người dùng.

## 4. Account Management: 7 API

Nhóm này phục vụ **Admin quản trị tài khoản trên toàn hệ thống**, bao gồm tài khoản khách hàng và tài khoản nội bộ. Không có `POST /accounts` chung để chọn tạo mọi loại account.

### B01. `GET /api/v1/auth/accounts`

- **Công dụng/FE:** bảng quản lý tài khoản của Admin, gồm liệt kê, tìm kiếm, lọc và phân trang; **không chỉ là API tìm kiếm**.
- **Quyền:** Account Read.
- **Query tùy chọn:** `search`, `roleCode`, `status`, `page` (mặc định 1), `pageSize` (mặc định 20, từ 1 đến 100).
- **Ví dụ:** `?search=demo&roleCode=CUSTOMER&status=Active&page=1&pageSize=20`.
- **Cách lọc:** `search` tìm chuỗi trong **email**, không tìm họ tên/profile; `roleCode` lọc theo role đang hoạt động; `status` lọc trạng thái. Các điều kiện kết hợp với nhau.
- **Thành công:** `200 PagedAccountResponse`, gồm `{ page, pageSize, totalCount, items }`; `items` là các `AccountListItemResponse`, không kèm bộ permission chi tiết.
- Bỏ bộ lọc sẽ lấy trang tài khoản chưa xóa thuộc mọi role, kể cả CUSTOMER; không trả toàn bộ DB trong một lần. Không có query `includeDeleted`; không trả account đã xóa mềm.

### B02. `GET /api/v1/auth/accounts/{accountId}`

- **Công dụng/FE:** màn hình chi tiết tài khoản bất kỳ mà Admin được xem; kiểm tra email, trạng thái, roles và quyền.
- **Quyền:** Account Read.
- **Input:** GUID lấy từ `items[].accountId` của danh sách hoặc kết quả tạo account.
- **Thành công:** `200 AccountResponse`.
- **Lỗi đáng chú ý:** `404 AccountNotFound`, bao gồm trường hợp account đã xóa mềm.
- Không dùng endpoint này làm API "tài khoản của tôi" cho STAFF/CUSTOMER; dùng `/me`.

### B03. `POST /api/v1/auth/accounts/owners`

- **Công dụng/FE:** form "Tạo tài khoản chủ doanh nghiệp" dành cho Admin.
- **Quyền:** Account Write.
- **Body:** `{"email":"owner.demo@owner.tourtravel","password":"DemoPass123!","confirmPassword":"DemoPass123!"}`.
- **Ràng buộc:** email miền `@owner.tourtravel`, tối đa 255; password 8-100; xác nhận phải khớp.
- **Thành công:** `201 OwnerAccountResponse` với `{ accountId, email, roles, effectivePermissions }`.
- Tài khoản được xác minh email trong luồng tạo và ở trạng thái Active, có role OWNER. Không trả token, không thay phiên Admin đang đăng nhập, không tạo hồ sơ tổ chức riêng.
- **Lỗi đáng chú ý:** `409 EmailAlreadyExists`, `404 OwnerRoleMissing` nếu role OWNER không tồn tại/không hoạt động. Handler hiện không giới hạn chỉ được có một Owner.

### B04. `PATCH /api/v1/auth/accounts/{accountId}/status`

- **Công dụng/FE:** thao tác khóa/mở khóa tài khoản, không xóa tài khoản khỏi danh sách.
- **Quyền:** Account Write.
- **Body khóa:** `{"status":"Locked"}`. **Body mở khóa:** `{"status":"Active"}`.
- **Thành công:** `200 AccountResponse`. FE cập nhật theo `status` thực tế trong response.
- **Quy tắc:** không tự đổi trạng thái chính Admin đang gọi; không đổi trạng thái account mang role ADMIN qua endpoint này. Account đã xóa phải restore trước.
- Gửi `Active` là yêu cầu mở khóa: nếu email chưa xác minh, trạng thái thực tế trở về **PendingVerification**, không tự bỏ qua xác minh email.
- **Lỗi:** `403 CannotManageSelf`/`AdminAccountStatusProtected`; `404 AccountNotFound`; `400` với trạng thái không được hỗ trợ. Không gửi số `2`, chuỗi `"2"`, `"Unknown"` hay `"PendingVerification"` để cập nhật.

### B05. `PUT /api/v1/auth/accounts/{accountId}/roles`

- **Công dụng/FE:** hộp thoại chỉnh danh sách role của tài khoản, ví dụ thêm role nghiệp vụ cho một STAFF.
- **Quyền:** Account Write.
- **Body:** `{"roleIds":[2,1010]}`; ID minh họa, phải lấy từ danh mục role.
- **Thành công:** `200 AccountRolesResponse` với `{ accountId, roles }`, trong đó `roles` là mảng **code**, không phải ID.
- **Thay thế toàn bộ:** muốn giữ STAFF và thêm một role nghiệp vụ thì phải gửi ID của **cả hai**. `[]` gỡ toàn bộ role của tài khoản được phép chỉnh; `null` không hợp lệ.
- **Bảo vệ:** không chỉnh role cho account đang mang ADMIN/OWNER; không gán ADMIN/OWNER qua endpoint này. Tạo Owner bằng B03.
- **Lỗi:** `400 ProtectedAccountRolesCannotBeChanged`/`ProtectedRoleNotAssignable`; `404 AccountNotFound`/`RoleNotFound`; `409 RoleInactive`.
- Chỉ thay role, không tự xóa quyền trực tiếp đã gán. Nếu bỏ role STAFF, account không còn thuộc nhóm staff; role nghiệp vụ tùy chỉnh không tự được hiểu là STAFF.

### B06. `DELETE /api/v1/auth/accounts/{accountId}`

- **Công dụng/FE:** thao tác xóa mềm tài khoản sau hộp thoại xác nhận và nhập lý do, không phải xóa vật lý DB.
- **Quyền:** Account Write.
- **Body JSON bắt buộc:** `{"reason":"Tài khoản không còn được sử dụng"}`; lý do không rỗng, tối đa 500 ký tự. FE phải gửi body ngay cả khi method là DELETE.
- **Thành công:** `204`, không body. Account được đánh dấu xóa, chuyển Locked, ghi audit xóa; các refresh token đang hoạt động và OTP bị thu hồi.
- **FE tiếp theo:** bỏ dòng khỏi danh sách/cache; giữ ID nếu cung cấp thao tác khôi phục tiếp theo. Không thể GET chi tiết thông thường của account đã xóa.
- **Lỗi:** `403 CannotDeleteSelf`/`AdminAccountDeletionProtected`; `404 AccountNotFound`; `409 AccountAlreadyDeleted`.
- Email của account xóa mềm vẫn tồn tại; không coi thao tác này là cách giải phóng email để đăng ký tài khoản mới.

### B07. `POST /api/v1/auth/accounts/{accountId}/restore`

- **Công dụng/FE:** khôi phục account đã xóa mềm khi đã biết ID của account đó.
- **Quyền:** Account Write. **Không body**.
- **Thành công:** `200 AccountResponse`, account trở lại danh sách chưa xóa nhưng **status vẫn là Locked**.
- **FE tiếp theo:** hiển thị "Đã khôi phục, tài khoản đang khóa"; chỉ gọi B04 mở khóa sau một hành động có chủ đích. Refresh token cũ đã thu hồi không được phục hồi.
- **Lỗi:** `404 AccountNotFound`; `409 AccountNotDeleted`; `403 AdminAccountRestoreProtected`.
- Backend chưa có API liệt kê thùng rác, nên không thể xây màn hình duyệt mọi account đã xóa chỉ bằng `GET /accounts` hiện tại.

## 5. Staff Management: 9 API

Nhóm này là quản lý **account mang role STAFF trong cùng công ty**. Hiện không có `organizationId`, `departmentId` hoặc bộ lọc "chỉ staff do Owner này tạo". `staffId` trong các URL dưới đây chính là `accountId` của staff.

### C01. `GET /api/v1/auth/staff`

- **Công dụng/FE:** bảng nhân viên cho Admin/Owner, không lẫn toàn bộ account khách hàng.
- **Quyền:** Staff Read.
- **Query:** `search`, `status`, `page=1`, `pageSize=20`; `page > 0`, `pageSize` từ 1 đến 100.
- **Ví dụ:** `?search=sale&status=Active&page=1&pageSize=20`.
- **Thành công:** `200 PagedStaffResponse` với `{ page, pageSize, totalCount, items }`. Mỗi item là `StaffResponse`, có cả các trường quyền.
- `search` tìm trong email. Chỉ chọn account có role STAFF đang hoạt động và chưa xóa; không có `roleCode` tùy chọn để đổi nhóm dữ liệu.

### C02. `GET /api/v1/auth/staff/{staffId}`

- **Công dụng/FE:** trang chi tiết tài khoản nhân viên trước khi xem quyền, khóa hoặc xóa.
- **Quyền:** Staff Read. Không body.
- **Thành công:** `200 StaffResponse`; lấy `staffId` từ `accountId` của dòng danh sách.
- **Lỗi:** `404 StaffNotFound` nếu không có account phù hợp, đã xóa hoặc không thuộc STAFF.
- Không phải hồ sơ nhân sự đầy đủ như chức danh, phòng ban, hợp đồng lao động.

### C03. `GET /api/v1/auth/staff/assignable-permissions`

- **Công dụng/FE:** lấy **các quyền được phép chọn** để dựng checkbox trong form tạo staff hoặc chỉnh quyền trực tiếp của staff.
- **Quyền:** Staff Write. Không cần `staffId`, body hay query.
- **Thành công:** `200` array `AssignableStaffPermissionResponse`: `{ permissionId, code, name, group, description }`.
- Danh sách đã lọc permission **đang hoạt động và thuộc danh sách backend cho phép gán trực tiếp cho STAFF**: Dashboard; đọc/quản lý Tour, Booking, Customer, Payment, Refund, Promotion.
- Không bao gồm `AUTH_ROLE_MANAGE`, `AUTH_USER_READ`, `AUTH_USER_MANAGE`. Permission mới tạo tùy ý cũng không tự được thêm vào danh sách cho phép này.
- Khác `/permissions`: đây là **danh mục lựa chọn theo nghiệp vụ staff**, dùng được cho Owner có Staff Write. Không phải danh sách quyền hiện tại của một staff; muốn biết checkbox nào đang được chọn, gọi thêm C06.

### C04. `POST /api/v1/auth/staff`

- **Công dụng/FE:** form tạo tài khoản nhân viên và chọn quyền ngay lúc tạo.
- **Quyền:** Staff Write.
- **Body:** `{"email":"staff.demo@staff.tourtravel","password":"DemoPass123!","confirmPassword":"DemoPass123!","permissionIds":[1003,1005]}`.
- **Ràng buộc:** email `@staff.tourtravel`, tối đa 255; password 8-100 và xác nhận khớp. `permissionIds` bắt buộc không null; gửi `[]` nếu không chọn quyền trực tiếp nào.
- **Thành công:** `201 StaffAccountResponse`: account được xác minh và Active, có role STAFF và các permission trực tiếp được chọn. Không trả token, không đăng nhập thay staff.
- ID permission lấy từ C03; không lấy theo ví dụ cố định hoặc tự đoán ID liền nhau trong DB.
- **Lỗi:** `409 EmailAlreadyExists`/`PermissionInactive`; `404 StaffRoleMissing`/`PermissionNotFound`; `400 PermissionNotAssignableToStaff`.
- Quyền hiệu lực vẫn có thể bao gồm quyền kế thừa từ role trong DB. Gửi `[]` **không đồng nghĩa luôn không có quyền nào**; đọc `effectivePermissions` trong response.

### C05. `PATCH /api/v1/auth/staff/{staffId}/status`

- **Công dụng/FE:** nút khóa/mở khóa trên màn hình Staff mà Owner cũng được sử dụng.
- **Quyền:** Staff Write.
- **Body:** `{"status":"Locked"}` hoặc `{"status":"Active"}`. Quy ước string và xác minh email giống B04.
- **Thành công:** `200 StaffResponse`.
- **Lỗi:** `404 StaffNotFound`; `403 TargetAccountIsNotStaff`; `400` nếu trạng thái không được phép.
- Chỉ thao tác account có STAFF, không dùng endpoint này để quản lý CUSTOMER/OWNER thuần. Không thay thế thao tác restore khi staff đã xóa mềm.

### C06. `GET /api/v1/auth/staff/{staffId}/permissions`

- **Công dụng/FE:** xem một nhân viên đang được gán trực tiếp những gì và thực tế có những quyền hiệu lực nào.
- **Quyền:** Staff Read. Không body.
- **Thành công:** `200 StaffPermissionsResponse` với `{ staffId, directPermissionIds, directPermissions, effectivePermissions }`.
- `directPermissionIds`: ID các quyền trực tiếp đang hoạt động, dùng đối chiếu checkbox C03; `directPermissions`: code của các quyền đó; `effectivePermissions`: hợp quyền trực tiếp và quyền kế thừa đang hiệu lực.
- **FE:** phần chỉnh quyền trực tiếp chỉ chọn theo `directPermissionIds`, không chọn theo toàn bộ `effectivePermissions` rồi vô tình biến quyền kế thừa thành quyền trực tiếp.
- **Lỗi:** `404 StaffNotFound` nếu không có staff phù hợp. Trường ID của response này là **`staffId`**, khác `accountId` trong `StaffResponse`.

### C07. `PUT /api/v1/auth/staff/{staffId}/permissions`

- **Công dụng/FE:** nút lưu sau khi chỉnh bộ quyền trực tiếp của nhân viên.
- **Quyền:** Staff Write.
- **Body:** `{"permissionIds":[1003,1005]}`; chỉ gửi ID đang được chọn, lấy từ C03.
- **Thành công:** `200 StaffPermissionsResponse`; FE lấy lại quyền hiệu lực từ response để hiển thị.
- **Thay thế toàn bộ quyền trực tiếp:** ID bị bỏ khỏi danh sách sẽ bị gỡ. `[]` gỡ hết quyền trực tiếp, `null` không hợp lệ. Không xóa quyền kế thừa từ role.
- **Lỗi:** `404 StaffNotFound`/`PermissionNotFound`; `403 TargetAccountIsNotStaff`; `409 PermissionInactive`; `400 PermissionNotAssignableToStaff`.
- Quyền trực tiếp cũ ngoài danh sách được phép hoặc đã ngừng hoạt động không tự được bảo toàn khi gửi bộ lựa chọn mới. Cần kiểm tra dữ liệu cũ khi thiết kế form chỉnh quyền; không khẳng định form này giữ nguyên mọi gán quyền lịch sử.

### C08. `DELETE /api/v1/auth/staff/{staffId}`

- **Công dụng/FE:** xóa mềm tài khoản nhân viên, ví dụ khi nghỉ việc.
- **Quyền:** Staff Write.
- **Body:** `{"reason":"Nhân viên nghỉ việc"}`; bắt buộc, tối đa 500 ký tự.
- **Thành công:** `204`, không body. Staff bị xóa mềm/khóa; thu hồi refresh token đang hoạt động và OTP như B06.
- **Bảo vệ:** không tự xóa chính người gọi; target phải có role STAFF và không có role ADMIN.
- **Lỗi:** `404 StaffNotFound`; `409 StaffAlreadyDeleted`; `403 CannotDeleteSelf`/`TargetAccountIsNotStaff`/`AdminAccountDeletionProtected`.
- FE xóa dòng khỏi danh sách, không xử lý như xóa hồ sơ nhân sự hay mọi dữ liệu nghiệp vụ có liên quan.

### C09. `POST /api/v1/auth/staff/{staffId}/restore`

- **Công dụng/FE:** khôi phục account STAFF đã xóa mềm khi đã biết ID.
- **Quyền:** Staff Write. **Không body**.
- **Thành công:** `200 StaffResponse`, trạng thái **Locked**. Muốn mở khóa phải gọi C05 riêng.
- **Lỗi:** `404 StaffNotFound`; `409 StaffNotDeleted`; `403 TargetAccountIsNotStaff`/`AdminAccountRestoreProtected`.
- Vẫn kiểm tra target có STAFF; không thể dùng để khôi phục CUSTOMER/OWNER thuần. Danh sách C01 chưa có chế độ hiển thị staff đã xóa.

## 6. Role Management: 5 API

Toàn bộ nhóm yêu cầu **RBAC Manage**. Role là tập hợp permission, có thể gán cho nhiều account. Tạo role mới không tự tạo nhân viên và không tự gán cho account nào.

### D01. `GET /api/v1/auth/roles`

- **Công dụng/FE:** bảng danh mục role, dữ liệu cho form gán role hoặc form cấu hình quyền của role.
- **Query:** `includeInactive=false` mặc định chỉ trả role đang hoạt động; `?includeInactive=true` trả **cả hoạt động và ngừng hoạt động**.
- **Thành công:** `200` array `RoleResponse`, không phân trang. Mỗi phần tử có `id`, `code`, `roleName`, `description`, `isActive`, `isSystem`, `permissions`.
- `permissions` là mảng **code** đã liên kết với role, có thể gồm permission đã inactive. Đây không phải danh sách quyền hiệu lực của một account.
- Form gán role cho account phải loại ADMIN/OWNER khỏi lựa chọn và xử lý account được bảo vệ theo B05; không mặc định mọi role lấy về đều được gán qua B05.

### D02. `POST /api/v1/auth/roles`

- **Công dụng/FE:** nút tạo vai trò/vị trí nghiệp vụ mới, ví dụ nhân viên điều hành tour.
- **Body:** `{"code":"TOUR_OPERATOR","roleName":"Điều hành tour","description":"Vai trò cho bộ phận điều hành"}`.
- **Ràng buộc:** code bắt buộc tối đa 50, roleName bắt buộc tối đa 100, description tùy chọn tối đa 255 ký tự.
- **Thành công:** `201 RoleResponse`; role mới `isActive=true`, `isSystem=false`, chưa có permission.
- **FE tiếp theo:** dùng `id` trả về để gán permission bằng D04, sau đó gán role cho account bằng B05 nếu được phép.
- **Lỗi:** `409 RoleCodeAlreadyExists`, kể cả khi code đã thuộc role inactive. Không dùng việc tạo lại để thay cho kích hoạt lại.

### D03. `PUT /api/v1/auth/roles/{roleId}`

- **Công dụng/FE:** sửa tên hiển thị và mô tả role.
- **Body:** `{"roleName":"Điều hành tour nội địa","description":"Phụ trách tour nội địa"}`; độ dài như D02.
- **Thành công:** `200 RoleResponse`. **Không sửa code, không thay permission, không thay trạng thái** qua API này.
- **Lỗi:** `404 RoleNotFound`; lỗi dữ liệu đầu vào `400`.
- Dùng D04 cho quyền, D05 cho ngừng/kích hoạt lại role; không gửi thêm các trường này rồi giả định chúng đã được cập nhật.

### D04. `PUT /api/v1/auth/roles/{roleId}/permissions`

- **Công dụng/FE:** hộp thoại "Quyền của vai trò"; các account có role này kế thừa bộ quyền được cấu hình.
- **Body:** `{"permissionIds":[1003,1005]}`; lấy ID từ danh mục `/permissions`, không phải code string.
- **Thành công:** `200 RoleResponse` với bộ code permission được gán.
- **Thay thế toàn bộ:** gửi cả bộ quyền muốn giữ; `[]` gỡ hết permission của role. `null` không hợp lệ. Chỉ nhận permission đang hoạt động.
- **Lỗi:** `404 RoleNotFound`/`PermissionNotFound`; `409 PermissionInactive`.
- Đây là thay đổi có thể ảnh hưởng **nhiều account**, không phải quyền riêng một staff. Quyền trực tiếp của account vẫn được giữ. Backend không dùng whitelist gán trực tiếp Staff của C03 để giới hạn endpoint này.
- Nếu role có permission inactive, FE cần hiển thị rõ và yêu cầu lựa chọn giữ bằng cách kích hoạt lại hoặc loại khỏi bộ mới; gửi lại ID inactive sẽ bị từ chối.

### D05. `PATCH /api/v1/auth/roles/{roleId}/status`

- **Công dụng/FE:** nút "Ngừng sử dụng"/"Kích hoạt lại" role; thay cho nhu cầu xóa role khỏi danh sách đang sử dụng.
- **Body:** `{"isActive":false}` để ngừng; `{"isActive":true}` để kích hoạt. Trường bắt buộc là boolean, không bỏ trống/null.
- **Thành công:** `200 RoleResponse`. Khi inactive, role bị ẩn khỏi danh sách mặc định và không được gán mới cho account.
- Không xóa các liên kết account-role hoặc role-permission. Việc cấp role/quyền mới qua token bỏ qua role inactive; kích hoạt lại có thể làm các liên kết cũ có hiệu lực trở lại.
- **Bảo vệ:** `isSystem=true` không được ngừng hoạt động; trả `409 SystemRoleStatusProtected`. Không tìm thấy trả `404 RoleNotFound`.
- FE mở bộ lọc "Tất cả/Ngừng sử dụng" bằng D01 với `includeInactive=true`, rồi tự lọc `isActive=false` nếu chỉ cần nhóm ngừng sử dụng. Không có API DELETE role.

## 7. Permission Management: 4 API

Toàn bộ nhóm yêu cầu **RBAC Manage**. Đây là quản trị **danh mục quyền**, không phải màn hình gán quyền riêng từng người.

### E01. `GET /api/v1/auth/permissions`

- **Công dụng/FE:** bảng danh mục quyền và danh sách checkbox cho màn hình gán quyền cho role.
- **Query:** `includeInactive=false` mặc định chỉ active; `true` trả cả active và inactive.
- **Thành công:** `200` array `PermissionResponse`: `{ id, code, name, group, description, isActive, isSystem }`, không phân trang.
- Có thể nhóm theo `group` trên FE. Đây không phải tất cả quyền của account đang login, và không phải bộ quyền được phép gán trực tiếp cho staff.
- Owner có Staff Write nhưng thiếu `AUTH_ROLE_MANAGE` phải dùng C03 cho form staff, không gọi endpoint này thay thế.

### E02. `POST /api/v1/auth/permissions`

- **Công dụng/FE:** tạo một mã quyền mới trong danh mục, ví dụ khi bổ sung nghiệp vụ duyệt tour.
- **Body:** `{"code":"TOUR_APPROVE","name":"Duyệt tour","group":"TOUR","description":"Cho phép duyệt tour theo nghiệp vụ"}`.
- **Ràng buộc:** code và group bắt buộc tối đa 50, name bắt buộc tối đa 100, description tùy chọn tối đa 255 ký tự.
- **Thành công:** `201 PermissionResponse`, `isActive=true`, `isSystem=false`.
- **Không tự động:** không gán cho bất kỳ role/account nào, không tự cấp cho Admin, không tạo menu/nút/API duyệt tour. Chức năng thật phải được backend triển khai và kiểm tra permission tương ứng; FE cũng phải có giao diện phù hợp.
- **Lỗi:** `409 PermissionCodeAlreadyExists`, bao gồm code đã inactive. Permission mới không tự xuất hiện trong whitelist C03.

### E03. `PUT /api/v1/auth/permissions/{permissionId}`

- **Công dụng/FE:** sửa tên hiển thị, nhóm và mô tả của một permission đã có.
- **Body:** `{"name":"Duyệt tour","group":"TOUR","description":"Quyền duyệt nội dung tour"}`; độ dài như E02.
- **Thành công:** `200 PermissionResponse`. **Không đổi code**, không đổi việc gán permission và không đổi trạng thái.
- **Lỗi:** `404 PermissionNotFound`; dữ liệu không hợp lệ `400`.
- Đổi `name` chỉ đổi nhãn hiển thị, không đổi logic kiểm tra quyền tại endpoint đang sử dụng code đó.

### E04. `PATCH /api/v1/auth/permissions/{permissionId}/status`

- **Công dụng/FE:** ngừng sử dụng hoặc kích hoạt lại một permission tùy chỉnh.
- **Body:** `{"isActive":false}` hoặc `{"isActive":true}`; bắt buộc boolean, không null.
- **Thành công:** `200 PermissionResponse`. Inactive bị ẩn khỏi danh sách mặc định, không được gán mới và bị loại khỏi quyền hiệu lực khi tính/cấp token mới.
- Liên kết với role/account vẫn còn. Kích hoạt lại có thể khôi phục quyền theo các liên kết cũ; FE cần thông báo rõ phạm vi ảnh hưởng trước khi xác nhận.
- **Bảo vệ:** `isSystem=true` không được ngừng; trả `409 SystemPermissionStatusProtected`. Không tìm thấy trả `404 PermissionNotFound`.
- Xem các quyền ngừng sử dụng bằng E01 với `includeInactive=true`, không có API DELETE permission. JWT cũ có thể còn quyền cho tới khi hết hạn; xem mục 10.

## 8. Đọc Đúng Response

### 8.1. Bộ token

`AuthTokenResponse` được trả khi login, Google login và refresh thành công:

```json
{
  "accountId": "11111111-1111-4111-8111-111111111111",
  "email": "staff.demo@staff.tourtravel",
  "roles": ["STAFF"],
  "accessToken": "<access-token>",
  "accessTokenExpiresAt": "2026-10-03T10:15:00Z",
  "refreshToken": "<refresh-token>",
  "refreshTokenExpiresAt": "2026-10-10T10:00:00Z"
}
```

Các ngày trên chỉ minh họa. Response này **không có trường `permissions` hoặc `effectivePermissions`**. Gọi `/me` để lấy dữ liệu quyền cho UI; JWT chứa các claim `permission` dùng để backend kiểm tra.

### 8.2. Chi tiết account và staff

`AccountResponse` và `StaffResponse` có cùng các trường JSON sau:

```json
{
  "accountId": "11111111-1111-4111-8111-111111111111",
  "email": "staff.demo@staff.tourtravel",
  "emailVerified": true,
  "status": "Active",
  "createdAt": "2026-10-03T10:00:00Z",
  "updatedAt": null,
  "roles": ["STAFF"],
  "directPermissionIds": [1003],
  "directPermissions": ["TOUR_READ"],
  "effectivePermissions": ["TOUR_READ"]
}
```

**Ý nghĩa quyền:** `effectivePermissions` là hợp không trùng lặp giữa quyền trực tiếp đang hoạt động và quyền đang hoạt động kế thừa từ các role đang hoạt động. Đây không chỉ là quyền của role STAFF; account nhiều role được tổng hợp quyền từ các role đó.

Response chi tiết hiện **không có** họ tên/profile, `roleIds`, `isDeleted`, lý do xóa hay thời điểm xóa. Không xây form dựa vào các trường chưa được trả về. `directPermissionIds`/`directPermissions` trong các API đọc đã loại quyền inactive.

### 8.3. Response phân trang và response chuyên biệt

| Response | Các trường JSON và ý nghĩa |
| --- | --- |
| `PagedAccountResponse` | `page`, `pageSize`, `totalCount`, `items`. Item có `accountId`, `email`, `emailVerified`, `status`, `createdAt`, `updatedAt`, `roles`; **không có bộ quyền chi tiết**. |
| `PagedStaffResponse` | Cùng cấu trúc trang; mỗi item là `StaffResponse` ở trên. |
| `OwnerAccountResponse` | `accountId`, `email`, `roles`, `effectivePermissions`. Không có token hoặc trường status. |
| `StaffAccountResponse` | `accountId`, `email`, `roles`, `directPermissionIds`, `directPermissions`, `effectivePermissions`. Không có token hoặc trường status. |
| `AccountRolesResponse` | `accountId`, `roles` là mảng code string. |
| `StaffPermissionsResponse` | **`staffId`**, `directPermissionIds`, `directPermissions`, `effectivePermissions`. |
| `RoleResponse` | **`id`**, `code`, `roleName`, `description`, `isActive`, `isSystem`, `permissions` là mảng code string đã liên kết. |
| `PermissionResponse` | **`id`**, `code`, `name`, `group`, `description`, `isActive`, `isSystem`. |
| `AssignableStaffPermissionResponse` | **`permissionId`**, `code`, `name`, `group`, `description`. Không có `isActive`/`isSystem`; API đã lọc theo điều kiện cho phép. |

FE tự tính số trang bằng `Math.ceil(totalCount / pageSize)`; backend không trả `totalPages`, `hasNextPage` hay `hasPreviousPage`. Danh sách rỗng là thành công với `items: []`, không phải lỗi 404.

### 8.4. Trạng thái tài khoản khác trạng thái role/permission

| Đối tượng | Giá trị | Cách dùng trên FE |
| --- | --- | --- |
| Account/Staff | `PendingVerification` | Hiển thị đang chờ xác minh email; có thể dùng để lọc danh sách, không dùng làm giá trị cập nhật status. |
| Account/Staff | `Active` | Đã mở khóa/hoạt động; vẫn phải xét các điều kiện khác khi đăng nhập. |
| Account/Staff | `Locked` | Đang bị khóa. Account sau restore cũng ở trạng thái này. |
| Role/Permission | `isActive: true/false` | Đang sử dụng/ngừng sử dụng danh mục. |
| Role/Permission | `isSystem: true/false` | Quyết định có được ngừng hoạt động hay không. Không có nghĩa mọi thao tác sửa metadata/gán quyền đều bị cấm. |

Status account được gửi bằng string trong JSON theo converter hiện tại. Khi lọc qua query string cũng nên dùng tên rõ ràng như `status=Locked`, không phụ thuộc giá trị số của enum.

## 9. Luồng FE Nên Thực Hiện

### 9.1. Đăng ký và bắt đầu phiên

1. Gửi A01; lưu tạm `email`, `otpExpiresAt` để hiển thị form OTP.
2. Gửi A02 khi nhập mã; dùng A03 nếu cần gửi lại.
3. Sau xác minh thành công, đăng nhập bằng A04.
4. Lưu bộ token trong cơ chế quản lý phiên đã chọn, không log token/mật khẩu vào console.
5. Gọi A11 `/me` để nạp account, roles, `effectivePermissions` và dựng UI.

### 9.2. Tự động refresh token

1. Trước khi gửi request được bảo vệ, kiểm tra `accessTokenExpiresAt` hoặc xử lý một lần khi nhận 401 do phiên hết hạn.
2. Nếu cần gia hạn, gọi A09 với refresh token mới nhất. Không tự gửi refresh song song cho từng request.
3. Thành công: thay cả bộ token và các thời điểm hết hạn, cập nhật trạng thái người dùng/quyền khi cần, rồi tiếp tục request.
4. Refresh nhận `401`: kết thúc phiên và yêu cầu login. Lỗi mạng/5xx là lỗi tạm thời, không được kết luận ngay rằng mật khẩu sai.
5. Không áp dụng cơ chế tự refresh lặp lại lên chính request login/refresh; `403` thông thường là thiếu quyền, không phải tín hiệu refresh vô hạn.

### 9.3. Admin/Owner tạo và sửa quyền staff

1. Mở màn hình Staff, gọi C01.
2. Mở form tạo: gọi C03 lấy danh mục quyền cho phép, nhóm checkbox theo `group`.
3. Submit C04 với ID các checkbox được chọn, hoặc `permissionIds: []`.
4. Mở form sửa quyền của staff có sẵn: gọi C03 và C06, đánh dấu quyền trực tiếp theo ID.
5. Hiển thị `effectivePermissions` ở phần quyền thực tế; không cho rằng bỏ chọn quyền trực tiếp sẽ gỡ cả quyền kế thừa.
6. Lưu C07 với **toàn bộ bộ quyền trực tiếp mong muốn**. Cập nhật danh sách/chi tiết từ response.

### 9.4. Tạo role nghiệp vụ mới và gán cho nhân viên

1. Người có RBAC Manage tạo role bằng D02.
2. Tải E01 để chọn các permission đang hoạt động; chỉ tạo permission mới bằng E02 khi nghiệp vụ thật cần và backend có/chờ triển khai kiểm tra tương ứng.
3. Gọi D04 gán bộ permission cho role.
4. Admin có Account Write gọi B05 gán role cho staff. Nếu vẫn muốn account là nhân viên thì giữ ID role STAFF trong danh sách gửi.
5. Khi mở form gán role, ánh xạ các code từ `account.roles` sang `id` trong D01; khi chỉnh quyền role, ánh xạ `role.permissions` sang `id` trong E01.
6. Form trên cần quyền tải danh mục RBAC, ngoài quyền gán account. Có Account Write không tự đồng nghĩa gọi được D01/E01.
7. Cho người bị thay đổi quyền lấy token mới khi cần; không tự ghi đè token của người đang quản trị bằng token của tài khoản đích.

### 9.5. Khóa, xóa mềm và khôi phục

1. Muốn tạm dừng đăng nhập nhưng giữ account trên danh sách: dùng PATCH status `Locked`.
2. Muốn ngừng sử dụng và ẩn account khỏi danh sách thông thường: xác nhận lý do rồi dùng DELETE soft delete.
3. Muốn phục hồi account đã xóa và đã biết ID: gọi POST restore, không gọi PATCH `Active` trực tiếp lên account đã xóa.
4. Sau restore, đọc kết quả Locked. Mở khóa là thao tác riêng, có xác nhận rõ ràng.
5. Không dựng thùng rác hoàn chỉnh nếu chưa bổ sung nguồn lấy danh sách account đã xóa.

### 9.6. Ngừng sử dụng role/permission

1. Với bản ghi không phải hệ thống, hiển thị nút "Ngừng sử dụng", gọi D05/E04 với `isActive=false`.
2. Tải lại danh sách mặc định; bản ghi không còn xuất hiện. Không chỉ ẩn bằng FE vì như vậy backend vẫn có thể dùng quyền.
3. Khi xem danh mục ngừng sử dụng, gửi `includeInactive=true` rồi lọc tại FE.
4. Kích hoạt lại bằng `isActive=true`; xác nhận với người quản trị vì các liên kết gán cũ vẫn còn.

## 10. Xử Lý Lỗi Và Thay Đổi Quyền

### 10.1. Các dạng lỗi không hoàn toàn giống nhau

Lỗi nghiệp vụ từ handler thường có cấu trúc:

```json
{
  "code": "ProtectedAccountRolesCannotBeChanged",
  "message": "Admin and owner roles cannot be changed through the general role endpoint."
}
```

Lỗi FluentValidation do middleware xử lý:

```json
{
  "title": "Validation failed.",
  "errors": {
    "Password": ["Password must contain at least one uppercase letter."]
  }
}
```

Model binding/JSON không hợp lệ có thể trả ProblemDetails với `title`, `status`, `errors`; lỗi authorization có thể không có JSON body. FE nên có hàm chuẩn hóa lỗi, không mặc định mọi lỗi đều có `code`/`message`. Tên field trong `errors` có thể là tên C# như `Password`, cần ánh xạ sang field form.

| HTTP | FE xử lý |
| --- | --- |
| `200`, `201` | Đọc đúng DTO của endpoint, cập nhật state/cache liên quan. |
| `204` | Thành công, không parse JSON. |
| `400` | Hiển thị lỗi dữ liệu/nghiệp vụ; đọc `code` hoặc `errors` nếu có. |
| `401` | Phân biệt login sai với phiên hết hạn; chỉ refresh ở luồng phù hợp. |
| `403` | Không đủ role/permission hoặc bị chặn theo nghiệp vụ; không liên tục retry. |
| `404` | Không có target phù hợp hoặc URL/ID sai. ID không đúng dạng GUID có thể không khớp route và trả 404 không body. |
| `409` | Xung đột: email/code trùng, role/permission inactive, trạng thái xóa/khôi phục không phù hợp hoặc bản ghi hệ thống được bảo vệ. |
| `429` | Bị giới hạn tần suất; tạm khóa thao tác gửi và thông báo chờ. |
| `500` | Lỗi backend/cấu hình/hạ tầng; không coi là lỗi nhập sai của người dùng. |

### 10.2. Rate limit và OTP

Theo cấu hình code hiện tại, các policy chia bộ đếm theo IP, trong từng policy:

- Login và Google login: `auth-login`, 5 request/phút.
- Register, confirm email, resend OTP: `auth-otp`, 3 request/phút.
- Forgot và reset password: `auth-forgot-password`, 3 request/5 phút.

Các endpoint chung policy có thể dùng chung hạn mức của IP. FE không tự động gửi lại liên tục; thời gian hết hạn OTP lấy từ `otpExpiresAt`, khác với thời gian chờ do rate limit. OTP đăng ký/reset được tạo với hạn 10 phút trong handler hiện tại.

### 10.3. Quyền trong DB và JWT không cập nhật đồng thời

Backend authorization hiện kiểm tra role/permission trong **JWT đã cấp**, không đọc lại trạng thái account và toàn bộ quyền trong DB cho mỗi endpoint.

- Gán role, sửa quyền, deactivate role/permission làm thay đổi dữ liệu tính quyền cho lần đọc/cấp token tiếp theo; không sửa được nội dung JWT cũ.
- `/me` có thể đã trả bộ quyền hiện tại nhưng access token cũ vẫn chứa bộ quyền trước đó. Muốn JWT đồng bộ cần refresh/login thành công.
- Khóa/xóa account ngăn đăng nhập hoặc refresh mới theo kiểm tra account. Soft delete còn thu hồi refresh token đang hoạt động; **không được cam kết mọi access token cũ mất hiệu lực ngay**.
- Logout thu hồi refresh token được gửi; chưa có blacklist access token hoặc API đăng xuất mọi thiết bị.
- FE ẩn nút chỉ cải thiện giao diện, không phải cơ chế bảo mật thay backend. Phải xử lý cả trường hợp request bị từ chối sau khi UI đã hiển thị nút.

## 11. Giới Hạn Cần Biết Trước Khi Tích Hợp

Đây là các điểm quan sát từ code hiện tại, **không được sửa trong tác vụ viết tài liệu này**:

1. **Refresh của tài khoản Google thuần:** `RefreshAccessTokenCommandHandler` dùng `CanSignInWithPassword()`. Account Google mới không có `PasswordHash`, nên refresh bị `401 RefreshTokenInvalid` dù Google login đã cấp token. FE cần xử lý kết thúc phiên và đăng nhập Google lại; backend cần điều chỉnh nếu muốn hỗ trợ refresh đầy đủ cho loại account này.
2. **Username đăng ký:** đang bắt buộc ở request/validator nhưng handler không lưu vào account/profile. Không lấy đó làm bằng chứng đã có module hồ sơ.
3. **Chưa có danh sách account/staff đã xóa:** có restore theo ID nhưng chưa có API để FE tải thùng rác; response chi tiết thông thường cũng không trả audit xóa.
4. **Chưa có CRUD profile, API tạo Admin công khai, API tạo account tổng quát, logout mọi thiết bị hay xóa vật lý role/permission.** Không tự suy ra route chưa tồn tại.
5. **Danh mục role/permission chưa có API GET theo ID riêng.** Khi mở form từ bảng, lấy dữ liệu từ danh sách D01/E01; muốn thấy inactive phải yêu cầu `includeInactive=true`.
6. **Không hardcode ID hoặc giả định quyền mặc định của STAFF/OWNER/ADMIN.** Danh mục và liên kết phụ thuộc DB đã seed/chỉnh như thế nào. `isSystem` chỉ bảo vệ ngừng hoạt động; không tự khóa mọi thay đổi quyền của role hệ thống.
7. **Đổi/reset password chưa thu hồi các phiên khác.** Không hiển thị chức năng bảo mật mà backend chưa thực hiện.
8. **Hạ tầng email/Redis:** khi SMTP bị tắt, implementation hiện ghi OTP qua logging thay vì gửi mail thật. Khi Redis được bật, các luồng dùng OTP, kể cả thu hồi OTP lúc soft delete, phụ thuộc Redis. Lỗi hạ tầng không có nghĩa phải đổi body request.
9. **Tích hợp trình duyệt:** API host hiện chưa đăng ký CORS middleware. FE khác origin cần cấu hình CORS phù hợp ở backend hoặc dùng proxy cùng origin; Postman gọi được không bảo đảm browser đã gọi được.
10. **Endpoint vận hành:** `/health` nằm ở API host, ngoài 37 API Auth; dùng kiểm tra sức khỏe hạ tầng, không phải API quản lý tài khoản.

## 12. Checklist Khi Làm FE

- [ ] Phân biệt màn hình Account của Admin với màn hình Staff của Admin/Owner.
- [ ] Kiểm tra đồng thời role và permission theo bảng quyền; không chỉ kiểm tra tên role.
- [ ] Tách ID người đăng nhập khỏi ID tài khoản đích đang thao tác.
- [ ] Dùng `/me` để lấy thông tin người hiện tại, không gọi API quản trị thay thế.
- [ ] Form tạo staff dùng C03, form gán quyền role dùng E01.
- [ ] Lưu cả access token, refresh token và thời điểm hết hạn mới sau mỗi lần refresh; tránh refresh song song.
- [ ] Gửi đầy đủ bộ ID mong muốn khi PUT gán role/permission; không nhầm là thao tác thêm từng mục.
- [ ] Phân biệt `id`, `permissionId`, `accountId`, `staffId` theo từng DTO.
- [ ] Hiển thị quyền trực tiếp và quyền hiệu lực riêng; không tự gỡ được quyền kế thừa bằng checkbox quyền trực tiếp.
- [ ] Dùng phân trang server cho Account/Staff; reset về trang 1 khi đổi bộ lọc.
- [ ] Restore xong vẫn hiển thị Locked; không tự động mở khóa ngoài ý định người dùng.
- [ ] Dùng inactive để ngừng role/permission, không gọi DELETE không tồn tại.
- [ ] Xử lý response lỗi không đồng nhất, body rỗng và 204.
- [ ] Đối chiếu các giới hạn ở mục 11 trước khi hứa chức năng trên UI.

## 13. Nguồn Đối Chiếu Trong Dự Án

Khi backend thay đổi, cập nhật tài liệu từ controller, request, validator, handler và read model tương ứng; không chỉ dựa vào tên endpoint hoặc annotation Swagger.

- [AuthController.cs](E:/CODECNTT/DU_AN/SystemTourTravel/src/Modules/Auth/SystemTourTravel.Modules.Auth.Presentation/Controllers/AuthController.cs): 12 API xác thực/phiên.
- [AccountManagementController.cs](E:/CODECNTT/DU_AN/SystemTourTravel/src/Modules/Auth/SystemTourTravel.Modules.Auth.Presentation/Controllers/AccountManagementController.cs): 7 API quản lý account.
- [StaffManagementController.cs](E:/CODECNTT/DU_AN/SystemTourTravel/src/Modules/Auth/SystemTourTravel.Modules.Auth.Presentation/Controllers/StaffManagementController.cs): 9 API quản lý staff.
- [RoleManagementController.cs](E:/CODECNTT/DU_AN/SystemTourTravel/src/Modules/Auth/SystemTourTravel.Modules.Auth.Presentation/Controllers/RoleManagementController.cs): 5 API role.
- [PermissionManagementController.cs](E:/CODECNTT/DU_AN/SystemTourTravel/src/Modules/Auth/SystemTourTravel.Modules.Auth.Presentation/Controllers/PermissionManagementController.cs): 4 API permission.
- [StaffPermissionRules.cs](E:/CODECNTT/DU_AN/SystemTourTravel/src/Modules/Auth/SystemTourTravel.Modules.Auth.Application/Features/StaffManagement/StaffPermissionRules.cs): giới hạn quyền gán trực tiếp staff.
- [DependencyInjection.cs](E:/CODECNTT/DU_AN/SystemTourTravel/src/Modules/Auth/SystemTourTravel.Modules.Auth.Infrastructure/DependencyInjection.cs) và [Program.cs](E:/CODECNTT/DU_AN/SystemTourTravel/src/SystemTourTravel.Api/Program.cs): JWT, rate limit, middleware và lỗi HTTP.

