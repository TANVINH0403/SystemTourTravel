import { useState, useEffect } from 'react';
import { motion } from 'framer-motion';
import { Users, Map, DollarSign, Calendar, TrendingUp, Download, FileText } from 'lucide-react';
import { revenueData, mockBookings } from '../../data/mockData';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, BarChart, Bar } from 'recharts';
import { StatCardSkeleton, TableSkeleton } from '@components/common/Skeleton/Skeleton';
import { Skeleton } from '@components/common/Skeleton/Skeleton';
import { exportToExcel, exportToPDF } from '@utils/exportUtils';
import toast from 'react-hot-toast';
import '@pages/dashboard/AdminDashboard.css';

const recentBookingColumns = [
  { key: 'id', label: 'Mã đơn' },
  { key: 'customerName', label: 'Khách hàng' },
  { key: 'tourName', label: 'Tour' },
  { key: 'departureDate', label: 'Ngày đi', format: (v) => new Date(v).toLocaleDateString('vi-VN') },
  { key: 'status', label: 'Trạng thái' },
  { key: 'totalPrice', label: 'Tổng tiền', format: (v) => v.toLocaleString('vi-VN') + 'đ' },
];

export default function AdminDashboard() {
  const [loading, setLoading] = useState(true);
  const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';

  useEffect(() => {
    const timer = setTimeout(() => setLoading(false), 1000);
    return () => clearTimeout(timer);
  }, []);

  if (loading) {
    return (
      <div className="admin-dashboard">
        <StatCardSkeleton count={4} />
        <div className="dashboard-charts" style={{ marginTop: '1.5rem' }}>
          <div className="chart-card card"><Skeleton variant="rect" width="100%" height="280px" /></div>
          <div className="chart-card card"><Skeleton variant="rect" width="100%" height="280px" /></div>
        </div>
        <div style={{ marginTop: '1.5rem' }}>
          <TableSkeleton rows={4} cols={6} />
        </div>
      </div>
    );
  }

  return (
    <div className="admin-dashboard">
      <div className="dashboard-stats">
        <motion.div className="stat-card" initial={{ opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }}>
          <div className="stat-icon" style={{ background: 'var(--primary-100)', color: 'var(--primary-600)' }}><DollarSign size={24} /></div>
          <div>
            <span className="stat-label">Doanh thu tháng này</span>
            <strong className="stat-value">{formatPrice(120000000)}</strong>
            <span className="stat-trend success"><TrendingUp size={14} /> +15.5% so với tháng trước</span>
          </div>
        </motion.div>
        
        <motion.div className="stat-card" initial={{ opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: 0.1 }}>
          <div className="stat-icon" style={{ background: 'var(--success-50)', color: 'var(--success-600)' }}><Calendar size={24} /></div>
          <div>
            <span className="stat-label">Booking mới</span>
            <strong className="stat-value">42</strong>
            <span className="stat-trend success"><TrendingUp size={14} /> +8.2%</span>
          </div>
        </motion.div>
        
        <motion.div className="stat-card" initial={{ opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: 0.2 }}>
          <div className="stat-icon" style={{ background: 'var(--warning-50)', color: 'var(--warning-600)' }}><Map size={24} /></div>
          <div>
            <span className="stat-label">Tour đang hoạt động</span>
            <strong className="stat-value">15</strong>
            <span className="stat-trend text-muted">Không đổi</span>
          </div>
        </motion.div>
        
        <motion.div className="stat-card" initial={{ opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: 0.3 }}>
          <div className="stat-icon" style={{ background: 'var(--accent-50)', color: 'var(--accent-600)' }}><Users size={24} /></div>
          <div>
            <span className="stat-label">Khách hàng mới</span>
            <strong className="stat-value">128</strong>
            <span className="stat-trend success"><TrendingUp size={14} /> +24%</span>
          </div>
        </motion.div>
      </div>

      <div className="dashboard-charts">
        <div className="chart-card card">
          <h3 className="chart-title">Biểu đồ doanh thu (6 tháng)</h3>
          <div className="chart-container">
            <ResponsiveContainer width="100%" height="100%">
              <LineChart data={revenueData}>
                <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#e2e8f0" />
                <XAxis dataKey="month" axisLine={false} tickLine={false} />
                <YAxis tickFormatter={(val) => (val / 1000000) + 'tr'} axisLine={false} tickLine={false} />
                <Tooltip formatter={(value) => formatPrice(value)} />
                <Line type="monotone" dataKey="revenue" stroke="var(--primary-500)" strokeWidth={3} dot={{ r: 4, strokeWidth: 2 }} activeDot={{ r: 6 }} />
              </LineChart>
            </ResponsiveContainer>
          </div>
        </div>

        <div className="chart-card card">
          <h3 className="chart-title">Lượng Booking</h3>
          <div className="chart-container">
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={revenueData}>
                <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#e2e8f0" />
                <XAxis dataKey="month" axisLine={false} tickLine={false} />
                <YAxis axisLine={false} tickLine={false} />
                <Tooltip />
                <Bar dataKey="bookings" fill="var(--accent-400)" radius={[4, 4, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        </div>
      </div>

      <div className="card recent-bookings">
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '1.25rem 1.5rem', borderBottom: '1px solid var(--gray-100)' }}>
          <h3 className="chart-title" style={{ margin: 0, padding: 0, borderBottom: 'none' }}>Booking gần đây</h3>
          <div style={{ display: 'flex', gap: '0.5rem' }}>
            <button className="btn btn-secondary btn-sm" onClick={() => { exportToExcel(mockBookings, recentBookingColumns, 'BookingGanDay'); toast.success('Đã xuất Excel'); }}>
              <Download size={14} /> Excel
            </button>
            <button className="btn btn-secondary btn-sm" onClick={() => exportToPDF(mockBookings, recentBookingColumns, 'Booking Gần Đây')}>
              <FileText size={14} /> PDF
            </button>
          </div>
        </div>
        <div className="table-responsive">
          <table className="admin-table">
            <thead>
              <tr>
                <th>Mã đơn</th>
                <th>Khách hàng</th>
                <th>Tour</th>
                <th>Ngày đi</th>
                <th>Trạng thái</th>
                <th>Tổng tiền</th>
              </tr>
            </thead>
            <tbody>
              {mockBookings.slice(0, 4).map(b => (
                <tr key={b.id}>
                  <td><strong>#{b.id}</strong></td>
                  <td>
                    <div>{b.customerName}</div>
                    <div style={{ fontSize: '0.75rem', color: 'var(--gray-500)' }}>{b.customerPhone}</div>
                  </td>
                  <td>{b.tourName}</td>
                  <td>{new Date(b.departureDate).toLocaleDateString('vi-VN')}</td>
                  <td><span className={`badge badge-${b.status === 'CONFIRMED' || b.status === 'COMPLETED' ? 'success' : b.status === 'PENDING' ? 'warning' : 'danger'}`}>{b.status}</span></td>
                  <td><strong>{formatPrice(b.totalPrice)}</strong></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
