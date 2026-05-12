// Mock tour data
export const tours = [
  {
    id: 1, name: 'Đà Nẵng - Hội An - Bà Nà Hills', slug: 'da-nang-hoi-an',
    category: 'domestic', location: 'Đà Nẵng', duration: 4,
    priceAdult: 5990000, priceChild: 3990000, priceInfant: 500000,
    maxSlots: 30, bookedSlots: 22, rating: 4.8, reviewCount: 156,
    departureDate: '2026-06-15', departureDates: ['2026-06-15','2026-06-22','2026-07-01'],
    thumbnail: 'https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?w=600&h=400&fit=crop',
    images: [
      'https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?w=800&h=500&fit=crop',
      'https://images.unsplash.com/photo-1583417319070-4a69db38a482?w=800&h=500&fit=crop',
      'https://images.unsplash.com/photo-1555921015-5532091f6026?w=800&h=500&fit=crop',
    ],
    description: 'Khám phá thành phố đáng sống nhất Việt Nam với cầu Vàng, phố cổ Hội An lung linh ánh đèn lồng và đỉnh Bà Nà hùng vĩ.',
    highlights: ['Cầu Vàng Bà Nà Hills', 'Phố cổ Hội An', 'Bãi biển Mỹ Khê', 'Ẩm thực miền Trung'],
    itinerary: [
      { day: 1, title: 'TP.HCM - Đà Nẵng', desc: 'Đón sân bay, check-in khách sạn. Chiều tham quan bán đảo Sơn Trà, tắm biển Mỹ Khê.' },
      { day: 2, title: 'Bà Nà Hills', desc: 'Cả ngày tham quan Bà Nà Hills, check-in Cầu Vàng, vui chơi Fantasy Park.' },
      { day: 3, title: 'Hội An', desc: 'Tham quan phố cổ Hội An, Chùa Cầu, nhà cổ. Tối thả hoa đăng trên sông Hoài.' },
      { day: 4, title: 'Đà Nẵng - TP.HCM', desc: 'Tự do mua sắm. Trưa ra sân bay về TP.HCM.' },
    ],
    policies: { cancel: 'Hủy trước 7 ngày: hoàn 100%. Hủy trước 3 ngày: hoàn 50%. Dưới 3 ngày: không hoàn.', includes: 'Vé máy bay, khách sạn 4*, bữa ăn theo chương trình, vé tham quan, HDV.', excludes: 'Chi phí cá nhân, tip, đồ uống.' },
  },
  {
    id: 2, name: 'Phú Quốc - Đảo Ngọc Thiên Đường', slug: 'phu-quoc',
    category: 'domestic', location: 'Phú Quốc', duration: 3,
    priceAdult: 4590000, priceChild: 2990000, priceInfant: 400000,
    maxSlots: 25, bookedSlots: 18, rating: 4.6, reviewCount: 98,
    departureDate: '2026-06-20', departureDates: ['2026-06-20','2026-07-05','2026-07-15'],
    thumbnail: 'https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=600&h=400&fit=crop',
    images: [
      'https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=800&h=500&fit=crop',
      'https://images.unsplash.com/photo-1519046904884-53103b34b206?w=800&h=500&fit=crop',
    ],
    description: 'Tận hưởng thiên đường biển đảo Phú Quốc với bãi cát trắng mịn, nước biển trong xanh.',
    highlights: ['VinWonders', 'Bãi Sao', 'Làng chài Hàm Ninh', 'Sunset Sanato'],
    itinerary: [
      { day: 1, title: 'TP.HCM - Phú Quốc', desc: 'Bay đến Phú Quốc, check-in resort. Chiều tự do khám phá.' },
      { day: 2, title: 'Khám phá đảo', desc: 'Tham quan VinWonders, Bãi Sao, Grand World.' },
      { day: 3, title: 'Phú Quốc - TP.HCM', desc: 'Tự do mua sắm đặc sản. Chiều bay về TP.HCM.' },
    ],
    policies: { cancel: 'Hủy trước 7 ngày: hoàn 100%. Hủy trước 3 ngày: hoàn 50%.', includes: 'Vé máy bay, resort 4*, ăn sáng, vé tham quan.', excludes: 'Chi phí cá nhân, tip.' },
  },
  {
    id: 3, name: 'Sapa - Fansipan - Bản Cát Cát', slug: 'sapa-fansipan',
    category: 'domestic', location: 'Sapa', duration: 3,
    priceAdult: 3990000, priceChild: 2590000, priceInfant: 300000,
    maxSlots: 20, bookedSlots: 15, rating: 4.7, reviewCount: 134,
    departureDate: '2026-06-18', departureDates: ['2026-06-18','2026-07-02'],
    thumbnail: 'https://images.unsplash.com/photo-1528127269322-539801943592?w=600&h=400&fit=crop',
    images: ['https://images.unsplash.com/photo-1528127269322-539801943592?w=800&h=500&fit=crop'],
    description: 'Chinh phục nóc nhà Đông Dương, ngắm ruộng bậc thang tuyệt đẹp và trải nghiệm văn hóa dân tộc.',
    highlights: ['Đỉnh Fansipan', 'Bản Cát Cát', 'Ruộng bậc thang', 'Chợ đêm Sapa'],
    itinerary: [
      { day: 1, title: 'Hà Nội - Sapa', desc: 'Di chuyển lên Sapa, chiều tham quan bản Cát Cát.' },
      { day: 2, title: 'Fansipan', desc: 'Chinh phục đỉnh Fansipan bằng cáp treo, tham quan chùa.' },
      { day: 3, title: 'Sapa - Hà Nội', desc: 'Tham quan chợ Sapa, mua đặc sản. Chiều về Hà Nội.' },
    ],
    policies: { cancel: 'Hủy trước 5 ngày: hoàn 100%.', includes: 'Xe giường nằm, khách sạn 3*, ăn theo CT.', excludes: 'Vé cáp treo Fansipan, chi phí cá nhân.' },
  },
  {
    id: 4, name: 'Bangkok - Pattaya Thailand', slug: 'bangkok-pattaya',
    category: 'international', location: 'Thái Lan', duration: 5,
    priceAdult: 8990000, priceChild: 6990000, priceInfant: 800000,
    maxSlots: 35, bookedSlots: 28, rating: 4.5, reviewCount: 210,
    departureDate: '2026-07-01', departureDates: ['2026-07-01','2026-07-15','2026-08-01'],
    thumbnail: 'https://images.unsplash.com/photo-1508009603885-50cf7c579365?w=600&h=400&fit=crop',
    images: ['https://images.unsplash.com/photo-1508009603885-50cf7c579365?w=800&h=500&fit=crop'],
    description: 'Khám phá đất nước chùa Vàng với các ngôi đền lộng lẫy, ẩm thực đường phố và giải trí sôi động.',
    highlights: ['Hoàng cung Bangkok', 'Pattaya Beach', 'Chợ nổi', 'Show Alcazar'],
    itinerary: [
      { day: 1, title: 'TP.HCM - Bangkok', desc: 'Bay đến Bangkok, nhận phòng khách sạn.' },
      { day: 2, title: 'Bangkok City Tour', desc: 'Tham quan Hoàng cung, Wat Pho, Wat Arun.' },
      { day: 3, title: 'Bangkok - Pattaya', desc: 'Di chuyển đến Pattaya, tham quan đảo san hô.' },
      { day: 4, title: 'Pattaya', desc: 'Tự do tắm biển hoặc tham quan Nong Nooch Garden.' },
      { day: 5, title: 'Bangkok - TP.HCM', desc: 'Mua sắm tại Platinum Mall. Chiều bay về.' },
    ],
    policies: { cancel: 'Hủy trước 10 ngày: hoàn 80%.', includes: 'Vé máy bay, khách sạn 4*, visa, ăn theo CT.', excludes: 'Chi phí cá nhân, tip HDV.' },
  },
  {
    id: 5, name: 'Hạ Long Bay - Kỳ Quan Thiên Nhiên', slug: 'ha-long-bay',
    category: 'domestic', location: 'Quảng Ninh', duration: 2,
    priceAdult: 2990000, priceChild: 1990000, priceInfant: 200000,
    maxSlots: 40, bookedSlots: 35, rating: 4.9, reviewCount: 287,
    departureDate: '2026-06-10', departureDates: ['2026-06-10','2026-06-17','2026-06-24'],
    thumbnail: 'https://images.unsplash.com/photo-1528127269322-539801943592?w=600&h=400&fit=crop',
    images: ['https://images.unsplash.com/photo-1528127269322-539801943592?w=800&h=500&fit=crop'],
    description: 'Du thuyền trên Vịnh Hạ Long - Di sản thiên nhiên thế giới UNESCO.',
    highlights: ['Du thuyền 5 sao', 'Hang Sửng Sốt', 'Chèo kayak', 'Ngắm hoàng hôn'],
    itinerary: [
      { day: 1, title: 'Hà Nội - Hạ Long', desc: 'Lên du thuyền, thăm hang Sửng Sốt, chèo kayak.' },
      { day: 2, title: 'Hạ Long - Hà Nội', desc: 'Tập Tai Chi, ăn brunch trên thuyền. Về Hà Nội.' },
    ],
    policies: { cancel: 'Hủy trước 3 ngày: hoàn 100%.', includes: 'Du thuyền, ăn uống trên thuyền, kayak.', excludes: 'Di chuyển Hà Nội - Hạ Long.' },
  },
  {
    id: 6, name: 'Seoul - Nami - Everland Hàn Quốc', slug: 'seoul-han-quoc',
    category: 'international', location: 'Hàn Quốc', duration: 5,
    priceAdult: 12990000, priceChild: 9990000, priceInfant: 1000000,
    maxSlots: 30, bookedSlots: 20, rating: 4.7, reviewCount: 165,
    departureDate: '2026-07-10', departureDates: ['2026-07-10','2026-08-05'],
    thumbnail: 'https://images.unsplash.com/photo-1534274988757-a28bf1a57c17?w=600&h=400&fit=crop',
    images: ['https://images.unsplash.com/photo-1534274988757-a28bf1a57c17?w=800&h=500&fit=crop'],
    description: 'Khám phá xứ sở Kim Chi với cung điện cổ, đảo Nami lãng mạn và công viên Everland.',
    highlights: ['Gyeongbokgung', 'Đảo Nami', 'Everland', 'Myeongdong Shopping'],
    itinerary: [
      { day: 1, title: 'TP.HCM - Seoul', desc: 'Bay đến Incheon, nhận phòng.' },
      { day: 2, title: 'Seoul City', desc: 'Tham quan Gyeongbokgung, Bukchon Hanok Village.' },
      { day: 3, title: 'Nami - Petite France', desc: 'Tham quan đảo Nami, làng Pháp.' },
      { day: 4, title: 'Everland', desc: 'Cả ngày vui chơi tại Everland.' },
      { day: 5, title: 'Seoul - TP.HCM', desc: 'Mua sắm Myeongdong, bay về TP.HCM.' },
    ],
    policies: { cancel: 'Hủy trước 14 ngày: hoàn 80%.', includes: 'Vé máy bay, khách sạn 4*, visa, ăn theo CT.', excludes: 'Chi phí cá nhân.' },
  },
];

export const bookingStatuses = {
  PENDING: { label: 'Chờ xác nhận', color: 'warning' },
  CONFIRMED: { label: 'Đã xác nhận', color: 'primary' },
  ONGOING: { label: 'Đang diễn ra', color: 'success' },
  COMPLETED: { label: 'Hoàn thành', color: 'success' },
  CANCELLED: { label: 'Đã hủy', color: 'danger' },
};

export const refundStatuses = {
  PENDING: { label: 'Chờ xử lý', color: 'warning' },
  APPROVED: { label: 'Đã hoàn tiền', color: 'success' },
  REJECTED: { label: 'Từ chối', color: 'danger' },
};

export const mockBookings = [
  { id: 'BK001', tourId: 1, tourName: 'Đà Nẵng - Hội An - Bà Nà Hills', status: 'CONFIRMED', departureDate: '2026-06-15', totalPrice: 17970000, adults: 2, children: 1, infants: 0, createdAt: '2026-05-01', customerName: 'Nguyễn Văn A', customerEmail: 'nguyenvana@email.com', customerPhone: '0901234567' },
  { id: 'BK002', tourId: 2, tourName: 'Phú Quốc - Đảo Ngọc', status: 'PENDING', departureDate: '2026-06-20', totalPrice: 9180000, adults: 2, children: 0, infants: 0, createdAt: '2026-05-03', customerName: 'Trần Thị B', customerEmail: 'tranthib@email.com', customerPhone: '0912345678' },
  { id: 'BK003', tourId: 4, tourName: 'Bangkok - Pattaya', status: 'COMPLETED', departureDate: '2026-04-01', totalPrice: 26970000, adults: 3, children: 0, infants: 0, createdAt: '2026-03-15', customerName: 'Lê Văn C', customerEmail: 'levanc@email.com', customerPhone: '0923456789' },
  { id: 'BK004', tourId: 5, tourName: 'Hạ Long Bay', status: 'CANCELLED', departureDate: '2026-05-10', totalPrice: 5980000, adults: 2, children: 0, infants: 0, createdAt: '2026-04-20', customerName: 'Phạm Thị D', customerEmail: 'phamthid@email.com', customerPhone: '0934567890' },
];

export const mockStaff = [
  { id: 1, name: 'Nguyễn Admin', email: 'admin@tourdulich.vn', role: 'admin', status: 'active', createdAt: '2025-01-01' },
  { id: 2, name: 'Trần Staff', email: 'staff1@tourdulich.vn', role: 'staff', status: 'active', createdAt: '2025-03-15' },
  { id: 3, name: 'Lê Support', email: 'staff2@tourdulich.vn', role: 'staff', status: 'locked', createdAt: '2025-06-20' },
];

export const mockAuditLogs = [
  { id: 1, user: 'Trần Staff', action: 'Xác nhận booking BK001', timestamp: '2026-05-07 10:30:00', type: 'booking' },
  { id: 2, user: 'Nguyễn Admin', action: 'Tạo tour mới: Đà Lạt 3N2Đ', timestamp: '2026-05-07 09:15:00', type: 'tour' },
  { id: 3, user: 'Trần Staff', action: 'Duyệt hoàn tiền BK004', timestamp: '2026-05-06 16:45:00', type: 'refund' },
  { id: 4, user: 'Nguyễn Admin', action: 'Khóa tài khoản Lê Support', timestamp: '2026-05-06 14:00:00', type: 'system' },
];

export const revenueData = [
  { month: 'T1', revenue: 45000000, bookings: 12 },
  { month: 'T2', revenue: 52000000, bookings: 15 },
  { month: 'T3', revenue: 68000000, bookings: 20 },
  { month: 'T4', revenue: 81000000, bookings: 25 },
  { month: 'T5', revenue: 95000000, bookings: 30 },
  { month: 'T6', revenue: 120000000, bookings: 42 },
];
