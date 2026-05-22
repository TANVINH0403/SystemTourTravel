import { Plus, Search, Edit, Trash2, EyeOff, Download, FileText } from 'lucide-react';
import { useTourManagement } from '@hooks/useAdmin';
import { TableSkeleton } from '@components/common/Skeleton/Skeleton';
import { exportToExcel, exportToPDF } from '@utils/exportUtils';
import toast from 'react-hot-toast';

const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';

const tourColumns = [
  { key: 'name', label: 'Tên Tour' },
  { key: 'category', label: 'Phân loại', format: (v) => v === 'domestic' ? 'Trong nước' : 'Nước ngoài' },
  { key: 'duration', label: 'Thời gian', format: (v) => `${v} ngày` },
  { key: 'priceAdult', label: 'Giá (Người lớn)', format: (v) => formatPrice(v) },
  { key: 'maxSlots', label: 'Tổng chỗ' },
  { key: 'bookedSlots', label: 'Đã đặt' },
  { key: 'location', label: 'Địa điểm' },
];

import { useState } from 'react';
import ConfirmModal from '@components/common/ConfirmModal/ConfirmModal';

export default function TourManagement() {
  const { search, setSearch, loading, toggleVisibility, deleteTour, filtered } = useTourManagement();
  const [deleteId, setDeleteId] = useState(null);

  const handleExportExcel = () => {
    exportToExcel(filtered, tourColumns, 'DanhSachTour');
    toast.success('Đã xuất file Excel');
  };

  const handleExportPDF = () => {
    exportToPDF(filtered, tourColumns, 'Danh sách Tour Du Lịch');
  };

  const confirmDelete = () => {
    if (deleteId) {
      deleteTour(deleteId);
      setDeleteId(null);
    }
  };

  return (
    <div className="admin-page">
      <div className="admin-toolbar" style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '1.5rem', gap: '1rem', flexWrap: 'wrap' }}>
        <div className="search-box" style={{ position: 'relative', width: '300px' }}>
          <Search size={18} style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--gray-400)' }} />
          <input 
            type="text" 
            className="form-input" 
            placeholder="Tìm kiếm tour..." 
            style={{ paddingLeft: '2.5rem' }}
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
        <div style={{ display: 'flex', gap: '0.5rem' }}>
          <button className="btn btn-secondary btn-sm" onClick={handleExportExcel} title="Xuất Excel">
            <Download size={16} /> Excel
          </button>
          <button className="btn btn-secondary btn-sm" onClick={handleExportPDF} title="Xuất PDF">
            <FileText size={16} /> PDF
          </button>
          <button className="btn btn-primary"><Plus size={18} /> Thêm Tour Mới</button>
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
                  <th>Tên Tour</th>
                  <th>Phân loại</th>
                  <th>Thời gian</th>
                  <th>Giá (Người lớn)</th>
                  <th>Chỗ trống</th>
                  <th>Trạng thái</th>
                  <th style={{ textAlign: 'right' }}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(tour => (
                  <tr key={tour.id}>
                    <td>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem' }}>
                        <img src={tour.thumbnail} alt="" style={{ width: 48, height: 48, borderRadius: 8, objectFit: 'cover' }} />
                        <strong>{tour.name}</strong>
                      </div>
                    </td>
                    <td><span className={`badge badge-${tour.category === 'domestic' ? 'primary' : 'warning'}`}>{tour.category === 'domestic' ? 'Trong nước' : 'Nước ngoài'}</span></td>
                    <td>{tour.duration} ngày</td>
                    <td>{formatPrice(tour.priceAdult)}</td>
                    <td>{tour.maxSlots - tour.bookedSlots}/{tour.maxSlots}</td>
                    <td><span className="badge badge-success">Đang mở</span></td>
                    <td>
                      <div style={{ display: 'flex', gap: '0.5rem', justifyContent: 'flex-end' }}>
                        <button className="btn btn-icon btn-ghost" onClick={() => toggleVisibility(tour.id)} title="Ẩn/Hiện"><EyeOff size={16} /></button>
                        <button className="btn btn-icon btn-ghost" title="Sửa"><Edit size={16} /></button>
                        <button className="btn btn-icon btn-ghost" style={{ color: 'var(--danger-500)' }} onClick={() => setDeleteId(tour.id)} title="Xóa"><Trash2 size={16} /></button>
                      </div>
                    </td>
                  </tr>
                ))}
                {filtered.length === 0 && (
                  <tr><td colSpan="7" style={{ textAlign: 'center', padding: '3rem' }}>Không tìm thấy tour nào</td></tr>
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}

      <ConfirmModal 
        isOpen={!!deleteId} 
        onClose={() => setDeleteId(null)} 
        onConfirm={confirmDelete}
        title="Xác nhận xóa Tour"
        message="Bạn có chắc chắn muốn xóa tour du lịch này? Toàn bộ dữ liệu liên quan sẽ bị xóa và không thể khôi phục."
        confirmText="Xóa Tour"
        type="danger"
      />
    </div>
  );
}
