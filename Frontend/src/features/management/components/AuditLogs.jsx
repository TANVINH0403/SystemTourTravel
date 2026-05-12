import { Search, ShieldAlert, CalendarClock, Settings, DollarSign, Download, FileText } from 'lucide-react';
import { useAuditLogs } from '@hooks/useAdmin';
import { TableSkeleton } from '@components/common/Skeleton/Skeleton';
import { exportToExcel, exportToPDF } from '@utils/exportUtils';
import toast from 'react-hot-toast';

const auditColumns = [
  { key: 'id', label: 'ID' },
  { key: 'user', label: 'Người dùng' },
  { key: 'action', label: 'Hành động' },
  { key: 'type', label: 'Phân loại', format: (v) => v.toUpperCase() },
  { key: 'timestamp', label: 'Thời gian' },
];

export default function AuditLogs() {
  const { search, setSearch, typeFilter, setTypeFilter, loading, filtered } = useAuditLogs();

  const getIcon = (type) => {
    switch(type) {
      case 'booking': return <CalendarClock size={16} className="text-primary-600" />;
      case 'refund': return <DollarSign size={16} className="text-warning-600" />;
      case 'system': return <ShieldAlert size={16} className="text-danger-600" />;
      case 'tour': return <Settings size={16} className="text-success-600" />;
      default: return <Settings size={16} />;
    }
  };

  const handleExportExcel = () => {
    exportToExcel(filtered, auditColumns, 'NhatKyHoatDong');
    toast.success('Đã xuất file Excel');
  };

  const handleExportPDF = () => {
    exportToPDF(filtered, auditColumns, 'Nhật ký Hoạt động Hệ thống');
  };

  return (
    <div className="admin-page">
      <div className="admin-toolbar" style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '1.5rem', flexWrap: 'wrap', gap: '1rem' }}>
        <div style={{ display: 'flex', gap: '1rem' }}>
          <div className="search-box" style={{ position: 'relative', width: '300px' }}>
            <Search size={18} style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--gray-400)' }} />
            <input 
              type="text" 
              className="form-input" 
              placeholder="Tìm theo người dùng, hành động..." 
              style={{ paddingLeft: '2.5rem' }}
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>
          <select className="form-select" value={typeFilter} onChange={(e) => setTypeFilter(e.target.value)} style={{ width: '180px' }}>
            <option value="ALL">Tất cả loại sự kiện</option>
            <option value="booking">Quản lý Booking</option>
            <option value="tour">Quản lý Tour</option>
            <option value="refund">Hoàn tiền</option>
            <option value="system">Hệ thống</option>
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
        <TableSkeleton rows={5} cols={5} />
      ) : (
        <div className="card">
          <div className="table-responsive">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Người dùng</th>
                  <th>Hành động</th>
                  <th>Phân loại</th>
                  <th>Thời gian</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(log => (
                  <tr key={log.id}>
                    <td style={{ color: 'var(--gray-500)', fontSize: '0.8125rem' }}>#{log.id}</td>
                    <td><strong>{log.user}</strong></td>
                    <td>{log.action}</td>
                    <td>
                      <span style={{ display: 'inline-flex', alignItems: 'center', gap: '0.375rem', fontSize: '0.8125rem', padding: '0.25rem 0.625rem', background: 'var(--gray-100)', borderRadius: 'var(--radius-full)' }}>
                        {getIcon(log.type)} {log.type.toUpperCase()}
                      </span>
                    </td>
                    <td><span style={{ fontSize: '0.875rem', color: 'var(--gray-600)' }}>{log.timestamp}</span></td>
                  </tr>
                ))}
                {filtered.length === 0 && (
                  <tr><td colSpan="5" style={{ textAlign: 'center', padding: '3rem' }}>Không tìm thấy nhật ký nào</td></tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
