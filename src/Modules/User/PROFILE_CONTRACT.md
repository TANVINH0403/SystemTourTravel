# Contract profile tự phục vụ

Ngày chốt: 2026-10-07. Tài liệu này mô tả contract đã được triển khai trong M2. Việc build và chạy test M2 đang chờ người dùng thực hiện theo yêu cầu.

## Phạm vi

- Profile tự phục vụ chỉ dành cho principal có role `CUSTOMER`.
- Account ID luôn lấy từ `ClaimTypes.NameIdentifier` qua `ICurrentUserContext`; route, query và body không nhận `UserId`.
- User sở hữu `dbo.CustomerProfiles`; Auth tiếp tục sở hữu account, email đăng nhập, mật khẩu, token, role, permission và trạng thái account.
- Không thay đổi schema. Mapping bám theo `database/scripts/003_User.sql`.
- GET dùng Dapper qua read service; PUT dùng EF Core qua write service.

## API

| Method/route | Kết quả |
| --- | --- |
| GET `/api/v1/users/me/profile` | `200` với `CustomerProfileResponse`; `404 ProfileNotFound` khi chưa có profile. |
| PUT `/api/v1/users/me/profile` | Upsert toàn phần: `201` và `Location` trỏ đến GET khi tạo; `200` khi cập nhật. |

Cả hai endpoint trả `401` khi chưa xác thực và `403` khi principal không có role `CUSTOMER`. GET không tạo profile và không ghi dữ liệu.

## DTO và validation

PUT thay thế toàn bộ các trường được phép sửa. Trường tùy chọn bị bỏ qua, gửi `null` hoặc chỉ có whitespace sẽ được lưu thành `null`.

| Trường | Kiểu JSON | Quy tắc |
| --- | --- | --- |
| `fullName` | string | Bắt buộc, trim, tối đa 150 ký tự. |
| `dateOfBirth` | string/null | ISO date `YYYY-MM-DD`, không vượt ngày UTC hiện tại. |
| `avatarUrl` | string/null | Tối đa 500 ký tự, URL HTTPS tuyệt đối; backend không tải URL. |
| `gender` | number/null | Chỉ nhận `0`, `1`, `2` hoặc `null`; chưa gán nhãn nghiệp vụ cho từng giá trị. |
| `address` | string/null | Trim, tối đa 255 ký tự. |
| `identityNumber` | string/null | Trim, tối đa 30 ký tự ASCII, giữ nguyên hoa/thường; cách xác định trùng theo collation của SQL Server. |

Request từ chối trường JSON ngoài whitelist. DTO không nhận hoặc trả password, email đăng nhập, role, permission hay trạng thái account. Số giấy tờ chỉ được trả cho chính chủ; không ghi request hoặc số giấy tờ vào log.

## Lỗi và ghi đồng thời

- `400`: JSON, model hoặc validation không hợp lệ.
- `401`: thiếu principal hợp lệ.
- `403`: principal hợp lệ nhưng không có role `CUSTOMER`.
- `404 ProfileNotFound`: GET khi chưa có profile.
- `409 IdentityNumberAlreadyExists`: unique index của `IdentityNumber` bị vi phạm.
- Business failure dùng `Result/Error`; controller không trả exception SQL.
- Hai PUT cùng tạo một `UserId` được xử lý thành upsert. Sau khi request kia tạo thành công, request hiện tại nạp lại bản ghi và cập nhật; chiến lược hiện tại là last-write-wins vì schema không có concurrency column.

## Kiểm chứng đã chuẩn bị

Test M2 đã được viết cho invariant domain, validator, handler dùng account hiện tại, profile không tồn tại, identity conflict, EF Core create/update, metadata mapping, endpoint yêu cầu xác thực và role `CUSTOMER`. Chưa chạy restore/build/test theo yêu cầu của người dùng; các test này chưa được xem là bằng chứng pass.

SQL Server thật chưa được kiểm chứng trong M2. Test SQLite không chứng minh FK, check constraint, filtered unique index hoặc phân loại exception của SQL Server hoạt động tại runtime.
