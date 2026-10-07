---
name: code-review
description: "Review diff hoặc thay đổi backend/database của SystemTourTravel để tìm lỗi hành vi, bảo mật, toàn vẹn dữ liệu và hồi quy Auth–User. Dùng khi yêu cầu review hoặc kiểm tra trước bàn giao; không tự sửa code trong một yêu cầu chỉ review."
---

# Code review

Đọc [AGENTS.md](../../../AGENTS.md); dùng [PLANS.md](../../../PLANS.md) để hiểu acceptance criteria của feature.
Xác định diff/base được yêu cầu, đọc code gọi và được gọi khi cần kiểm chứng ảnh hưởng.
Nếu không có base được chỉ định, review staged và unstaged cùng các file mới liên quan; ghi rõ phạm vi.

## Ưu tiên phát hiện lỗi có thể hành động

- Auth–User: User có truy cập implementation/DbContext/entity nội bộ Auth hoặc đổi contract đăng nhập ngoài phạm vi không?
- Authorization: endpoint có policy phù hợp không; read/update/delete theo ID có ràng buộc owner không; UserId có bị lấy từ client không?
- Mass assignment và dữ liệu cá nhân: profile DTO có cho đổi role/status/password không; response/log có lộ secret hoặc số giấy tờ không?
- Persistence: EF mapping có khớp SQL type/null/length/name không; Dapper có parameterize, giới hạn list và lọc soft delete/owner không?
- Nhất quán: constraint có bảo vệ concurrency không; read-before-write có tạo race không; lỗi unique/concurrency có được trả đúng contract không?
- Integration: host có reference/register module, scan MediatR/validators và khám phá controller không; pipeline có đăng ký trùng không?
- API: validation, Result/Error, HTTP status, CancellationToken và hành vi missing profile có nhất quán không?
- Regression: account không có profile, account bị khóa/xóa, luồng register/login/refresh và permission hiện hữu có bị ảnh hưởng không?
- Schema change: thứ tự script, dữ liệu cũ, FK, index, quyền sở hữu bảng và kế hoạch recovery có đủ không?

Không biến lựa chọn style hay sở thích kiến trúc thành bug nếu không chứng minh ảnh hưởng.
Phân biệt lỗi có sẵn và lỗi do diff; ghi vấn đề có sẵn riêng nếu nó thực sự ảnh hưởng công việc.
Với tài liệu, kiểm tra tính đúng của đường dẫn, lệnh, trạng thái triển khai và các giả định.

## Bằng chứng và kết quả

Với mỗi finding, nêu mức độ, file/dòng nhỏ nhất, tình huống kích hoạt, hậu quả và hướng sửa ngắn:
P0 gây sự cố nghiêm trọng tức thời; P1 cần xử lý sớm; P2 lỗi nên sửa; P3 tác động thấp.
Chỉ gắn mức độ khi có bằng chứng; ghi giả định nếu cần. Sắp xếp theo mức độ.

Chạy kiểm tra có mục tiêu khi cần; phân biệt test đã chạy với đề xuất test.
Trả findings trước, sau đó khoảng trống kiểm chứng. Nếu không có finding, nói rõ không tìm thấy lỗi trong phạm vi đã review và giới hạn còn lại.
Yêu cầu chỉ review không tự cho phép sửa file, chạy migration hoặc commit.
