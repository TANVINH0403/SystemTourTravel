import { useState, useMemo } from 'react';
import { Plus, Search, User, Lock, Unlock, Edit, Download, FileText } from 'lucide-react';
import { TableSkeleton } from '@components/common/Skeleton/Skeleton';
import { exportToExcel, exportToPDF } from '@utils/exportUtils';
import toast from 'react-hot-toast';

const customerColumns = [
  { key: 'name', label: 'Họ tên' },
  { key: 'email', label: 'Email' },
  { key: 'phone', label: 'Số điện thoại' },
  { key: 'createdAt', label: 'Ngày tham gia', format: (v) => new Date(v).toLocaleDateString('vi-VN') },
  { key: 'status', label: 'Trạng thái', format: (v) => v === 'active' ? 'Hoạt động' : 'Đã khóa' },
];

export default function CustomerManagement() {
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(false);
  
  const [customers, setCustomers] = useState([
    { id: 1, name: 'Nguyễn Văn A', email: 'nguyenvana@email.com', phone: '0901234567', status: 'active', createdAt: '2025-01-15' },
    { id: 2, name: 'Trần Thị B', email: 'tranthib@email.com', phone: '0912345678', status: 'active', createdAt: '2025-02-20' },
    { id: 3, name: 'Lê Văn C', email: 'levanc@email.com', phone: '0923456789', status: 'locked', createdAt: '2025-03-05' },
    { id: 4, name: 'Phạm Thị D', email: 'phamthid@email.com', phone: '0934567890', status: 'active', createdAt: '2025-04-10' },
  ]);

  const toggleStatus = (id, currentStatus) => {
    const newStatus = currentStatus === 'active' ? 'locked' : 'active';
    setCustomers(prev => prev.map(c => c.id === id ? { ...c, status: newStatus } : c));
    toast.success(`Đã ${newStatus === 'locked' ? 'khóa' : 'mở khóa'} tài khoản khách hàng`);
  };

  const filtered = useMemo(() =>
    customers.filter(c =>
      c.name.toLowerCase().includes(search.toLowerCase()) ||
      c.email.toLowerCase().includes(search.toLowerCase()) ||
      c.phone.includes(search)
    ),
    [customers, search]
  );

  const handleExportExcel = () => {
    exportToExcel(filtered, customerColumns, 'DanhSachKhachHang');
    toast.success('Đã xuất file Excel');
  };

  const handleExportPDF = () => {
    exportToPDF(filtered, customerColumns, 'Danh sách Khách hàng');
  };

  return (
    <div className="admin-page">
      <div className="admin-toolbar" style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '1.5rem' }}>
        <div className="search-box" style={{ position: 'relative', width: '300px' }}>
          <Search size={18} style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--gray-400)' }} />
          <input 
            type="text" 
            className="form-input" 
            placeholder="Tìm kiếm khách hàng..." 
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
          <button className="btn btn-primary"><Plus size={18} /> Thêm khách hàng</button>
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
                  <th>Số điện thoại</th>
                  <th>Ngày tham gia</th>
                  <th>Trạng thái</th>
                  <th style={{ textAlign: 'right' }}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(customer => (
                  <tr key={customer.id}>
                    <td>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem' }}>
                        <div className="avatar-circle" style={{ width: 36, height: 36 }}>{customer.name.split(' ').pop()[0]}</div>
                        <strong>{customer.name}</strong>
                      </div>
                    </td>
                    <td>{customer.email}</td>
                    <td>{customer.phone}</td>
                    <td>{new Date(customer.createdAt).toLocaleDateString('vi-VN')}</td>
                    <td>
                      <span className={`badge badge-${customer.status === 'active' ? 'success' : 'neutral'}`}>
                        {customer.status === 'active' ? 'Hoạt động' : 'Đã khóa'}
                      </span>
                    </td>
                    <td>
                      <div style={{ display: 'flex', gap: '0.5rem', justifyContent: 'flex-end' }}>
                        <button className="btn btn-icon btn-ghost" title="Sửa thông tin"><Edit size={16} /></button>
                        <button 
                          className="btn btn-icon btn-ghost" 
                          style={{ color: customer.status === 'active' ? 'var(--danger-500)' : 'var(--success-500)' }} 
                          onClick={() => toggleStatus(customer.id, customer.status)}
                          title={customer.status === 'active' ? 'Khóa tài khoản' : 'Mở khóa tài khoản'}
                        >
                          {customer.status === 'active' ? <Lock size={16} /> : <Unlock size={16} />}
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
                {filtered.length === 0 && (
                  <tr><td colSpan="6" style={{ textAlign: 'center', padding: '3rem' }}>Không tìm thấy khách hàng nào</td></tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
