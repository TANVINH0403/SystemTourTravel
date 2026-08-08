# Hướng Dẫn Kiến Trúc AI Cho SystemTourTravel

## Mục Đích

Tài liệu này định nghĩa kiến trúc chuẩn của dự án SystemTourTravel để AI/Codex có thể tạo mã nguồn nhất quán, đúng cấu trúc và không phá vỡ ranh giới module.

SystemTourTravel là hệ thống ASP.NET Core 8 theo kiến trúc Modular Monolith with Domain-Driven Design. Bên trong mỗi module tổ chức theo Clean Architecture, Application/Features theo Vertical Slice/Feature-first, Lightweight DDD, CQRS với MediatR, Controller thay vì Minimal API, EF Core cho thao tác ghi, Dapper cho thao tác đọc, SQL Server, FluentValidation, Serilog và Swagger.

Mục tiêu quan trọng nhất là code sạch, dễ tìm, dễ thay đổi và có ranh giới thật giữa các layer bằng project/class library.

## Cấu Trúc Tổng Quan

Cấu trúc repository kỳ vọng:

```text
SystemTourTravel/
  src/
    SystemTourTravel.Api/
    Modules/
      <TenModule>/
    Shared/
      SystemTourTravel.SharedKernel/
      SystemTourTravel.BuildingBlocks/
  AI/
```

`SystemTourTravel.Api` là ứng dụng host. Dự án này chịu trách nhiệm cấu hình startup, middleware, Swagger, Serilog, xác thực, phân quyền, đăng ký module, phát hiện controller và các vấn đề HTTP dùng chung.

`src/Modules/<TenModule>` chứa chức năng nghiệp vụ độc lập. Mỗi module được tách thành nhiều class library để compiler kiểm soát chiều phụ thuộc: `Domain`, `Application`, `Infrastructure`, `Contracts` và khi cần HTTP endpoint thì có thêm `Presentation`. Bên trong `Application`, code được tổ chức theo feature/use case để tránh phải nhảy qua nhiều folder khi sửa một chức năng.

`src/Shared/SystemTourTravel.SharedKernel` chứa các thành phần domain nhỏ, ổn định và thật sự dùng chung bởi nhiều module, ví dụ base entity, value object helper, domain event abstraction hoặc result/error contract dùng chung.

`src/Shared/SystemTourTravel.BuildingBlocks` chứa các building block kỹ thuật dùng lại được, ví dụ MediatR pipeline behavior, validation plumbing, phân trang, abstraction về thời gian, abstraction về ID và helper hạ tầng.

## Cấu Trúc Module

Module mới nên theo cấu trúc sau, trừ khi module hiện tại đã có quy ước rõ ràng khác:

```text
src/Modules/<TenModule>/
  SystemTourTravel.Modules.<TenModule>.Domain/
    SystemTourTravel.Modules.<TenModule>.Domain.csproj
    Entities/
    ValueObjects/
    Events/
    Enums/
    Rules/
  SystemTourTravel.Modules.<TenModule>.Application/
    SystemTourTravel.Modules.<TenModule>.Application.csproj
    Abstractions/
    Features/
      <TenFeatureHoacUseCase>/
        <UseCase>.cs
        <UseCase>Validator.cs
        <UseCase>Response.cs
  SystemTourTravel.Modules.<TenModule>.Infrastructure/
    SystemTourTravel.Modules.<TenModule>.Infrastructure.csproj
    Persistence/
      <TenModule>DbContext.cs
      Configurations/
      Migrations/
    ReadModels/
    Repositories/
    Services/
    DependencyInjection.cs
  SystemTourTravel.Modules.<TenModule>.Contracts/
    SystemTourTravel.Modules.<TenModule>.Contracts.csproj
  SystemTourTravel.Modules.<TenModule>.Presentation/
    SystemTourTravel.Modules.<TenModule>.Presentation.csproj
    Controllers/
    Requests/
    Responses/
```

Với use case nhỏ, ưu tiên gom command/query, handler, validator và response trong một file feature để giảm số file:

```text
SystemTourTravel.Modules.<TenModule>.Application/
  Features/
    CreateTour/
      CreateTour.cs
    GetTourById/
      GetTourById.cs
    SearchTours/
      SearchTours.cs
```

Trong một file feature nhỏ có thể chứa:

```text
Command hoặc Query
Validator
Handler
Response/DTO dùng riêng cho use case đó
```

Chỉ tách thành nhiều file khi file quá dài, có nhiều response model, logic phức tạp hoặc nhiều type được dùng lại trong cùng module.

Domain không được phụ thuộc ASP.NET Core, EF Core, Dapper, MediatR, FluentValidation, Serilog hoặc API đặc thù của SQL Server.

Application định nghĩa use case và contract theo Vertical Slice. `Application/Features` chứa command, query, handler, validator và DTO theo từng use case. `Application/Abstractions` chứa interface cho persistence hoặc service bên ngoài. Application không được phụ thuộc controller hoặc chi tiết triển khai EF Core.

Infrastructure triển khai persistence, tích hợp bên ngoài, Dapper query, EF Core DbContext, repository khi cần và đăng ký service của module.

Presentation chứa controller và HTTP request/response model. Controller chỉ chuyển đổi HTTP sang command/query và gọi MediatR.

## Quy Tắc Phụ Thuộc

Chiều phụ thuộc hợp lệ:

```text
Presentation -> Application -> Domain
Infrastructure -> Application -> Domain
API Host -> Presentation + Infrastructure + Shared
Modules -> Shared
```

Quy tắc:

- Domain không phụ thuộc Application, Infrastructure, Presentation, API hoặc framework bên ngoài.
- Application chỉ phụ thuộc Domain và abstraction dùng chung.
- Infrastructure phụ thuộc Application và Domain để triển khai contract.
- Presentation phụ thuộc feature contract và MediatR.
- Contracts không phụ thuộc Infrastructure hoặc Presentation; chỉ chứa public contract/integration event ổn định.
- Module không được gọi trực tiếp implementation nội bộ của module khác.
- Giao tiếp liên module phải thông qua public contract, integration event, shared abstraction hoặc interface application-level rõ ràng.
- SharedKernel phải nhỏ và ổn định. Không đặt business concept riêng của một module vào đây.
- BuildingBlocks chỉ chứa code kỹ thuật dùng lại được. Không đặt workflow nghiệp vụ vào đây.

## EF Core Và Dapper

Sử dụng EF Core cho thao tác ghi:

- Command tạo, cập nhật hoặc xóa dữ liệu.
- Lưu aggregate.
- Transaction theo kiểu unit of work.
- Thay đổi trạng thái domain entity.
- Mapping persistence và optimistic concurrency.

Sử dụng Dapper cho thao tác đọc:

- Query handler trả về DTO, danh sách, chi tiết, dashboard, báo cáo và lookup.
- Projection SQL chỉ đọc.
- Màn hình có phân trang, lọc, sắp xếp.
- Read path cần hiệu năng hoặc SQL tường minh.

Không dùng EF Core entity làm DTO trả về API. Không dùng Dapper để thay đổi trạng thái aggregate, trừ trường hợp bảo trì hoặc bulk operation đã được chấp thuận rõ ràng.

## CQRS Và MediatR

CQRS được áp dụng theo use case, không bắt buộc phải tách thành cây thư mục `Commands/Queries/Handlers/DTOs` riêng biệt. Ưu tiên đặt code gần nhau theo feature.

Command:

- Đại diện cho ý định thay đổi trạng thái hệ thống.
- Dùng `IRequest<TResponse>` hoặc abstraction command của dự án.
- Có một handler xử lý.
- Được validate bằng FluentValidation trước khi chạy.
- Load và thay đổi aggregate thông qua EF Core.
- Trả về result, ID, DTO hoặc no-content response tùy use case.

Query:

- Đại diện cho thao tác đọc dữ liệu.
- Dùng `IRequest<TResponse>` hoặc abstraction query của dự án.
- Không được thay đổi trạng thái.
- Ưu tiên Dapper và SQL projection.
- Trả về DTO, không trả về domain entity.

Handler:

- Chỉ làm nhiệm vụ điều phối use case.
- Business invariant đặt trong domain model.
- Chi tiết persistence đặt trong Infrastructure.
- Không inject controller, HTTP context hoặc UI concern.
- Luôn truyền `CancellationToken` cho database và external call.

## Quy Tắc Giảm Số File

Để dự án sạch khi module tăng nhiều, AI/Codex phải ưu tiên:

- Tổ chức theo `Application/Features/<UseCase>`.
- Gom các type chỉ dùng riêng cho một use case vào cùng file nếu use case nhỏ.
- Chỉ tạo folder con khi có nhiều use case cùng nhóm nghiệp vụ.
- Chỉ tạo repository khi nó che giấu được logic persistence có ý nghĩa, không tạo repository cho mọi entity theo thói quen.
- Không tạo service, factory, mapper, abstraction hoặc base class nếu hiện tại chưa có nhu cầu thật.
- Không đưa DTO dùng riêng của một endpoint vào shared folder.
- Domain chỉ nên giàu logic ở nơi có business rule thật; CRUD đơn giản không cần DDD ceremony.

## Quy Tắc Controller

SystemTourTravel dùng Controller, không dùng Minimal API.

Controller phải:

- Là HTTP adapter mỏng.
- Dùng attribute routing.
- Nhận request model từ HTTP.
- Gửi command/query qua `IMediator`.
- Chuyển application result thành HTTP response.
- Nhận `CancellationToken` trong action.
- Có contract rõ ràng cho Swagger khi cần.

Controller không được:

- Chứa business rule.
- Dùng trực tiếp EF Core DbContext hoặc Dapper connection.
- Tự viết SQL.
- Validate thủ công thay cho FluentValidation.
- Trả về domain entity.
- Bắt exception quá rộng thay cho global exception middleware.

## Quy Tắc Domain

Dự án dùng Lightweight DDD. Chỉ mô hình hóa domain phức tạp khi có ý nghĩa nghiệp vụ thật sự, tránh tạo ceremony không cần thiết cho CRUD đơn giản.

Domain entity nên:

- Bảo vệ invariant thông qua constructor và method.
- Ưu tiên private setter và thay đổi trạng thái có kiểm soát.
- Phát domain event khi phần khác của hệ thống cần phản ứng.
- Dùng value object cho khái niệm có validation và equality riêng.

Domain service chỉ dùng khi hành vi không tự nhiên thuộc về một entity hoặc value object cụ thể.

## Quy Tắc Validation

Sử dụng FluentValidation cho input validation:

- Tạo validator cho command và request model khi phù hợp.
- Validate required field, độ dài, range, format, enum và cross-field rule đơn giản.
- Validator phải deterministic và không có side effect.
- Không ghi database trong validator.
- Ưu tiên MediatR validation pipeline để handler nhận command hợp lệ.

Business invariant vẫn phải nằm trong Domain dù đã có validator.

## Quy Tắc Logging

Sử dụng Serilog cho structured logging.

Quy tắc:

- Log các ranh giới use case quan trọng, lỗi và sự kiện vận hành.
- Dùng structured property thay vì nối chuỗi.
- Không log password, token, secret, dữ liệu thanh toán hoặc dữ liệu cá nhân nhạy cảm.
- Không log quá nhiều cho CRUD thành công bình thường.
- Để global exception handling log unexpected exception.
- Gắn correlation/request ID khi có.

## Quy Tắc Swagger

Swagger là bề mặt khám phá API cho developer.

Controller nên công khai route, response type, status code và request/response DTO rõ ràng. Không để lộ command nội bộ, domain entity hoặc database model trực tiếp ra Swagger contract.

## Quy Tắc AI/Codex

Trước khi tạo code, AI/Codex phải:

- Đọc cấu trúc module và pattern xung quanh.
- Xác định thay đổi thuộc command, query, controller, domain, infrastructure hay cross-cutting concern.
- Ưu tiên Vertical Slice/Feature-first trong module.
- Tuân thủ naming, namespace, folder structure và dependency style hiện có.
- Giữ ranh giới module.
- Không sửa source code ngoài phạm vi yêu cầu.
- Không tạo shared abstraction mới nếu hiện tại chưa có ít nhất hai module cần.
- Ưu tiên thay đổi nhỏ, rõ ràng và có thể build.
- Thêm hoặc cập nhật test khi behavior thay đổi và dự án có test project.
