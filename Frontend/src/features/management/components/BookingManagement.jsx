import { Search, CheckCircle, XCircle, Download, FileText } from 'lucide-react';
import { useBookingManagement } from '@hooks/useAdmin';
import { TableSkeleton } from '@components/common/Skeleton/Skeleton';
import { exportToExcel, exportToPDF } from '@utils/exportUtils';
import toast from 'react-hot-toast';

const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';

const bookingColumns = [
  { key: 'id', label: 'Mã đơn' },
  { key: 'customerName', label: 'Khách hàng' },
  { key: 'customerPhone', label: 'Số điện thoại' },
  { key: 'tourName', label: 'Tour' },
  { key: 'departureDate', label: 'Ngày đi', format: (v) => new Date(v).toLocaleDateString('vi-VN') },
  { key: 'totalPrice', label: 'Tổng tiền', format: (v) => formatPrice(v) },
  { key: 'status', label: 'Trạng thái' },
  { key: 'createdAt', label: 'Ngày tạo' },
];

export default function BookingManagement() {
  const { filter, setFilter, search, setSearch, loading, updateStatus, filtered, bookingStatuses } = useBookingManagement();

  const handleExportExcel = () => {
    exportToExcel(filtered, bookingColumns, 'DanhSachBooking');
    toast.success('Đã xuất file Excel');
  };

  const handleExportPDF = () => {
    exportToPDF(filtered, bookingColumns, 'Danh sách Booking');
  };

  return (
    <div className="admin-page">
      <div className="admin-toolbar" style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '1.5rem', flexWrap: 'wrap', gap: '1rem' }}>
        <div style={{ display: 'flex', gap: '1rem' }}>
          <div className="search-box" style={{ position: 'relative', width: '260px' }}>
            <Search size={18} style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--gray-400)' }} />
            <input 
              type="text" 
              className="form-input" 
              placeholder="Tìm mã đơn, tên khách..." 
              style={{ paddingLeft: '2.5rem' }}
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>
          <select className="form-select" value={filter} onChange={(e) => setFilter(e.target.value)} style={{ width: '180px' }}>
            <option value="ALL">Tất cả trạng thái</option>
            {Object.entries(bookingStatuses).map(([k, v]) => (
              <option key={k} value={k}>{v.label}</option>
            ))}
          </select>
        </div>
        <div style={{ display: 'flex', gap: '0.5rem' }}>
          <button className="btn btn-secondary btn-sm" onClick={handleExportExcel}>
            <Download size={16} /> Excel
          </button>
          <button className="btn btn-secondary btn-sm" onClick={handleExportPDF}>
            <FileText size={16} /> PDF
          </button>
        </div>
      </div>

      {loading ? (
        <TableSkeleton rows={5} cols={7} />
      ) : (
        <div className="card">
          <div className="table-responsive">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>Mã đơn</th>
                  <th>Khách hàng</th>
                  <th>Tour & Ngày đi</th>
                  <th>Số lượng</th>
                  <th>Tổng tiền</th>
                  <th>Trạng thái</th>
                  <th style={{ textAlign: 'right' }}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(booking => (
                  <tr key={booking.id}>
                    <td><strong>#{booking.id}</strong><div style={{ fontSize: '0.75rem', color: 'var(--gray-500)', marginTop: '0.25rem' }}>{booking.createdAt}</div></td>
                    <td>
                      <div style={{ fontWeight: 600 }}>{booking.customerName}</div>
                      <div style={{ fontSize: '0.75rem', color: 'var(--gray-500)' }}>{booking.customerPhone}</div>
                    </td>
                    <td>
                      <div style={{ maxWidth: '200px', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{booking.tourName}</div>
                      <div style={{ fontSize: '0.75rem', color: 'var(--primary-600)' }}>{new Date(booking.departureDate).toLocaleDateString('vi-VN')}</div>
                    </td>
                    <td>{booking.adults + booking.children + booking.infants} người</td>
                    <td><strong>{formatPrice(booking.totalPrice)}</strong></td>
                    <td><span className={`badge badge-${bookingStatuses[booking.status].color}`}>{bookingStatuses[booking.status].label}</span></td>
                    <td>
                      <div style={{ display: 'flex', gap: '0.5rem', justifyContent: 'flex-end' }}>
                        {booking.status === 'PENDING' && (
                          <>
                            <button className="btn btn-icon btn-ghost" style={{ color: 'var(--success-600)' }} onClick={() => updateStatus(booking.id, 'CONFIRMED')} title="Xác nhận"><CheckCircle size={18} /></button>
                            <button className="btn btn-icon btn-ghost" style={{ color: 'var(--danger-600)' }} onClick={() => updateStatus(booking.id, 'CANCELLED')} title="Hủy"><XCircle size={18} /></button>
                          </>
                        )}
                        <button className="btn btn-sm btn-secondary">Chi tiết</button>
                      </div>
                    </td>
                  </tr>
                ))}
                {filtered.length === 0 && (
                  <tr><td colSpan="7" style={{ textAlign: 'center', padding: '3rem' }}>Không có đơn hàng nào</td></tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
