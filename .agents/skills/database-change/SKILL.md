---
name: database-change
description: "Chuẩn bị và kiểm chứng thay đổi SQL Server, EF Core mapping, constraint, index hoặc seed trong SystemTourTravel. Dùng khi hợp đồng lưu trữ thay đổi; không tự áp dụng script lên database dùng chung."
---

# Database change

Đọc [AGENTS.md](../../../AGENTS.md), phần database trong [PLANS.md](../../../PLANS.md), script và mapping thực tế bị ảnh hưởng.
Repository đang có SQL scripts đánh số trong `database/scripts`; chưa giả định EF migrations là luồng triển khai đang dùng dù tài liệu kiến trúc có nhắc đến.

## Xác định quyền sở hữu và tác động

- Auth sở hữu `dbo.Users` và các bảng access control/session; User sở hữu CustomerProfiles và Passengers.
- FK sang bảng module khác không cho phép User map lại hoặc sửa aggregate Auth.
- Đối chiếu SQL và EF/Dapper: kiểu dữ liệu, nullability, độ dài, unicode, default, PK/FK, unique/filter, concurrency và tên cột.
- `003_User.sql` là schema nền; không sửa nó như cách nâng cấp database đã chạy.
- CustomerProfiles dùng UserId làm PK/FK, unique filtered index IdentityNumber khác NULL. Passengers có soft delete và index `(UserId, IsDeleted)`.
- Hai bảng có constraint giới tính/ngày sinh; không tự thêm nhãn enum hoặc ràng buộc duy nhất cho Passengers chỉ vì profile có.
- Mốc script cao nhất lúc setup là 022; kiểm tra danh sách thực tế để lấy số kế tiếp, không lấp số trống theo suy đoán.

## Chuẩn bị thay đổi

- Nếu schema hiện hữu đã đủ, chỉ mapping/query tương ứng; không tạo migration rỗng hoặc tự thêm audit/concurrency column.
- Nếu cần schema mới, thêm script tiến tới với tên mô tả, dependency và đích database rõ ràng.
- Giữ convention dbo, UTC và tên cột hiện hữu. Không đổi `Update_At` thành tên mới nếu chưa có thay đổi schema tương ứng.
- Kiểm tra dữ liệu cũ trước UNIQUE/NOT NULL/FK: phát hiện trùng, NULL, orphan; không xóa dữ liệu để constraint chạy được.
- Với thay đổi bắt buộc backfill, nêu thứ tự expand/backfill/enforce, giá trị có nghĩa nghiệp vụ, batch/lock và tương thích ứng dụng cũ.
- Script nâng cấp nên chạy lại an toàn khi phù hợp; không chỉ kiểm tra tồn tại rồi bỏ qua đối tượng sai định nghĩa.
- Dùng transaction và xử lý lỗi theo thao tác thực tế; hiểu rằng GO là batch separator của client, không phải SQL mà EF/Dapper tự xử lý.
- Giữ một luồng triển khai schema. Nếu chuyển sang EF migrations, cần kế hoạch baseline; không để SQL scripts và migrations cùng tự tạo bảng.
- Seed role/permission theo code ổn định, tránh bản ghi trùng; không thêm credential hoặc mật khẩu thật.
- Ghi phương án phục hồi phù hợp. Nếu rollback làm mất dữ liệu, mô tả restore backup/forward fix thay vì hứa rollback an toàn.

## Kiểm chứng và áp dụng

Chuẩn bị script, mapping, kiểm tra và trình bày tác động trước khi đề nghị áp dụng nơi cần quyền bổ sung.
Việc viết script không phải quyền chạy lên production/database dùng chung. Nếu người dùng đã cho phép đích và thao tác cụ thể, thực hiện trong phạm vi đó mà không hỏi lại.

Trên SQL Server test dùng riêng, kiểm tra nâng cấp từ schema cũ có dữ liệu, chạy lại nếu script cam kết idempotent,
FK/unique/filter, trường hợp NULL/trùng, soft delete, mapping và concurrency nếu bị thay đổi.
SQLite không thay thế kiểm chứng đặc tính SQL Server.
Không dùng EnsureDeleted, reset database hoặc chạy lại toàn bộ script nền lên database chưa xác định.

Bàn giao script và thứ tự chạy, thay đổi mapping, tác động dữ liệu/lock, phương án recovery,
lệnh/kết quả kiểm chứng và trạng thái đã áp dụng hay mới chuẩn bị. Không in connection string/secret.
