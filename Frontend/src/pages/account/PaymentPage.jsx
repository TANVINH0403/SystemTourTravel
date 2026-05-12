import { motion } from 'framer-motion';
import { CreditCard, Plus, Trash2, Check, Shield } from 'lucide-react';
import toast from 'react-hot-toast';
import '@pages/account/Account.css';

export default function PaymentPage() {
  const savedCards = [
    { id: 1, type: 'visa', last4: '4242', expDate: '12/28', isDefault: true },
    { id: 2, type: 'mastercard', last4: '5555', expDate: '08/27', isDefault: false },
  ];

  const handleDelete = (id) => {
    toast.success('Đã xóa phương thức thanh toán');
  };

  const handleSetDefault = (id) => {
    toast.success('Đã đặt làm mặc định');
  };

  return (
    <div className="account-page">
      <div className="container">
        <div className="account-header">
          <h1>Thanh toán</h1>
          <p>Quản lý các phương thức thanh toán của bạn</p>
        </div>

        <div style={{ display: 'flex', flexDirection: 'column', gap: '1.5rem' }}>
          {/* Security Banner */}
          <div style={{ 
            background: 'var(--success-50)', 
            border: '1px solid var(--success-200)', 
            borderRadius: 'var(--radius-lg)',
            padding: '1rem',
            display: 'flex',
            gap: '0.75rem',
            alignItems: 'center'
          }}>
            <Shield size={24} style={{ color: 'var(--success-600)' }} />
            <div>
              <strong style={{ color: 'var(--success-800)', fontSize: '0.875rem' }}>Bảo mật 100%</strong>
              <p style={{ color: 'var(--success-700)', fontSize: '0.8125rem', marginTop: '0.125rem' }}>
                Thông tin thẻ của bạn được mã hóa và bảo mật theo tiêu chuẩn quốc tế. Chúng tôi không lưu trữ mã CVV của bạn.
              </p>
            </div>
          </div>

          <motion.div 
            initial={{ opacity: 0, y: 20 }} 
            animate={{ opacity: 1, y: 0 }} 
            className="account-card"
          >
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1.5rem' }}>
              <h2 style={{ fontSize: '1.125rem', fontWeight: 700 }}>Thẻ tín dụng / Ghi nợ</h2>
              <button className="btn btn-outline btn-sm" style={{ gap: '0.25rem' }}>
                <Plus size={14} /> Thêm thẻ mới
              </button>
            </div>

            <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
              {savedCards.map(card => (
                <div key={card.id} style={{ 
                  border: '1px solid var(--gray-100)', 
                  borderRadius: 'var(--radius-lg)',
                  padding: '1rem',
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                  background: card.isDefault ? 'var(--primary-50)' : '#fff',
                  borderColor: card.isDefault ? 'var(--primary-200)' : 'var(--gray-100)'
                }}>
                  <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
                    <div style={{ 
                      width: '48px', 
                      height: '32px', 
                      background: 'var(--gray-100)', 
                      borderRadius: '4px',
                      display: 'flex',
                      alignItems: 'center',
                      justifyContent: 'center',
                      fontSize: '0.75rem',
                      fontWeight: 700,
                      textTransform: 'uppercase',
                      color: 'var(--gray-600)'
                    }}>
                      {card.type}
                    </div>
                    <div>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '0.5rem' }}>
                        <strong style={{ fontSize: '0.875rem' }}>•••• •••• •••• {card.last4}</strong>
                        {card.isDefault && (
                          <span style={{ 
                            fontSize: '0.6875rem', 
                            background: 'var(--primary-100)', 
                            color: 'var(--primary-700)',
                            padding: '0.125rem 0.375rem',
                            borderRadius: 'var(--radius-sm)',
                            fontWeight: 600
                          }}>Mặc định</span>
                        )}
                      </div>
                      <p style={{ fontSize: '0.75rem', color: 'var(--gray-500)', marginTop: '0.125rem' }}>
                        Hết hạn: {card.expDate}
                      </p>
                    </div>
                  </div>

                  <div style={{ display: 'flex', gap: '0.5rem' }}>
                    {!card.isDefault && (
                      <button 
                        className="btn btn-ghost btn-sm" 
                        onClick={() => handleSetDefault(card.id)}
                        style={{ fontSize: '0.75rem' }}
                      >
                        Đặt làm mặc định
                      </button>
                    )}
                    <button 
                      className="btn btn-icon btn-sm" 
                      onClick={() => handleDelete(card.id)}
                      style={{ color: 'var(--danger-500)', border: 'none', background: 'none' }}
                      aria-label="Xóa"
                    >
                      <Trash2 size={16} />
                    </button>
                  </div>
                </div>
              ))}
            </div>
          </motion.div>

          {/* Other Payment Methods */}
          <motion.div 
            initial={{ opacity: 0, y: 20 }} 
            animate={{ opacity: 1, y: 0 }} 
            transition={{ delay: 0.1 }}
            className="account-card"
          >
            <h2 style={{ fontSize: '1.125rem', fontWeight: 700, marginBottom: '1rem' }}>Liên kết ví điện tử</h2>
            <div style={{ color: 'var(--gray-500)', fontSize: '0.875rem', textAlign: 'center', padding: '1.5rem' }}>
              Bạn chưa liên kết với ví điện tử nào.
              <div style={{ marginTop: '1rem', display: 'flex', justifyContent: 'center', gap: '1rem' }}>
                <button className="btn btn-outline btn-sm">Liên kết MoMo</button>
                <button className="btn btn-outline btn-sm">Liên kết ZaloPay</button>
              </div>
            </div>
          </motion.div>
        </div>
      </div>
    </div>
  );
}
