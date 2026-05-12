import { Search, CheckCircle, XCircle, Download, FileText } from 'lucide-react';
import { useRefundManagement } from '@hooks/useAdmin';
import { TableSkeleton } from '@components/common/Skeleton/Skeleton';
import { exportToExcel, exportToPDF } from '@utils/exportUtils';
import toast from 'react-hot-toast';

const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';

const refundColumns = [
  { key: 'id', label: 'Mã YC' },
  { key: 'bookingId', label: 'Mã Booking' },
  { key: 'customer', label: 'Khách hàng' },
  { key: 'amount', label: 'Số tiền hoàn', format: (v) => formatPrice(v) },
  { key: 'reason', label: 'Lý do' },
  { key: 'requestDate', label: 'Ngày yêu cầu', format: (v) => new Date(v).toLocaleDateString('vi-VN') },
  { key: 'status', label: 'Trạng thái' },
];

export default function RefundManagement() {
  const { filter, setFilter, loading, handleRefund, filtered, refundStatuses } = useRefundManagement();

  const handleExportExcel = () => {
    exportToExcel(filtered, refundColumns, 'DanhSachHoanTien');
    toast.success('Đã xuất file Excel');
  };

  const handleExportPDF = () => {
    exportToPDF(filtered, refundColumns, 'Danh sách Yêu cầu Hoàn tiền');
  };

  return (
    <div className="admin-page">
      <div className="admin-toolbar" style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '1.5rem', gap: '1rem' }}>
        <select className="form-select" value={filter} onChange={(e) => setFilter(e.target.value)} style={{ width: '200px' }}>
          <option value="ALL">Tất cả yêu cầu</option>
          {Object.entries(refundStatuses).map(([k, v]) => (
            <option key={k} value={k}>{v.label}</option>
          ))}
        </select>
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
        <TableSkeleton rows={4} cols={8} />
      ) : (
        <div className="card">
          <div className="table-responsive">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>Mã YC</th>
                  <th>Mã Booking</th>
                  <th>Khách hàng</th>
                  <th>Số tiền hoàn</th>
                  <th>Lý do</th>
                  <th>Ngày yêu cầu</th>
                  <th>Trạng thái</th>
                  <th style={{ textAlign: 'right' }}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(refund => (
                  <tr key={refund.id}>
                    <td><strong>#{refund.id}</strong></td>
                    <td><span style={{ color: 'var(--primary-600)', cursor: 'pointer' }}>#{refund.bookingId}</span></td>
                    <td>{refund.customer}</td>
                    <td><strong style={{ color: 'var(--accent-600)' }}>{formatPrice(refund.amount)}</strong></td>
                    <td style={{ maxWidth: '250px' }}><p style={{ fontSize: '0.8125rem', margin: 0, display: '-webkit-box', WebkitLineClamp: 2, WebkitBoxOrient: 'vertical', overflow: 'hidden' }}>{refund.reason}</p></td>
                    <td>{new Date(refund.requestDate).toLocaleDateString('vi-VN')}</td>
                    <td><span className={`badge badge-${refundStatuses[refund.status].color}`}>{refundStatuses[refund.status].label}</span></td>
                    <td>
                      <div style={{ display: 'flex', gap: '0.5rem', justifyContent: 'flex-end' }}>
                        {refund.status === 'PENDING' ? (
                          <>
                            <button className="btn btn-sm btn-ghost" style={{ color: 'var(--success-600)', fontWeight: 600 }} onClick={() => handleRefund(refund.id, 'APPROVED')}><CheckCircle size={16} /> Duyệt</button>
                            <button className="btn btn-sm btn-ghost" style={{ color: 'var(--danger-600)', fontWeight: 600 }} onClick={() => handleRefund(refund.id, 'REJECTED')}><XCircle size={16} /> Từ chối</button>
                          </>
                        ) : (
                          <button className="btn btn-sm btn-secondary">Chi tiết</button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
                {filtered.length === 0 && (
                  <tr><td colSpan="8" style={{ textAlign: 'center', padding: '3rem' }}>Không có yêu cầu hoàn tiền nào</td></tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
