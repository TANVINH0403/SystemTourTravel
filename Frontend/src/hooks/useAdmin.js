import { useState, useCallback, useMemo } from 'react';
import { tours as mockTours, mockBookings, mockStaff, mockAuditLogs, bookingStatuses, refundStatuses } from '@/data/mockData';
import toast from 'react-hot-toast';

/**
 * Hook for Tour Management - Admin
 */
export function useTourManagement() {
  const [tourList, setTourList] = useState(mockTours);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);

  // Simulate initial data loading
  useState(() => {
    const timer = setTimeout(() => setLoading(false), 800);
    return () => clearTimeout(timer);
  });

  const toggleVisibility = useCallback((id) => {
    toast.success('Đã cập nhật trạng thái tour');
  }, []);

  const deleteTour = useCallback((id) => {
    setTourList(prev => prev.filter(t => t.id !== id));
    toast.success('Đã xóa tour');
  }, []);

  const filtered = useMemo(() =>
    tourList.filter(t => t.name.toLowerCase().includes(search.toLowerCase())),
    [tourList, search]
  );

  return { tourList, search, setSearch, loading, toggleVisibility, deleteTour, filtered };
}

/**
 * Hook for Booking Management - Admin
 */
export function useBookingManagement() {
  const [bookings, setBookings] = useState(mockBookings);
  const [filter, setFilter] = useState('ALL');
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);

  useState(() => {
    const timer = setTimeout(() => setLoading(false), 800);
    return () => clearTimeout(timer);
  });

  const updateStatus = useCallback((id, newStatus) => {
    setBookings(prev => prev.map(b => b.id === id ? { ...b, status: newStatus } : b));
    toast.success(`Đã cập nhật trạng thái đơn ${id}`);
  }, []);

  const filtered = useMemo(() => {
    let result = filter === 'ALL' ? bookings : bookings.filter(b => b.status === filter);
    if (search) {
      result = result.filter(b =>
        b.id.toLowerCase().includes(search.toLowerCase()) ||
        b.customerName.toLowerCase().includes(search.toLowerCase())
      );
    }
    return result;
  }, [bookings, filter, search]);

  return { bookings, filter, setFilter, search, setSearch, loading, updateStatus, filtered, bookingStatuses };
}

/**
 * Hook for Staff Management - Admin
 */
export function useStaffManagement() {
  const [staffList, setStaffList] = useState(mockStaff);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);

  useState(() => {
    const timer = setTimeout(() => setLoading(false), 800);
    return () => clearTimeout(timer);
  });

  const toggleStatus = useCallback((id, currentStatus) => {
    const newStatus = currentStatus === 'active' ? 'locked' : 'active';
    setStaffList(prev => prev.map(s => s.id === id ? { ...s, status: newStatus } : s));
    toast.success(`Đã ${newStatus === 'locked' ? 'khóa' : 'mở khóa'} tài khoản`);
  }, []);

  const filtered = useMemo(() =>
    staffList.filter(s =>
      s.name.toLowerCase().includes(search.toLowerCase()) ||
      s.email.toLowerCase().includes(search.toLowerCase())
    ),
    [staffList, search]
  );

  return { staffList, search, setSearch, loading, toggleStatus, filtered };
}

/**
 * Hook for Refund Management - Admin
 */
export function useRefundManagement() {
  const mockRefunds = [
    { id: 'RF001', bookingId: 'BK004', customer: 'Phạm Thị D', amount: 5980000, reason: 'Có việc bận đột xuất, xin hủy trước 7 ngày', requestDate: '2026-05-05', status: 'PENDING' },
    { id: 'RF002', bookingId: 'BK005', customer: 'Hoàng Văn E', amount: 2500000, reason: 'Hủy tour do ốm', requestDate: '2026-05-02', status: 'APPROVED' },
    { id: 'RF003', bookingId: 'BK006', customer: 'Lê Thị F', amount: 4500000, reason: 'Bận công tác', requestDate: '2026-04-28', status: 'REJECTED' },
  ];

  const [refunds, setRefunds] = useState(mockRefunds);
  const [filter, setFilter] = useState('ALL');
  const [loading, setLoading] = useState(true);

  useState(() => {
    const timer = setTimeout(() => setLoading(false), 800);
    return () => clearTimeout(timer);
  });

  const handleRefund = useCallback((id, newStatus) => {
    setRefunds(prev => prev.map(r => r.id === id ? { ...r, status: newStatus } : r));
    toast.success(`Đã ${newStatus === 'APPROVED' ? 'duyệt' : 'từ chối'} hoàn tiền`);
  }, []);

  const filtered = useMemo(() =>
    filter === 'ALL' ? refunds : refunds.filter(r => r.status === filter),
    [refunds, filter]
  );

  return { refunds, filter, setFilter, loading, handleRefund, filtered, refundStatuses };
}

/**
 * Hook for Audit Logs - Admin
 */
export function useAuditLogs() {
  const [search, setSearch] = useState('');
  const [typeFilter, setTypeFilter] = useState('ALL');
  const [loading, setLoading] = useState(true);

  useState(() => {
    const timer = setTimeout(() => setLoading(false), 800);
    return () => clearTimeout(timer);
  });

  const filtered = useMemo(() =>
    mockAuditLogs.filter(log => {
      const matchSearch = log.user.toLowerCase().includes(search.toLowerCase()) || log.action.toLowerCase().includes(search.toLowerCase());
      const matchType = typeFilter === 'ALL' || log.type === typeFilter;
      return matchSearch && matchType;
    }),
    [search, typeFilter]
  );

  return { search, setSearch, typeFilter, setTypeFilter, loading, filtered };
}
