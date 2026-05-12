import { useState } from 'react';
import { motion } from 'framer-motion';
import { Bell } from 'lucide-react';
import '@pages/account/Account.css';

export default function AccountSettingsPage() {
  const [notifications, setNotifications] = useState({
    email: true,
    sms: false,
    promo: true
  });

  return (
    <div className="account-page">
      <div className="container">
        <div className="account-header">
          <h1>Cài đặt thông báo</h1>
          <p>Quản lý cách bạn nhận thông báo từ chúng tôi</p>
        </div>

        <div style={{ display: 'flex', flexDirection: 'column', gap: '1.5rem' }}>
          {/* Notifications Section */}
          <motion.div 
            initial={{ opacity: 0, y: 20 }} 
            animate={{ opacity: 1, y: 0 }} 
            className="account-card"
            style={{ padding: '1.5rem' }}
          >
            <h2 style={{ fontSize: '1.125rem', fontWeight: 700, marginBottom: '1.25rem', display: 'flex', alignItems: 'center', gap: '0.5rem' }}>
              <Bell size={18} style={{ color: 'var(--primary-500)' }} /> Thông báo ứng dụng
            </h2>

            <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <div>
                  <strong style={{ fontSize: '0.875rem', color: 'var(--gray-800)' }}>Thông báo qua Email</strong>
                  <p style={{ fontSize: '0.75rem', color: 'var(--gray-500)' }}>Nhận cập nhật về đơn đặt tour và giao dịch qua email.</p>
                </div>
                <input type="checkbox" checked={notifications.email} onChange={() => setNotifications({...notifications, email: !notifications.email})} style={{ width: '1.25rem', height: '1.25rem' }} />
              </div>

              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <div>
                  <strong style={{ fontSize: '0.875rem', color: 'var(--gray-800)' }}>Thông báo qua SMS</strong>
                  <p style={{ fontSize: '0.75rem', color: 'var(--gray-500)' }}>Nhận mã OTP và cập nhật khẩn cấp qua tin nhắn.</p>
                </div>
                <input type="checkbox" checked={notifications.sms} onChange={() => setNotifications({...notifications, sms: !notifications.sms})} style={{ width: '1.25rem', height: '1.25rem' }} />
              </div>

              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <div>
                  <strong style={{ fontSize: '0.875rem', color: 'var(--gray-800)' }}>Thông báo khuyến mãi</strong>
                  <p style={{ fontSize: '0.75rem', color: 'var(--gray-500)' }}>Nhận thông tin về các chương trình ưu đãi và giảm giá.</p>
                </div>
                <input type="checkbox" checked={notifications.promo} onChange={() => setNotifications({...notifications, promo: !notifications.promo})} style={{ width: '1.25rem', height: '1.25rem' }} />
              </div>
            </div>
          </motion.div>
        </div>
      </div>
    </div>
  );
}
