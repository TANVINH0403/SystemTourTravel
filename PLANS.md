# Kế hoạch phát triển module User

## Cách sử dụng

Đây là kế hoạch sống cho module User, đồng thời là khuôn mẫu cho feature nhiều bước.
Cập nhật tiến độ, quyết định, kết quả kiểm chứng và việc tiếp theo sau mỗi mốc có ý nghĩa.
Chỉ đánh dấu hoàn tất khi có bằng chứng. Kế hoạch không tự mở rộng phạm vi được người dùng giao.

## Mục tiêu và trạng thái

Ngày setup: 2026-10-06. Auth hoàn thành theo xác nhận của người dùng.
Mục tiêu hiện tại: thực hiện M3 quản lý Passenger của account hiện tại.
Phạm vi được giao: triển khai backend M3 và test liên quan; không đổi frontend hoặc schema database. Người dùng sẽ tự restore/build/test.

- [x] Khảo sát kiến trúc, schema User, điểm tích hợp Auth và test hiện có.
- [x] Soạn AGENTS.md, PLANS.md và ba skill của repository.
- [x] M1: dựng bộ khung và đề xuất contract theo phạm vi được giao; các mặc định liên quan M2 đã được chốt khi triển khai.
- [ ] M2: hồ sơ khách hàng tự phục vụ — người dùng báo build thành công ngày 2026-10-07; chưa có báo cáo test M2.
- [ ] M3: quản lý hành khách của tài khoản — code và test đã viết, chờ người dùng build/test để xác nhận hoàn tất.
- [ ] M4: quản trị khách hàng nếu nằm trong phạm vi được giao.
- [ ] M5: kiểm chứng tích hợp và bàn giao module.

## Hiện trạng trước M1

- Chỉ có module Auth trong `src/Modules`; host gọi `AddAuthModule`.
- `database/scripts/003_User.sql` đã định nghĩa CustomerProfiles và Passengers.
- CustomerProfiles có PK `UserId`, tên bắt buộc tối đa 150 ký tự, ngày sinh, avatar URL, giới tính, địa chỉ, số giấy tờ.
- CustomerProfiles có unique filtered index cho IdentityNumber khác NULL.
- Passengers có ID riêng, UserId, thông tin hành khách, quan hệ, timestamp và soft delete; index `(UserId, IsDeleted)`.
- Giới tính cho phép NULL hoặc 0/1/2; chưa suy diễn nhãn nghiệp vụ của các giá trị.
- Hai bảng có FK sang Users; chưa có cột concurrency trong script User ban đầu.
- Script mới nhất lúc khảo sát là `022_AddAuthConcurrencyVersions.sql`; luôn kiểm tra lại trước khi chọn số script mới.
- Có xUnit Auth tests, gồm SQLite in-memory và một test kết nối SQL Server.
- Chưa kiểm tra database đang chạy hoặc chạy lại Auth tests trong công việc setup này.

## Quyết định và điểm cần làm rõ

| Chủ đề | Quyết định / trạng thái |
| --- | --- |
| Quyền sở hữu dữ liệu | Auth giữ Users/account/access control; User giữ CustomerProfiles/Passengers. |
| Vị trí skills | `.agents/skills/<name>/SKILL.md`, chỉ áp dụng repository này. |
| Luồng đầu tiên | Profile tự phục vụ, sau đó Passengers; chưa bao gồm frontend. |
| Tạo profile | PUT upsert ở lần lưu đầu; không sửa Register. |
| API contract | Đã triển khai GET/PUT `/api/v1/users/me/profile`; DTO và lỗi trong [PROFILE_CONTRACT.md](src/Modules/User/PROFILE_CONTRACT.md). |
| Tài khoản được dùng profile | Customer-only qua role `CUSTOMER`; account ID lấy từ principal. |
| Cross-module identity | User.Application có ICurrentUserContext; adapter User.Infrastructure đọc NameIdentifier trên identity đã xác thực. Host tiếp tục dùng JWT validation của Auth; User không tham chiếu nội bộ Auth. |
| Chuẩn hóa số giấy tờ | Chốt xử lý chuỗi rỗng, trim, so sánh và lỗi trùng; giữ unique constraint bảo vệ ghi đồng thời. |
| Vòng đời dữ liệu | Xác định ảnh hưởng của khóa/xóa account tới profile/passenger và yêu cầu lưu giữ dữ liệu. |
| Avatar | Schema chỉ có URL; upload/storage là phạm vi riêng nếu được yêu cầu. |

Chỉ hỏi phần nghiệp vụ chưa suy luận được và ảnh hưởng trực tiếp tới bước đang làm. Tiếp tục phần độc lập; không biến mọi quyết định kỹ thuật thành bước xin phép.

## M1 — Contract và bộ khung

Tạo năm project net8.0 dưới `src/Modules/User` theo kiến trúc hiện hữu; chỉ thêm type cần thiết.
Thêm vào solution, reference host và `AddUserModule`. Đăng ký DbContext, read services, handler, validator và controller discovery.
Kiểm tra MediatR scan cả hai module; tránh đăng ký validation pipeline lặp khi thêm module.

Hoàn tất khi build pass, DI resolve được use case mới, controller được host khám phá và module User không tham chiếu nội bộ Auth.
Đưa quyết định contract/principal vào bảng quyết định ở trên.

### Phạm vi M1 được giao ngày 2026-10-06

Người dùng yêu cầu bộ khung và **đề xuất** contract, chưa triển khai API nghiệp vụ.
Vì vậy các tiêu chí use case/controller cụ thể ở mô tả tổng quát trên được áp dụng khi triển khai M2:
M1 đăng ký cơ chế scan handler/validator và MVC application part, chưa tạo read service,
handler, validator, controller hoặc DTO profile giả. Domain/Contracts chỉ có project;
UserDbContext chưa có entity/mapping và không truy cập database khi đăng ký.

Điều kiện bàn giao M1 trong phạm vi này:

- Đủ năm project net8.0, solution và host reference đúng layer; host gọi AddUserModule/AddUserPresentation.
- DI resolve được UserDbContext và ICurrentUserContext; Auth handler/validator vẫn resolve được.
- Application assembly User được cấu hình scan MediatR/FluentValidation; một ValidationBehavior dù đổi thứ tự đăng ký module.
- Host thật khởi động trong test, MVC thấy application part User và controller Auth; Swagger không có endpoint User nghiệp vụ.
- Principal adapter từ chối danh tính chưa xác thực/ID sai; project User không tham chiếu nội bộ Auth.
- Restore/build, User tests và regression Auth phù hợp pass; ghi rõ giới hạn không kiểm chứng SQL Server/profile API.

Test host gỡ QuartzHostedService và dùng cấu hình giả để job dọn account không chạy.
Probe request/handler/validator chỉ nằm trong test assembly, không phải tính năng sản phẩm.

### Kiểm chứng M1

Kết quả đã thực hiện ngày 2026-10-06, đọc lại báo cáo và rà soát file ngày 2026-10-07:

- Restore solution: pass. Lần đầu gặp lỗi junction NuGet và thiếu tài nguyên; đã xử lý bằng cấu hình/cache tạm trong `.tmp-appdata` cùng MSBuild tuần tự, không thay cấu hình Windows.
- Build solution: pass, 0 error. Lượt build đầu có cảnh báo xUnit2031 trong test mới;
  đã sửa cách gọi Assert.Single trước lượt User tests (có biên dịch lại project test).
- User tests: **11/11 pass**, bao gồm principal không hợp lệ/chưa xác thực, DI host thật,
  MVC application part, Swagger không có User API, pipeline chạy một lần và thứ tự đăng ký Auth/User.
- Regression Auth: **57/57 pass**; loại riêng AuthDatabaseConnectionTests theo AGENTS.md.
- Báo cáo cục bộ: `tests/SystemTourTravel.Modules.User.Tests/TestResults/m1-user.trx`
  và `tests/SystemTourTravel.Modules.Auth.Tests/TestResults/m1-auth.trx` (TestResults được gitignore).
- Rà soát tĩnh: đủ 5 project net8.0 trong solution; reference tồn tại, không phụ thuộc nội bộ Auth;
  `git diff --check` pass. Không sửa frontend hoặc script database.
- Chưa kiểm chứng SQL Server thật, API profile hoặc use case User nghiệp vụ vì ngoài phạm vi M1 này.
- Ngày 2026-10-07 người dùng yêu cầu tự build; không chạy thêm restore/build/test sau yêu cầu đó.
  Không còn tiến trình dotnet/testhost đang chạy khi bàn giao.

Các lệnh kiểm chứng đã dùng (chỉ ghi lại, không tự chạy lại):

```powershell
# Biến môi trường chỉ áp dụng cho tiến trình kiểm chứng, phục vụ lỗi junction của máy hiện tại.
$env:DOTNET_PROCESSOR_COUNT = '2'
$env:MSBUILDDISABLENODEREUSE = '1'
$env:APPDATA = Join-Path (Get-Location).Path '.tmp-appdata'
$env:NUGET_HTTP_CACHE_PATH = Join-Path $env:APPDATA 'nuget-http-cache'
dotnet restore SystemTourTravel.sln --configfile NuGet.Config --disable-parallel --force -m:1 /nodeReuse:false
dotnet build SystemTourTravel.sln --no-restore -m:1 /nodeReuse:false /p:UseSharedCompilation=false
dotnet test tests/SystemTourTravel.Modules.User.Tests/SystemTourTravel.Modules.User.Tests.csproj --no-restore -m:1 /nodeReuse:false /p:UseSharedCompilation=false --logger 'trx;LogFileName=m1-user.trx'
dotnet test tests/SystemTourTravel.Modules.Auth.Tests/SystemTourTravel.Modules.Auth.Tests.csproj --no-restore --no-build -m:1 /nodeReuse:false --filter 'FullyQualifiedName!~AuthDatabaseConnectionTests' --logger 'trx;LogFileName=m1-auth.trx'
```

Bước tiếp theo sau M1 đã được thực hiện: dùng các mặc định trong PROFILE_CONTRACT.md để triển khai M2; trạng thái kiểm chứng M2 ghi ở phần dưới.

## M2 — Profile tự phục vụ

Trạng thái ngày 2026-10-07: đã viết implementation và test; chưa restore/build/test theo yêu cầu người dùng.

Đã triển khai GET và PUT `/api/v1/users/me/profile` cho role `CUSTOMER`. PUT là upsert toàn phần,
whitelist trường được sửa và không nhận UserId từ client. Mapping khớp `003_User.sql`, dùng Dapper đọc,
EF Core ghi và không thêm script database. Quy tắc chi tiết nằm trong `src/Modules/User/PROFILE_CONTRACT.md`.

Test đã viết bao phủ domain, validator, handler, mapping/ghi EF Core và endpoint yêu cầu xác thực.
Việc xử lý unique/PK race trên SQL Server thật vẫn cần được xác nhận bằng build/test phù hợp; test SQLite không thay thế kiểm chứng SQL Server.

Hoàn tất khi test chứng minh: truy cập chưa xác thực bị chặn, account A không sửa profile B, validate độ dài/ngày sinh/giới tính,
xử lý profile vắng và số giấy tờ trùng theo contract, không trả dữ liệu auth hoặc thông tin giấy tờ ngoài quyền được cấp.

## M3 — Passengers

Trạng thái ngày 2026-10-07: đã viết implementation và test; chưa restore/build/test M3 theo yêu cầu người dùng.

Đã triển khai danh sách phân trang, chi tiết, tạo, sửa và soft delete hành khách của account hiện tại.
Mọi truy vấn/ghi theo ID kiểm tra đồng thời UserId và trạng thái IsDeleted; pageSize tối đa 100.
Dapper lọc soft delete tường minh, EF write lọc owner và bản ghi hoạt động; không thêm global query filter hoặc script database.
Contract chi tiết nằm trong `src/Modules/User/PASSENGER_CONTRACT.md`.

Hoàn tất khi test chứng minh cách ly dữ liệu giữa hai account, bản ghi xóa không xuất hiện, timestamp đúng mapping,
validation phù hợp SQL và hành vi xóa lặp được định nghĩa rõ.

## M4 — Quản trị khách hàng (có điều kiện)

Chỉ triển khai nếu yêu cầu bao gồm quản trị. Dùng policy hiện có cho CUSTOMER_READ/CUSTOMER_MANAGE,
phân trang/sắp xếp có giới hạn, DTO tối thiểu và quy tắc hiển thị thông tin nhạy cảm.
Không chuyển quản lý account/role/permission từ Auth sang User.

Hoàn tất khi test bao phủ thiếu quyền, đủ quyền, quyền đọc không cho phép ghi và không rò rỉ dữ liệu ngoài contract.

## M5 — Kiểm chứng và bàn giao

- Chạy restore/build, User tests và regression Auth liên quan theo AGENTS.md.
- Kiểm chứng FK, unique filtered index, mapping và concurrency trên SQL Server test nếu có thay đổi liên quan.
- Smoke test endpoint qua host để kiểm tra authentication, authorization, MediatR và DI thực sự.
- Dùng code-review skill kiểm tra diff và sửa các lỗi đã xác nhận.
- Ghi route/DTO, script cần áp dụng, kết quả kiểm chứng và giới hạn còn lại.

## Nhật ký kiểm chứng và bàn giao setup

- Khảo sát nguồn: tài liệu `AI/`, schema SQL, host, mapping Account và test Auth.
- Setup chỉ thêm Markdown; không thay đổi source code, schema hay trạng thái database.
- Kết quả xác thực năm file được ghi trong phần bàn giao của công việc setup.

## Khuôn mẫu cập nhật cho feature tiếp theo

Ghi mục tiêu quan sát được, phạm vi/ngoài phạm vi, file và contract liên quan, quyết định/giả định,
các bước cùng điều kiện hoàn tất, lệnh và kết quả kiểm chứng, rủi ro/khôi phục khi có thay đổi dữ liệu,
và bước tiếp theo. Giữ đủ ngữ cảnh để một phiên làm việc mới tiếp tục mà không cần đoán.
