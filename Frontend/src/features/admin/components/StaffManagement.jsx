import { Plus, Search, Shield, Lock, Unlock, Edit, Download, FileText } from 'lucide-react';
import { useStaffManagement } from '@hooks/useAdmin';
import { TableSkeleton } from '@components/common/Skeleton/Skeleton';
import { exportToExcel, exportToPDF } from '@utils/exportUtils';
import { useAuth } from '@context/AuthContext';
import toast from 'react-hot-toast';

const staffColumns = [
  { key: 'name', label: 'Họ tên' },
  { key: 'email', label: 'Email' },
  { key: 'role', label: 'Vai trò', format: (v) => v === 'admin' ? 'Quản trị viên' : 'Nhân viên' },
  { key: 'status', label: 'Trạng thái', format: (v) => v === 'active' ? 'Hoạt động' : 'Đã khóa' },
  { key: 'createdAt', label: 'Ngày tạo', format: (v) => new Date(v).toLocaleDateString('vi-VN') },
];

export default function StaffManagement() {
  const { search, setSearch, loading, toggleStatus, filtered } = useStaffManagement();
  const { user } = useAuth();

  if (user?.role === 'staff') {
    return (
      <div className="admin-page" style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', height: '60vh', color: 'var(--gray-500)' }}>
        <Shield size={48} style={{ marginBottom: '1rem', color: 'var(--gray-300)' }} />
        <h2 style={{ fontSize: '1.5rem', fontWeight: 700, color: 'var(--gray-800)', marginBottom: '0.5rem' }}>Không có quyền truy cập</h2>
        <p>Bạn không có quyền xem trang này. Vui lòng liên hệ Quản trị viên.</p>
      </div>
    );
  }

  const handleExportExcel = () => {
    exportToExcel(filtered, staffColumns, 'DanhSachNhanVien');
    toast.success('Đã xuất file Excel');
  };

  const handleExportPDF = () => {
    exportToPDF(filtered, staffColumns, 'Danh sách Nhân viên');
  };

  return (
    <div className="admin-page">
      <div className="admin-toolbar" style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '1.5rem' }}>
        <div className="search-box" style={{ position: 'relative', width: '300px' }}>
          <Search size={18} style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--gray-400)' }} />
          <input 
            type="text" 
            className="form-input" 
            placeholder="Tìm kiếm nhân viên..." 
            style={{ paddingLeft: '2.5rem' }}
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
        <div style={{ display: 'flex', gap: '0.5rem' }}>
          <button className="btn btn-secondary btn-sm" onClick={handleExportExcel}>
            <Download size={16} /> Excel
          </button>
          <button className="btn btn-secondary btn-sm" onClick={handleExportPDF}>
            <FileText size={16} /> PDF
          </button>
          <button className="btn btn-primary"><Plus size={18} /> Thêm nhân viên</button>
        </div>
      </div>

      {loading ? (
        <TableSkeleton rows={4} cols={6} />
      ) : (
        <div className="card">
          <div className="table-responsive">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>Họ tên</th>
                  <th>Email</th>
                  <th>Vai trò (RBAC)</th>
                  <th>Ngày tạo</th>
                  <th>Trạng thái</th>
                  <th style={{ textAlign: 'right' }}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(staff => (
                  <tr key={staff.id}>
                    <td>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem' }}>
                        <div className="avatar-circle" style={{ width: 36, height: 36 }}>{staff.name.split(' ').pop()[0]}</div>
                        <strong>{staff.name}</strong>
                      </div>
                    </td>
                    <td>{staff.email}</td>
                    <td>
                      <span className={`badge badge-${staff.role === 'admin' ? 'danger' : 'primary'}`} style={{ display: 'inline-flex', alignItems: 'center', gap: '4px' }}>
                        <Shield size={12} /> {staff.role === 'admin' ? 'Quản trị viên' : 'Nhân viên'}
                      </span>
                    </td>
                    <td>{new Date(staff.createdAt).toLocaleDateString('vi-VN')}</td>
                    <td>
                      <span className={`badge badge-${staff.status === 'active' ? 'success' : 'neutral'}`}>
                        {staff.status === 'active' ? 'Hoạt động' : 'Đã khóa'}
                      </span>
                    </td>
                    <td>
                      <div style={{ display: 'flex', gap: '0.5rem', justifyContent: 'flex-end' }}>
                        <button className="btn btn-icon btn-ghost" title="Sửa quyền"><Edit size={16} /></button>
                        <button 
                          className="btn btn-icon btn-ghost" 
                          style={{ color: staff.status === 'active' ? 'var(--danger-500)' : 'var(--success-500)' }} 
                          onClick={() => toggleStatus(staff.id, staff.status)}
                          title={staff.status === 'active' ? 'Khóa tài khoản' : 'Mở khóa tài khoản'}
                        >
                          {staff.status === 'active' ? <Lock size={16} /> : <Unlock size={16} />}
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
                {filtered.length === 0 && (
                  <tr><td colSpan="6" style={{ textAlign: 'center', padding: '3rem' }}>Không tìm thấy nhân viên nào</td></tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
