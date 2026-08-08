# Quy Trình Phát Triển Cho AI Trong SystemTourTravel

## Mục Đích

Tài liệu này hướng dẫn AI/Codex làm việc trong repository trước, trong và sau khi tạo code. Mục tiêu là bảo vệ kiến trúc Modular Monolith, giữ thay đổi nhỏ, dễ review, nhất quán và tránh tạo quá nhiều file không cần thiết.

## Quy Trình Mặc Định

1. Hiểu yêu cầu.
2. Kiểm tra cấu trúc repository.
3. Xác định module, feature/use case và layer bị ảnh hưởng.
4. Đọc code hiện có gần khu vực cần sửa.
5. Xác định thay đổi là command, query, controller, domain, infrastructure hay tài liệu.
6. Thực hiện thay đổi nhỏ nhất nhưng đầy đủ.
7. Kiểm tra build/test khi phù hợp.
8. Tóm tắt file đã thay đổi và kết quả kiểm tra.

## Trước Khi Tạo Code

AI/Codex phải trả lời các câu hỏi:

- Module nào sở hữu behavior này?
- Đây là thao tác đọc, ghi hay cả hai?
- Thay đổi thuộc Domain, Application/Features, Infrastructure, Presentation, API host, SharedKernel hay BuildingBlocks?
- Pattern hiện có đã giải quyết việc này chưa?
- Có thật sự cần abstraction mới không?
- Ranh giới module có được giữ nguyên không?
- Cần validation gì?
- Cần logging gì?
- Truy cập database bằng EF Core hay Dapper?
- Layer hoặc use case này đã có test chưa?

Nếu chưa rõ, phải đọc thêm code. Chỉ hỏi người dùng khi quyết định ảnh hưởng tới nghiệp vụ hoặc không thể suy luận từ repository.

## Quy Trình Làm Feature Ghi

1. Thêm hoặc cập nhật domain model nếu có invariant nghiệp vụ thật sự.
2. Thêm feature theo `Application/Features/<UseCase>`.
3. Trong feature, thêm command, handler, validator và response/result model.
4. Dùng EF Core theo pattern Infrastructure của module.
5. Thêm hoặc cập nhật EF Core mapping và migration chỉ khi schema thay đổi.
6. Thêm controller endpoint gửi command qua MediatR.
7. Thêm logging ở điểm có giá trị vận hành.
8. Thêm hoặc cập nhật test nếu có test project.

## Quy Trình Làm Feature Đọc

1. Thêm feature theo `Application/Features/<UseCase>`.
2. Trong feature, thêm query, handler và DTO/read model.
3. Dùng Dapper cho read path.
4. Viết SQL rõ ràng và parameterized.
5. Thêm phân trang, lọc, sắp xếp khi list có thể tăng lớn.
6. Thêm controller endpoint gửi query qua MediatR.
7. Thêm response type rõ ràng cho Swagger khi cần.
8. Thêm hoặc cập nhật test nếu có test project.

## Quy Trình Thay Đổi Domain

1. Xác định aggregate, entity hoặc value object sở hữu behavior.
2. Thêm method nghiệp vụ bảo vệ invariant.
3. Không đưa persistence hoặc HTTP concern vào Domain.
4. Chỉ phát domain event khi process khác cần phản ứng.
5. Cập nhật feature handler để gọi domain behavior thay vì set state trực tiếp.

## Quy Trình Thay Đổi Infrastructure

1. Giữ implementation trong module nếu chưa thật sự dùng chung.
2. Đăng ký service theo pattern dependency injection của module.
3. Không để EF mapping hoặc Dapper SQL trong controller.
4. Không để type Infrastructure rò rỉ vào feature contract.

## Quy Trình Giữ Code Gọn

Khi thêm use case mới:

1. Mặc định tạo một folder `Application/Features/<UseCase>`.
2. Nếu use case nhỏ, gom command/query, handler, validator và response vào một file `<UseCase>.cs`.
3. Nếu file vượt quá mức dễ đọc, tách validator/response/handler ra file riêng trong cùng folder use case.
4. Không tạo abstraction trước khi có nhu cầu thật.
5. Không tạo repository nếu DbContext hoặc Dapper query đã đủ rõ.
6. Không đưa code dùng riêng của một feature vào shared folder.
7. Không tạo domain object cho CRUD đơn giản nếu không có rule nghiệp vụ.

## Quy Trình Thay Đổi Controller

1. Giữ controller action mỏng.
2. Nhận HTTP request model.
3. Map sang command hoặc query.
4. Gửi qua MediatR.
5. Trả status code phù hợp.
6. Không thêm business rule vào controller.

## Task Chỉ Làm Tài Liệu

Khi người dùng chỉ yêu cầu tài liệu:

- Không sửa source code.
- Không sửa project file nếu chưa được yêu cầu.
- Đặt tài liệu đúng folder được yêu cầu.
- Giữ nội dung tài liệu nhất quán với kiến trúc và layout hiện tại.
- Ghi rõ assumption nếu có.

## Luồng Quyết Định EF Core Và Dapper

Dùng EF Core khi:

- Operation thay đổi trạng thái.
- Aggregate cần enforce invariant.
- Cần transaction.
- Domain event có thể phát sinh từ entity đã thay đổi.

Dùng Dapper khi:

- Operation chỉ đọc.
- Response là projection hoặc report.
- Query rõ ràng hơn khi viết SQL trực tiếp.
- Không cần domain behavior.

Không trộn EF Core và Dapper trong cùng handler nếu không có lý do rõ ràng.

## Quy Trình Validation

1. Validate input bằng FluentValidation.
2. Enforce invariant trong domain entity/value object.
3. Dùng database constraint cho toàn vẹn dữ liệu cấp persistence.
4. Trả application error nhất quán.
5. Không duplicate business rule phức tạp giữa validator và domain method.

## Quy Trình Logging

1. Dùng structured logging.
2. Log failure và business transition quan trọng.
3. Không log dữ liệu nhạy cảm.
4. Không log quá nhiều cho nhánh thành công bình thường.
5. Để global middleware log unhandled exception.

## Quy Trình Test

Khi có test:

- Thêm unit test cho domain behavior.
- Thêm handler test cho application use case.
- Thêm integration test cho persistence/controller nếu dự án đã có hạ tầng.
- Test validation rule cho input quan trọng.

Khi chưa có test:

- Giữ code đơn giản và có thể build.
- Nêu rõ test tự động chưa có hoặc chưa chạy.
- Không tạo test framework lớn nếu chưa được yêu cầu.

## Build Và Kiểm Tra

Sau khi sửa code, ưu tiên:

```text
dotnet restore
dotnet build
dotnet test
```

Với task chỉ làm tài liệu, kiểm tra file yêu cầu đã tồn tại và có section cần thiết.

## Quy Tắc An Toàn Cho AI/Codex

AI/Codex phải:

- Không bao giờ sửa `bin` hoặc `obj`.
- Không sửa frontend nếu chưa được yêu cầu.
- Không refactor code không liên quan.
- Không move module hoặc đổi tên public contract nếu chưa được yêu cầu rõ ràng.
- Không tạo Minimal API.
- Không bypass MediatR từ controller.
- Không đặt business logic trong controller.
- Không dùng EF Core cho query DTO theo mặc định.
- Không dùng Dapper cho aggregate write theo mặc định.
- Không đặt rule riêng của module vào SharedKernel.
- Không thêm secret vào file cấu hình.
- Không tạo nhiều file/layer chỉ để đúng hình thức nếu use case nhỏ.

## Báo Cáo Khi Hoàn Thành

Khi kết thúc task, AI/Codex nên báo:

- File đã tạo hoặc sửa.
- Nội dung đã thực hiện.
- Lệnh kiểm tra đã chạy.
- Assumption hoặc rủi ro còn lại.
