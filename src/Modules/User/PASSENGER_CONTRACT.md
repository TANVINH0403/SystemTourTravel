# Contract quản lý hành khách

Ngày chốt: 2026-10-07. Tài liệu mô tả contract M3 đã được triển khai; build/test M3 chờ người dùng thực hiện.

## Phạm vi và quyền sở hữu

- Chỉ principal có role `CUSTOMER` được dùng API tự phục vụ.
- `UserId` luôn lấy từ `ClaimTypes.NameIdentifier` qua `ICurrentUserContext`; client không được gửi `UserId`.
- Mọi thao tác theo ID lọc đồng thời `PassengerId`, `UserId` và `IsDeleted = 0`.
- Không thay đổi schema; mapping bám theo `database/scripts/003_User.sql`.
- Query dùng Dapper và luôn lọc soft delete. Command dùng EF Core và domain behavior.

## API

| Method/route | Kết quả |
| --- | --- |
| GET `/api/v1/users/me/passengers?page=1&pageSize=20` | `200` với danh sách phân trang; `pageSize` từ 1 đến 100. |
| GET `/api/v1/users/me/passengers/{passengerId}` | `200`; `404 PassengerNotFound` nếu không tồn tại, đã xóa hoặc thuộc account khác. |
| POST `/api/v1/users/me/passengers` | `201` và `Location` trỏ tới endpoint chi tiết. |
| PUT `/api/v1/users/me/passengers/{passengerId}` | `200`; thay thế toàn bộ trường có thể sửa; `404` nếu không truy cập được bản ghi hoạt động. |
| DELETE `/api/v1/users/me/passengers/{passengerId}` | `204` khi soft delete; lần xóa lặp lại trả `404`. |

Tất cả endpoint trả `401` khi thiếu principal hợp lệ và `403` khi principal không có role `CUSTOMER`.

## DTO và validation

| Trường | Kiểu JSON | Quy tắc |
| --- | --- | --- |
| `fullName` | string | Bắt buộc, trim, tối đa 150 ký tự. |
| `dateOfBirth` | string/null | ISO date `YYYY-MM-DD`, không vượt ngày UTC hiện tại. |
| `gender` | number/null | Chỉ `0`, `1`, `2` hoặc `null`; chưa gán nhãn nghiệp vụ. |
| `identityNumber` | string/null | Trim, tối đa 30 ký tự ASCII; không có unique constraint cho Passenger. |
| `phoneNumber` | string/null | Trim, tối đa 15 ký tự ASCII; schema hiện tại không áp đặt định dạng số điện thoại. |
| `relationship` | string/null | Trim, tối đa 50 ký tự. |

Response không trả `UserId`, `IsDeleted` hoặc `DeletedAt`. Response chi tiết của chính chủ có thể chứa số giấy tờ và số điện thoại; không ghi payload này vào log.

## Phân trang, thời gian và soft delete

- Danh sách sắp theo `Created_At DESC, Id DESC`; response gồm `page`, `pageSize`, `totalCount`, `items`.
- `Created_At`, `Update_At`, `Deleted_At` được xử lý theo UTC và độ chính xác giây của `DATETIME2(0)`.
- Cập nhật đặt `Update_At`. Soft delete đặt `IsDeleted = 1`, `Update_At` và `Deleted_At` cùng thời điểm.
- Không dùng global query filter làm lớp bảo vệ duy nhất; Dapper và EF write đều lọc owner/bản ghi hoạt động tường minh.
- Schema không có concurrency column; cập nhật đồng thời dùng last-write-wins. Hai DELETE đã cùng nạp bản ghi hoạt động có thể cùng thành công, còn DELETE lặp tuần tự trả `404`.

## Giới hạn kiểm chứng

Test đã được viết cho invariant domain, validator, handler, ownership, EF mapping/write, soft delete, controller discovery và yêu cầu xác thực. Chưa chạy build/test M3 theo yêu cầu người dùng; SQL Server thật chưa được kiểm chứng.
