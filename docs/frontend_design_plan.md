# Kế Hoạch Thiết Kế Lại Frontend (Hệ Thống Đặt Tour Du Lịch)

Dựa trên tài liệu đặc tả hệ thống và ERD hoàn chỉnh, dưới đây là bản thiết kế lại (Redesign) về mặt kiến trúc và UI/UX cho Frontend của dự án. Hệ thống đã được chia làm 2 ứng dụng độc lập: **User App** (cho Customer/Guest) và **Admin App** (cho Admin/Staff).

## 1. Công Nghệ Sử Dụng (Tech Stack)
* **Core:** ReactJS (Vite)
* **Styling:** TailwindCSS (cho phép tùy biến linh hoạt, tạo UI hiện đại, responsive).
* **UI Components:** Radix UI (cho các component phức tạp như Modal, Dropdown, Tabs) + Framer Motion (tạo animation mượt mà, cảm giác Premium).
* **Routing:** React Router DOM v6.
* **State Management:** Context API (cho Auth, Theme) + React Query (tối ưu hóa việc gọi API, quản lý loading/error state, caching).
* **Form Handling:** React Hook Form + Zod (validate dữ liệu chuẩn xác trước khi gửi lên API).
* **HTTP Client:** Axios (cấu hình interceptor cho JWT & Refresh Token).

## 2. Kiến Trúc Thư Mục (Feature-Based Architecture)

Áp dụng cấu trúc thư mục phân theo tính năng (Feature-based) thay vì phân theo loại file (Type-based) để dễ bảo trì và mở rộng.

### 2.1. User App (Customer/Guest)
Dành cho người dùng cuối với UI cần sự thu hút, mượt mà và trực quan.

```text
Frontend/user/src/
├── assets/             # Hình ảnh, icons, fonts
├── components/         # Global UI components (Button, Input, Modal, Header, Footer)
├── context/            # Global State (AuthContext, CartContext, ThemeContext)
├── hooks/              # Global custom hooks (useAuth, useDebounce, useWindowSize)
├── layouts/            # Các layout chính (MainLayout, AuthLayout, ProfileLayout)
├── features/           # Chứa logic và UI chia theo từng chức năng lớn
│   ├── auth/           # Đăng nhập, Đăng ký, OTP, Quên mật khẩu
│   ├── tours/          # Danh sách tour, Chi tiết tour, Tìm kiếm, Lọc, Đánh giá (Reviews)
│   ├── booking/        # Quy trình đặt tour, Nhập thông tin hành khách (Passengers), Giữ chỗ
│   ├── payment/        # Thanh toán VNPAY/MOMO, Trạng thái giao dịch
│   └── profile/        # Quản lý thông tin, Lịch sử Booking, Yêu cầu Hủy (Refund)
├── pages/              # Các trang chính ghép từ features (HomePage, TourDetailPage, CheckoutPage, ProfilePage)
├── services/           # Gọi API (axios instance, endpoint definitions)
├── utils/              # Các hàm tiện ích (format tiền, ngày tháng)
└── App.jsx & main.jsx  # Entry points và định tuyến chính
```

### 2.2. Admin App (Admin/Staff)
Dành cho ban quản trị, chú trọng vào tính năng quản lý, bảng biểu (tables), báo cáo thống kê và tốc độ xử lý.

```text
Frontend/admin/src/
├── assets/
├── components/         # Global UI (Sidebar, Navbar, DataTable, ConfirmModal, DashboardCards)
├── context/
├── hooks/
├── layouts/            # AdminLayout (có Sidebar và Topbar cố định)
├── features/
│   ├── auth/           # Đăng nhập dành cho Staff/Admin
│   ├── dashboard/      # Thống kê, biểu đồ doanh thu, số lượng booking (Charts)
│   ├── tours/          # Quản lý tour (CRUD), quản lý lịch trình (Schedules), Danh mục (Categories)
│   ├── bookings/       # Quản lý đơn đặt, duyệt booking, duyệt hoàn tiền (Refunds)
│   ├── customers/      # Quản lý khách hàng, lịch sử đi tour
│   ├── promotions/     # Quản lý Vouchers và Chiến dịch khuyến mãi (Promotions)
│   ├── employees/      # (Chỉ Admin) Quản lý tài khoản Staff, Phân quyền
│   └── auditLog/       # (Chỉ Admin) Xem nhật ký hoạt động hệ thống
├── pages/
├── services/
├── utils/
└── App.jsx & main.jsx
```

## 3. Hệ Thống Định Tuyến (Routing)

### 3.1. User App Routes
* `/` - Trang chủ (Hiển thị Tour nổi bật, Banner, Tìm kiếm nhanh)
* `/tours` - Danh sách Tour (Có bộ lọc theo giá, ngày, danh mục)
* `/tours/:id` - Chi tiết Tour (Hình ảnh, Lịch trình, Giá, Đánh giá, Nút Đặt Tour)
* `/login`, `/register`, `/forgot-password` - Xác thực
* `/checkout/:tourId` - Trang điền thông tin người đặt & Hành khách
* `/payment/:bookingId` - Trang chọn phương thức thanh toán & hiển thị QR
* `/payment-result` - Kết quả thanh toán (Thành công/Thất bại)
* `/profile` - Thông tin cá nhân (Protected)
* `/profile/bookings` - Lịch sử đặt tour & Trạng thái (Protected)
* `/profile/bookings/:id` - Chi tiết đơn & Yêu cầu hoàn tiền (Protected)

### 3.2. Admin App Routes
* `/login` - Đăng nhập nhân viên
* `/` (Dashboard) - Báo cáo thống kê (Protected - Staff/Admin)
* `/tours` - Quản lý danh sách tour (Protected - Staff/Admin)
* `/tours/create` - Thêm mới tour (Protected - Admin)
* `/bookings` - Danh sách đơn đặt tour (Protected - Staff/Admin)
* `/refunds` - Duyệt yêu cầu hủy tour (Protected - Staff/Admin)
* `/customers` - Danh sách khách hàng (Protected - Staff/Admin)
* `/promotions` - Quản lý voucher & khuyến mãi (Protected - Admin)
* `/employees` - Quản lý nhân viên (Protected - Admin)
* `/audit-logs` - Nhật ký hệ thống (Protected - Admin)

## 4. Thiết Kế UI/UX Định Hướng (Premium Design)

1. **User App (Customer Experience):**
   * **Color Palette:** Sử dụng màu chủ đạo tươi sáng (ví dụ: Xanh dương #007BFF hoặc Xanh ngọc #0D9488) tạo cảm giác tin cậy, thư giãn của du lịch.
   * **Typography:** Font chữ hiện đại, dễ đọc như `Inter` hoặc `Outfit`.
   * **Visuals:** Hình ảnh tour hiển thị kích thước lớn (Hero Banner), bo góc (rounded-xl), hiệu ứng kính (Glassmorphism) trên thanh tìm kiếm.
   * **Animations:** Hover card nổi lên (scale up nhẹ), Skeleton Loading khi chờ dữ liệu, Toast notification thay vì alert cũ.

2. **Admin App (Management Experience):**
   * **Color Palette:** Tone màu trung tính (Xám nhạt/Đậm) kết hợp màu nhấn để tạo sự tập trung. Hỗ trợ Dark Mode.
   * **Data Display:** Bảng (Table) gọn cảng, có tính năng phân trang, lọc và sắp xếp. Các badge trạng thái (Thành công, Chờ duyệt, Hủy) có màu sắc rõ ràng (Xanh/Vàng/Đỏ).
   * **Forms:** Form chia làm nhiều bước (Wizard) đối với thao tác tạo Tour phức tạp (Thông tin chung -> Lịch trình -> Giá -> Hình ảnh).

## Bước Tiếp Theo Đề Xuất

1. Cập nhật lại các **Service API** (gọi axios) để map chuẩn xác với các trường (fields) trong Database mới từ ERD (ví dụ: `price_adult_snapshot`, `contact_fullname`, bảng `Passengers`, `Refunds`...).
2. Thiết kế lại hệ thống **Context API/Redux** để lưu trữ thông tin Authentication có phân quyền rõ ràng (Admin vs Staff vs Customer).
3. Triển khai các màn hình quan trọng nhất trước (Trang chủ User, Chi tiết Tour User, Checkout) và (Dashboard Admin, Quản lý Tour Admin).
