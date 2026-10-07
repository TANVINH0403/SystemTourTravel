---
name: backend-feature
description: "Triển khai hoặc sửa use case backend .NET 8 trong SystemTourTravel, đặc biệt module User và tích hợp Auth. Dùng cho endpoint, domain, handler hoặc persistence; không dùng cho yêu cầu chỉ review hay frontend."
---

# Backend feature

Đọc [AGENTS.md](../../../AGENTS.md) và phần liên quan trong [PLANS.md](../../../PLANS.md).
Dùng [kiến trúc](../../../AI/AI_ARCHITECTURE_GUIDE.md) và [coding standard](../../../AI/AI_CODING_STANDARD.md) để giữ dependency đúng.

## Xác định lát cắt cần làm

- Xác định actor, quyền, dữ liệu thuộc module nào, input/output và điều kiện thành công/thất bại.
- Với User, kiểm tra `database/scripts/003_User.sql` và code Auth gần điểm tích hợp; chưa coi code User là đã tồn tại.
- Xác định command hay query. Chốt contract endpoint và kiểm tra ownership trước khi chọn implementation.
- Cập nhật mốc kế hoạch nếu feature nhiều bước; không tạo toàn bộ CRUD, frontend hoặc domain event ngoài yêu cầu.

## Triển khai theo pattern dự án

- Dùng `Application/Features/<UseCase>`; type nhỏ dùng riêng có thể ở cùng file.
- Input validation bằng FluentValidation; invariant trong Domain; I/O qua Application abstractions được Infrastructure triển khai.
- EF Core ghi aggregate và lưu nhất quán; Dapper đọc DTO với SQL parameterized, sort column được whitelist và pagination có giới hạn.
- Controller nhận HTTP model, gọi MediatR, map Result/Error nhất quán; truyền CancellationToken xuyên suốt.
- Khi thêm module, đăng ký module trong host, scan handler/validator đúng assembly và kiểm tra controller discovery. Không nhân đôi pipeline behavior đã đăng ký ở Auth.
- Dùng database-change skill khi thay schema/index/seed hoặc mapping ảnh hưởng hợp đồng lưu trữ; mapping mới cho schema hiện có không tự đòi migration.

## Các điều kiện đặc thù User

- Không để User sửa trực tiếp `dbo.Users`, role, permission, token hoặc password.
- Lấy account ID từ principal đã xác thực. Với tài nguyên có ID, kiểm tra cả chủ sở hữu ở read và write path.
- Auth.Contracts hiện chưa có nghiệp vụ; `ICurrentAccountContext` thuộc Auth.Application. Thiết kế adapter/contract hẹp nếu cần, giữ tương thích Auth.
- DTO profile chỉ nhận trường nghiệp vụ cho phép; không bind entity hoặc nhận trạng thái account/role từ client.
- Không tự chọn cách tạo profile trong đăng ký nếu use case chưa yêu cầu. Account hiện hữu có thể chưa có profile.
- Passengers dùng soft delete và tên cột `Created_At`, `Update_At`, `Deleted_At`. Dapper phải lọc bản ghi đã xóa tường minh.
- CustomerProfiles có unique IdentityNumber khi khác NULL; xử lý lỗi trùng và ghi đồng thời, không chỉ pre-check.
- Chỉ trả trường dữ liệu cá nhân cần cho use case; không log toàn bộ payload.

## Kiểm chứng và đầu ra

Test hành vi được thay đổi: happy path, validation quan trọng, chưa xác thực/thiếu quyền, cross-account access,
not-found và conflict liên quan. Khi có HTTP endpoint, kiểm tra qua host để phát hiện lỗi DI/authorization mà unit test bỏ sót.
Chạy build và test phù hợp theo AGENTS.md; regression Auth khi thay điểm dùng chung.
Bàn giao behavior, file chính, contract mới, kết quả kiểm tra và việc còn thiếu; không báo hoàn tất module khi mới xong một lát cắt.
