# Tiêu Chuẩn Viết Code Cho AI Trong SystemTourTravel

## Mục Đích

Tài liệu này quy định cách AI/Codex viết code cho SystemTourTravel. Dự án sử dụng ASP.NET Core 8, Modular Monolith with Domain-Driven Design, Clean Architecture trong từng module, Application/Features theo Vertical Slice/Feature-first, CQRS với MediatR, EF Core cho ghi, Dapper cho đọc, SQL Server, FluentValidation, Serilog, Swagger và Controller.

## Quy Tắc C# Chung

- Đặt tên rõ ràng, phản ánh đúng ý nghĩa nghiệp vụ.
- Ưu tiên code đơn giản hơn abstraction phức tạp.
- Mỗi file nên tập trung vào một type chính.
- Dùng async API cho I/O.
- Truyền `CancellationToken` cho database, MediatR và external call.
- Ưu tiên constructor injection.
- Không dùng service locator.
- Không dùng static mutable state.
- Tôn trọng nullable reference type nếu dự án bật.
- Không tạo global state hoặc coupling ẩn giữa các module.

## Namespace Và Folder

Namespace phải khớp module và layer:

```text
SystemTourTravel.Modules.<TenModule>.Domain
SystemTourTravel.Modules.<TenModule>.Application
SystemTourTravel.Modules.<TenModule>.Application.Features
SystemTourTravel.Modules.<TenModule>.Infrastructure
SystemTourTravel.Modules.<TenModule>.Contracts
SystemTourTravel.Modules.<TenModule>.Presentation
```

Mỗi layer chính của module là một class library riêng:

```text
SystemTourTravel.Modules.<TenModule>.Domain
SystemTourTravel.Modules.<TenModule>.Application
SystemTourTravel.Modules.<TenModule>.Infrastructure
SystemTourTravel.Modules.<TenModule>.Contracts
SystemTourTravel.Modules.<TenModule>.Presentation
```

Quy ước folder:

- `Application/Features/<UseCase>` cho command/query, handler, validator và DTO của một use case.
- `Application/Abstractions` cho interface mà Infrastructure triển khai.
- `Domain` cho business rule thật sự.
- `Infrastructure` cho EF Core, Dapper, SQL Server và integration.
- `Contracts` cho public contract và integration event được module khác dùng.
- `Presentation` cho controller và HTTP model.
- `Requests` cho HTTP request model.
- `Configurations` cho EF Core entity configuration.
- `Repositories` chỉ dùng khi abstraction thật sự có giá trị cho aggregate persistence.

Không tạo cây folder `Commands/Queries/Handlers/Validators/DTOs` cho mọi module nếu làm code bị phân tán. Ưu tiên feature-first để sửa một use case trong một nơi.

## Quy Tắc Phụ Thuộc

Chiều phụ thuộc bắt buộc:

```text
Presentation -> Application -> Domain
Infrastructure -> Application -> Domain
API Host -> Presentation + Infrastructure
```

Không tham chiếu Infrastructure từ Domain hoặc Application, trừ điểm composition/registration phù hợp.

Không để Presentation tham chiếu Infrastructure. API host là composition root, được phép tham chiếu Infrastructure để đăng ký module.

Không tham chiếu class nội bộ của module khác. Nếu cần dữ liệu hoặc hành động từ module khác, dùng public contract hoặc integration pattern rõ ràng.

## Code Domain

Domain phải độc lập persistence.

Được phép:

- Entity.
- Value object.
- Domain event.
- Domain service.
- Business rule.
- Enum có ý nghĩa nghiệp vụ.

Không được phép:

- EF Core attribute hoặc DbContext.
- Dapper.
- ASP.NET Core attribute.
- MediatR handler.
- FluentValidation validator.
- Serilog logging.
- HTTP status code.

Domain invariant không được chỉ dựa vào validator. Constructor và method nghiệp vụ phải bảo vệ trạng thái không hợp lệ.

## Code Features

Application/Features định nghĩa use case và contract theo Vertical Slice.

Quy tắc:

- Command thay đổi trạng thái.
- Query chỉ đọc trạng thái.
- Handler điều phối, kiểm tra điều kiện, gọi domain behavior và lưu dữ liệu qua abstraction hoặc infrastructure pattern của module.
- Trả về DTO hoặc result object, không trả về EF entity.
- Business decision là invariant phải đặt trong Domain.
- EF mapping không nằm trong feature.
- SQL cho Dapper read có thể nằm trong query handler nếu query nhỏ và chỉ dùng một nơi; nếu SQL dài hoặc dùng lại nhiều, tách sang query service trong Infrastructure.
- Không inject `IHttpContextAccessor` nếu chưa có abstraction hiện có cho current user/request context.

## CQRS Và MediatR

Tên command:

```text
CreateTourCommand
UpdateBookingStatusCommand
CancelReservationCommand
```

Tên query:

```text
GetTourByIdQuery
SearchToursQuery
GetBookingDetailsQuery
```

Tên handler:

```text
CreateTourCommandHandler
GetTourByIdQueryHandler
```

Quy tắc:

- Một request type cho một use case.
- Một handler cho một request type.
- Command không trả về domain entity.
- Query không thay đổi trạng thái.
- Handler phải nhận và truyền `CancellationToken`.
- Validation nên chạy trước handler thông qua pipeline behavior.
- Cross-cutting concern như validation, logging, transaction và performance monitoring nên đặt ở pipeline behavior khi phù hợp.

Với use case nhỏ, có thể gom các type vào một file:

```csharp
public sealed record Command(...) : IRequest<Response>;

public sealed class Validator : AbstractValidator<Command> { }

public sealed class Handler : IRequestHandler<Command, Response> { }

public sealed record Response(...);
```

Chỉ tách file khi use case phức tạp, file khó đọc, hoặc type được dùng lại.

## Quy Tắc EF Core Cho Ghi

Dùng EF Core cho command và aggregate persistence.

Quy tắc:

- Ưu tiên cấu hình mapping bằng `IEntityTypeConfiguration<T>`.
- DbContext nằm trong Infrastructure.
- Migration nằm trong Infrastructure của module sở hữu dữ liệu.
- Dùng transaction khi thay đổi nhiều aggregate hoặc nhiều bảng cần nhất quán.
- Gọi domain method trước khi lưu, không set property entity tùy tiện từ handler.
- Tránh lazy loading.
- Không trả tracked entity về controller.
- Không dùng EF Core cho read projection nặng nếu Dapper rõ ràng hơn.

## Quy Tắc Dapper Cho Đọc

Dùng Dapper cho query handler và read model.

Quy tắc:

- Viết SQL projection rõ ràng.
- Trả về DTO hoặc read model.
- Luôn parameterize SQL.
- Không nối user input vào SQL.
- Đặt SQL gần query handler hoặc trong query service thuộc module.
- Dùng alias khớp property DTO.
- Thêm phân trang cho list endpoint có thể tăng lớn.
- Dapper read phải là read-only.

## Quy Tắc SQL Server

- Dùng cú pháp tương thích SQL Server.
- Thêm index cho read path thường lọc/sắp xếp khi có thay đổi schema.
- Xử lý ngày giờ theo convention của dự án.
- Ưu tiên `datetime2` nếu chưa có convention khác.
- Dùng danh sách cột rõ ràng, tránh `SELECT *`.

## Quy Tắc Controller

Controller chỉ là HTTP adapter.

Quy tắc:

- Dùng `[ApiController]`.
- Dùng route attribute nhất quán.
- Inject `IMediator`.
- Map HTTP request sang command hoặc query.
- Trả về `ActionResult<T>` hoặc `IActionResult`.
- Dùng status code phù hợp.
- Action ngắn gọn.
- Không inject DbContext, repository, Dapper connection hoặc domain service vào controller.
- Không viết business workflow trong controller.

## Quy Tắc FluentValidation

Validator nên:

- Đặt tên `<RequestOrCommandName>Validator`.
- Validate shape input và precondition đơn giản.
- Có error message rõ ràng.
- Không có side effect.
- Không ghi database.
- Không gọi remote service.

Invariant nghiệp vụ vẫn thuộc về Domain.

## Quy Tắc Logging

Dùng Serilog thông qua `ILogger<T>` hoặc abstraction có sẵn.

Quy tắc:

- Log bằng structured property.
- Không log secret hoặc dữ liệu nhạy cảm.
- Log unexpected failure tập trung ở middleware.
- Log business event quan trọng ở level phù hợp.
- Dùng `Information` tiết chế cho operation bình thường.
- Dùng `Warning` cho bất thường có thể phục hồi.
- Dùng `Error` cho lỗi cần chú ý.

## Xử Lý Lỗi

- Ưu tiên result/error model nhất quán nếu dự án đã có.
- Dùng domain exception hoặc result failure cho vi phạm business rule theo style hiện có.
- Để global exception middleware xử lý unexpected exception.
- Không trả stack trace hoặc lỗi SQL nội bộ cho client.
- Controller chỉ chuyển known application result thành HTTP response.

## Quy Tắc AI/Codex Khi Viết Code

Trước khi viết code, AI/Codex phải:

- Đọc file hiện có ở khu vực cần sửa.
- Tái sử dụng pattern, tên và abstraction hiện có.
- Xác định type mới thuộc layer nào.
- Ưu tiên `Application/Features/<UseCase>` thay vì tách nhiều folder theo technical role.
- Không tạo file riêng cho mọi type nếu type chỉ phục vụ một use case nhỏ.
- Đảm bảo code có thể compile.
- Không thay đổi public contract nếu chưa được yêu cầu.
- Không refactor rộng khi chỉ làm feature nhỏ.
- Không sửa file sinh ra trong `bin` hoặc `obj`.
- Không sửa frontend nếu chưa được yêu cầu.
- Không sửa source code khi task chỉ yêu cầu tài liệu.
