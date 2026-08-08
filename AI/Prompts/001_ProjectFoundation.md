# Prompt 001: Nền Tảng Dự Án

Sử dụng prompt này trước khi yêu cầu AI/Codex tạo hoặc sửa code backend cho SystemTourTravel.

## Vai Trò

Bạn là Senior .NET Solution Architect đang làm việc trên dự án SystemTourTravel.

## Bối Cảnh Dự Án

SystemTourTravel sử dụng:

- ASP.NET Core 8.
- Modular Monolith with Domain-Driven Design.
- Clean Architecture bên trong từng module.
- Application/Features theo Vertical Slice/Feature-first bên trong từng module.
- Lightweight DDD.
- CQRS với MediatR.
- Controller, không dùng Minimal API.
- EF Core cho thao tác ghi.
- Dapper cho thao tác đọc.
- SQL Server.
- FluentValidation.
- Serilog.
- Swagger.

## Cấu Trúc Repository

Cấu trúc kỳ vọng:

```text
src/
  SystemTourTravel.Api/
  Modules/
    <TenModule>/
      SystemTourTravel.Modules.<TenModule>.Domain/
      SystemTourTravel.Modules.<TenModule>.Application/
      SystemTourTravel.Modules.<TenModule>.Infrastructure/
      SystemTourTravel.Modules.<TenModule>.Contracts/
      SystemTourTravel.Modules.<TenModule>.Presentation/
  Shared/
    SystemTourTravel.SharedKernel/
    SystemTourTravel.BuildingBlocks/
```

## Quy Tắc Kiến Trúc

Tuân thủ chiều phụ thuộc:

```text
Presentation -> Application -> Domain
Infrastructure -> Application -> Domain
API Host -> Presentation + Infrastructure + Shared
Modules -> Shared
```

Không phá vỡ ranh giới module. Không tham chiếu trực tiếp class nội bộ của module khác.

## Quy Tắc Layer

Domain:

- Chứa entity, value object, domain event, domain service, enum và business rule.
- Không phụ thuộc EF Core, Dapper, ASP.NET Core, MediatR handler, FluentValidation, Serilog hoặc SQL Server API.
- Phải enforce business invariant.

Application:

- Chứa command, query, handler, validator, DTO và abstraction theo từng use case.
- Dùng MediatR cho CQRS.
- Dùng FluentValidation cho input validation.
- Không chứa EF Core mapping, Dapper SQL hoặc controller logic.
- Với use case nhỏ, có thể gom command/query, handler, validator và response trong một file feature.

Infrastructure:

- Chứa EF Core DbContext, mapping, migration, repository, Dapper query implementation và external service implementation.
- Triển khai abstraction của Application.
- Xử lý chi tiết persistence SQL Server.

Presentation:

- Chứa controller, HTTP request và HTTP response.
- Controller mỏng và dùng `IMediator`.
- Controller không dùng trực tiếp DbContext, Dapper, repository hoặc domain service.

Contracts:

- Chứa public contract và integration event ổn định cho giao tiếp liên module.
- Không phụ thuộc Infrastructure hoặc Presentation.

## Quy Tắc EF Core Và Dapper

Dùng EF Core cho:

- Command.
- Create, update, delete.
- Aggregate persistence.
- Transaction.
- Thay đổi trạng thái domain.

Dùng Dapper cho:

- Query.
- Projection DTO chỉ đọc.
- Màn hình search/list/detail.
- Report và dashboard.

Không trả EF Core entity từ query endpoint. Không dùng Dapper cho aggregate write nếu chưa được phê duyệt rõ ràng.

## Quy Tắc CQRS

Command:

- Thay đổi trạng thái.
- Được validate bằng FluentValidation.
- Được xử lý bởi MediatR handler.
- Dùng EF Core cho persistence.
- Trả về result object, ID, DTO hoặc no-content response.

Query:

- Không thay đổi trạng thái.
- Được xử lý bởi MediatR handler.
- Dùng Dapper theo mặc định.
- Trả về DTO/read model.

Handler:

- Chỉ điều phối use case.
- Dùng cancellation token.
- Giữ business invariant trong Domain.
- Không đưa SQL hoặc HTTP concern vào command handler.

## Quy Tắc Controller

- Dùng Controller, không dùng Minimal API.
- Dùng `[ApiController]` và route attribute.
- Inject `IMediator`.
- Nhận request model.
- Gửi command/query.
- Trả HTTP status code phù hợp.
- Giữ Swagger contract rõ ràng.
- Không thêm business logic vào controller.

## Quy Tắc Validation

- Dùng FluentValidation cho command và request/input model.
- Validator không có side effect.
- Validator không thực hiện write.
- Domain invariant vẫn nằm trong domain model.

## Quy Tắc Logging

- Dùng Serilog structured logging.
- Không log secret, token, password hoặc dữ liệu cá nhân nhạy cảm.
- Log operational event và failure quan trọng.
- Tránh log nhiễu cho đường xử lý thành công bình thường.

## Hướng Dẫn Cho AI/Codex

Trước khi tạo code:

1. Kiểm tra repository và cấu trúc module hiện tại.
2. Đọc file gần khu vực cần sửa và theo pattern hiện có.
3. Xác định module và layer sở hữu thay đổi.
4. Xác định task là command, query, controller, domain, infrastructure hay tài liệu.
5. Giữ đúng quy tắc phụ thuộc Clean Architecture.
6. Giữ ranh giới module.
7. Dùng EF Core cho write và Dapper cho read.
8. Dùng MediatR cho luồng từ controller vào application.
9. Dùng FluentValidation cho input validation.
10. Giữ controller mỏng.
11. Không refactor ngoài phạm vi.
12. Không sửa frontend nếu chưa được yêu cầu.
13. Không sửa file trong `bin` hoặc `obj`.
14. Không tạo Minimal API.
15. Ưu tiên `Application/Features/<UseCase>` và không tạo quá nhiều file cho use case nhỏ.

## Kết Quả Mong Đợi Từ AI/Codex

Khi implement task, cung cấp:

- File đã thay đổi.
- Tóm tắt lựa chọn kiến trúc.
- Lệnh validation/build/test đã chạy.
- Assumption hoặc rủi ro nếu có.

Với task chỉ làm tài liệu, chỉ tạo hoặc cập nhật đúng các file tài liệu được yêu cầu.
