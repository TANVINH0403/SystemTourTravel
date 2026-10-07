# Hướng dẫn làm việc trong SystemTourTravel

## Phạm vi và tài liệu

- Giao tiếp và viết tài liệu bằng tiếng Việt; giữ identifier C#, SQL và tên API bằng tiếng Anh.
- Auth đã hoàn thành theo xác nhận của người dùng. Công việc tiếp theo là User; phạm vi của từng yêu cầu vẫn quyết định phần được triển khai.
- Yêu cầu chỉ setup/tài liệu không bao gồm tạo endpoint, sửa source, chạy SQL hoặc đổi frontend.
- Đọc [kiến trúc](AI/AI_ARCHITECTURE_GUIDE.md) khi thêm module/layer; [coding standard](AI/AI_CODING_STANDARD.md) khi sửa C#; [workflow](AI/AI_DEVELOPMENT_WORKFLOW.md) khi triển khai.
- Dùng [PLANS.md](PLANS.md) cho module mới, feature nhiều bước, thay đổi liên module hoặc database. Sửa nhỏ không cần lập kế hoạch dài.
- Chỉ dẫn trực tiếp của người dùng được ưu tiên hơn quy ước trong tài liệu. Nếu tài liệu khác với code, ghi rõ khác biệt và quyết định liên quan; không refactor rộng để ép code khớp tài liệu.

## Bản đồ repository

- Host: `src/SystemTourTravel.Api`, composition root tại `Program.cs`.
- Module mẫu: `src/Modules/Auth/SystemTourTravel.Modules.Auth.{Domain,Application,Infrastructure,Contracts,Presentation}`.
- User: `src/Modules/User/SystemTourTravel.Modules.User.*`; M2 có profile tự phục vụ và M3 có quản lý Passenger. Contract tại `PROFILE_CONTRACT.md` và `PASSENGER_CONTRACT.md` trong module User.
- Shared: `src/Shared/SystemTourTravel.SharedKernel` và `SystemTourTravel.BuildingBlocks`.
- SQL Server: script có thứ tự trong `database/scripts`; schema User tại `003_User.sql`.
- Test hiện có: `tests/SystemTourTravel.Modules.Auth.Tests` và `tests/SystemTourTravel.Modules.User.Tests` (xUnit).
- Frontend tách thành `Frontend/admin` và `Frontend/user`.

## Kiến trúc cần giữ

.NET 8, Modular Monolith, Clean Architecture trong module, CQRS/MediatR và feature-first.

- `Presentation -> Application -> Domain`; `Infrastructure -> Application -> Domain`; host đăng ký Infrastructure và Presentation.
- Dùng Controller mỏng gọi MediatR, FluentValidation cho input, domain bảo vệ invariant.
- EF Core cho ghi; Dapper projection qua abstraction/read service cho đọc. Đặt SQL trong Infrastructure theo pattern Auth hiện có.
- Không trả entity ra HTTP; dùng DTO và `Result/Error` trong BuildingBlocks theo convention hiện hữu.
- Domain không phụ thuộc ASP.NET Core, EF Core, Dapper hoặc MediatR.
- Giao tiếp liên module qua Contracts hoặc abstraction công khai có chủ đích; không tham chiếu DbContext, repository implementation hoặc entity nội bộ của module khác.
- Chỉ thêm abstraction dùng chung khi có nhu cầu thật. Giữ các type của use case nhỏ gần nhau.

## Ranh giới Auth–User

- Auth sở hữu account, đăng nhập, mật khẩu, token/OTP, role/permission, trạng thái và vòng đời account. Entity `Account` được map tới `dbo.Users`; tên bảng không có nghĩa là chuyển quyền sở hữu sang User.
- User sở hữu `dbo.CustomerProfiles` và `dbo.Passengers`. `UserId` trong hai bảng tham chiếu `dbo.Users.Id`.
- Context hiện tại lấy account ID từ `ClaimTypes.NameIdentifier`. Với thao tác tự phục vụ, lấy ID từ principal đã xác thực; không tin `UserId` gửi từ client.
- `ICurrentAccountContext` nằm trong Auth.Application; User dùng `ICurrentUserContext` của User.Application và adapter principal riêng trong User.Infrastructure. Auth.Contracts chưa có contract nghiệp vụ; không tham chiếu Auth.Application từ User.
- Customer permissions đã có `CUSTOMER_READ` và `CUSTOMER_MANAGE`. Quyền quản trị không thay thế kiểm tra chủ sở hữu cho luồng tự phục vụ.
- Profile API không được nhận password, role, permission, account status hoặc cho phép đổi email đăng nhập qua profile DTO.
- Không log token, mật khẩu, OTP, số giấy tờ hoặc toàn bộ request chứa dữ liệu cá nhân.

## Skills của repository

Đặt skill trong `.agents/skills` để Codex khám phá theo [hướng dẫn chính thức](https://learn.chatgpt.com/docs/build-skills).

1. [backend-feature](.agents/skills/backend-feature/SKILL.md): triển khai/sửa use case backend.
2. [code-review](.agents/skills/code-review/SKILL.md): review diff, hồi quy và ranh giới module.
3. [database-change](.agents/skills/database-change/SKILL.md): thay đổi schema, mapping, index, constraint hoặc seed.

Thứ tự đọc khi bắt đầu module: AGENTS → PLANS → skill phù hợp. Không cần nạp cả ba skill cho mọi sửa đổi.

## Kiểm chứng

Chạy từ gốc repository, với .NET SDK hỗ trợ net8.0:

```powershell
dotnet restore SystemTourTravel.sln
dotnet build SystemTourTravel.sln --no-restore
dotnet test tests/SystemTourTravel.Modules.User.Tests/SystemTourTravel.Modules.User.Tests.csproj --no-restore
dotnet test tests/SystemTourTravel.Modules.Auth.Tests/SystemTourTravel.Modules.Auth.Tests.csproj --no-restore --filter "FullyQualifiedName!~AuthDatabaseConnectionTests"
```

- Lệnh test trên loại riêng test kết nối SQL Server; không đại diện cho kiểm chứng SQL Server.
- Khi cần test kết nối, cấu hình `SYSTEM_TOUR_TRAVEL_TEST_CONNECTION` tới database test rồi chạy `dotnet test tests/SystemTourTravel.Modules.Auth.Tests/SystemTourTravel.Modules.Auth.Tests.csproj --no-restore --filter "FullyQualifiedName~AuthDatabaseConnectionTests"`.
- Test kết nối hiện fallback về cấu hình Development nếu thiếu biến môi trường; kiểm tra đích trước khi chạy. Không in connection string.
- Chạy User tests liên quan rồi regression Auth nếu đụng contract, principal, DI hoặc schema dùng chung. Test host M1 gỡ QuartzHostedService để không chạy job dọn account.
- Với thay đổi chỉ Markdown: kiểm tra đường dẫn, liên kết, frontmatter skill và `git diff --check`; không cần build ứng dụng.
- Báo rõ đã chạy gì, pass/fail/skipped/chưa chạy và lý do. Không coi việc viết test hoặc có script là bằng chứng đã chạy.
