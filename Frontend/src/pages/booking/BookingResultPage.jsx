import { useLocation, Link } from 'react-router-dom';
import { motion } from 'framer-motion';
import { CheckCircle, XCircle, ArrowRight } from 'lucide-react';

export default function BookingResultPage() {
  const { state } = useLocation();
  const success = state?.success;

  return (
    <div style={{ padding: '4rem 0', textAlign: 'center' }}>
      <div className="container" style={{ maxWidth: 560 }}>
        <motion.div initial={{ scale: 0.8, opacity: 0 }} animate={{ scale: 1, opacity: 1 }} transition={{ type: 'spring', stiffness: 200 }}>
          {success ? (
            <div className="card" style={{ padding: '3rem 2rem' }}>
              <CheckCircle size={64} style={{ color: 'var(--success-500)', margin: '0 auto 1rem' }} />
              <h2 style={{ fontSize: '1.5rem', marginBottom: '0.5rem' }}>Đặt tour thành công!</h2>
              <p style={{ color: 'var(--gray-500)', marginBottom: '0.5rem' }}>Mã đơn hàng: <strong>{state.bookingId}</strong></p>
              <p style={{ color: 'var(--gray-500)', marginBottom: '1.5rem' }}>Chúng tôi sẽ liên hệ xác nhận trong 24h. Vui lòng kiểm tra email.</p>
              <div style={{ display: 'flex', gap: '0.75rem', justifyContent: 'center' }}>
                <Link to="/my-bookings" className="btn btn-primary">Xem đơn hàng <ArrowRight size={16} /></Link>
                <Link to="/tours" className="btn btn-secondary">Tiếp tục mua tour</Link>
              </div>
            </div>
          ) : (
            <div className="card" style={{ padding: '3rem 2rem' }}>
              <XCircle size={64} style={{ color: 'var(--danger-500)', margin: '0 auto 1rem' }} />
              <h2 style={{ fontSize: '1.5rem', marginBottom: '0.5rem' }}>Thanh toán thất bại</h2>
              <p style={{ color: 'var(--gray-500)', marginBottom: '1.5rem' }}>Đã có lỗi xảy ra. Vui lòng thử lại hoặc liên hệ hỗ trợ.</p>
              <Link to="/tours" className="btn btn-primary">Thử lại</Link>
            </div>
          )}
        </motion.div>
      </div>
    </div>
  );
}
