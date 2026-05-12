import { useState } from 'react';
import { createPortal } from 'react-dom';
import { motion } from 'framer-motion';
import { Calendar, MapPin, Eye, XCircle, Star, RotateCcw } from 'lucide-react';
import { mockBookings, bookingStatuses, refundStatuses } from '@/data/mockData';
import toast from 'react-hot-toast';
import '@pages/booking/MyBookings.css';

const fadeUp = { hidden: { opacity: 0, y: 16 }, show: { opacity: 1, y: 0 } };
const stagger = { hidden: {}, show: { transition: { staggerChildren: 0.08 } } };

export default function MyBookings() {
  const [statusFilter, setStatusFilter] = useState('ALL');
  const [bookings, setBookings] = useState(mockBookings);
  const [cancelModal, setCancelModal] = useState(null);
  const [cancelReason, setCancelReason] = useState('');
  const [reviewModal, setReviewModal] = useState(null);
  const [reviewRating, setReviewRating] = useState(5);
  const [reviewText, setReviewText] = useState('');

  const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';
  const filtered = statusFilter === 'ALL' ? bookings : bookings.filter(b => b.status === statusFilter);

  const handleCancel = (id) => {
    if (!cancelReason.trim()) { toast.error('Vui lòng nhập lý do hủy'); return; }
    setBookings(prev => prev.map(b => b.id === id ? { ...b, status: 'CANCELLED' } : b));
    setCancelModal(null);
    setCancelReason('');
    toast.success('Đã gửi yêu cầu hủy tour');
  };

  const handleReview = (id) => {
    toast.success('Cảm ơn bạn đã đánh giá!');
    setReviewModal(null);
    setReviewRating(5);
    setReviewText('');
  };

  return (
    <div className="mybookings-page">
      <div className="container">
        <h1 className="page-heading">Đơn hàng của tôi</h1>

        <div className="status-tabs">
          {[['ALL', 'Tất cả'], ...Object.entries(bookingStatuses).map(([k, v]) => [k, v.label])].map(([key, label]) => (
            <button key={key} className={`status-tab ${statusFilter === key ? 'active' : ''}`} onClick={() => setStatusFilter(key)}>{label}</button>
          ))}
        </div>

        <motion.div className="bookings-list" variants={stagger} initial="hidden" animate="show">
          {filtered.length === 0 && <div className="empty-state"><p>Không có đơn hàng nào</p></div>}
          {filtered.map(booking => {
            const st = bookingStatuses[booking.status];
            return (
              <motion.div key={booking.id} variants={fadeUp} className="booking-item card">
                <div className="bi-header">
                  <span className="bi-id">#{booking.id}</span>
                  <span className={`badge badge-${st.color}`}>{st.label}</span>
                </div>
                <div className="bi-body">
                  <div className="bi-info">
                    <h3>{booking.tourName}</h3>
                    <div className="bi-meta">
                      <span><Calendar size={14} /> {new Date(booking.departureDate).toLocaleDateString('vi-VN')}</span>
                      <span>{booking.adults} người lớn{booking.children > 0 ? `, ${booking.children} trẻ em` : ''}</span>
                    </div>
                  </div>
                  <div className="bi-price">{formatPrice(booking.totalPrice)}</div>
                </div>
                <div className="bi-actions">
                  {(booking.status === 'PENDING' || booking.status === 'CONFIRMED') && (
                    <button className="btn btn-sm btn-danger" onClick={() => setCancelModal(booking.id)}><XCircle size={14} /> Hủy tour</button>
                  )}
                  {booking.status === 'CANCELLED' && (
                    <button className="btn btn-sm btn-secondary" onClick={() => toast('Yêu cầu hoàn tiền đã được gửi')}><RotateCcw size={14} /> Yêu cầu hoàn tiền</button>
                  )}
                  {booking.status === 'COMPLETED' && (
                    <button className="btn btn-sm btn-accent" onClick={() => setReviewModal(booking.id)}><Star size={14} /> Đánh giá</button>
                  )}
                </div>
              </motion.div>
            );
          })}
        </motion.div>
      </div>

      {/* Cancel Modal */}
      {cancelModal && createPortal(
        <div className="modal-overlay" onClick={() => setCancelModal(null)}>
          <motion.div className="modal-content" onClick={e => e.stopPropagation()} initial={{ scale: 0.9, opacity: 0 }} animate={{ scale: 1, opacity: 1 }}>
            <h3>Hủy tour</h3>
            <p style={{ fontSize: '0.875rem', color: 'var(--gray-500)', margin: '0.5rem 0 1rem' }}>Vui lòng cho chúng tôi biết lý do hủy</p>
            <textarea className="form-textarea" rows={3} value={cancelReason} onChange={e => setCancelReason(e.target.value)} placeholder="Nhập lý do hủy tour..." />
            <div style={{ display: 'flex', gap: '0.75rem', marginTop: '1rem', justifyContent: 'flex-end' }}>
              <button className="btn btn-secondary" onClick={() => setCancelModal(null)}>Đóng</button>
              <button className="btn btn-danger" onClick={() => handleCancel(cancelModal)}>Xác nhận hủy</button>
            </div>
          </motion.div>
        </div>,
        document.body
      )}

      {/* Review Modal */}
      {reviewModal && createPortal(
        <div className="modal-overlay" onClick={() => setReviewModal(null)}>
          <motion.div className="modal-content" onClick={e => e.stopPropagation()} initial={{ scale: 0.9, opacity: 0 }} animate={{ scale: 1, opacity: 1 }}>
            <h3>Đánh giá tour</h3>
            <div className="stars" style={{ justifyContent: 'center', margin: '1rem 0', gap: '0.25rem' }}>
              {[1,2,3,4,5].map(s => (
                <Star key={s} size={28} className={`star ${s <= reviewRating ? 'filled' : ''}`} style={{ cursor: 'pointer' }} onClick={() => setReviewRating(s)} />
              ))}
            </div>
            <textarea className="form-textarea" rows={3} value={reviewText} onChange={e => setReviewText(e.target.value)} placeholder="Chia sẻ trải nghiệm của bạn..." />
            <div style={{ display: 'flex', gap: '0.75rem', marginTop: '1rem', justifyContent: 'flex-end' }}>
              <button className="btn btn-secondary" onClick={() => setReviewModal(null)}>Đóng</button>
              <button className="btn btn-accent" onClick={() => handleReview(reviewModal)}>Gửi đánh giá</button>
            </div>
          </motion.div>
        </div>,
        document.body
      )}
    </div>
  );
}
