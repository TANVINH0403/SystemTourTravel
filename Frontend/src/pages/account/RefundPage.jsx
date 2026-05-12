import { motion } from 'framer-motion';
import { RotateCcw, Search, ExternalLink, AlertCircle } from 'lucide-react';
import '@pages/account/Account.css';

export default function RefundPage() {
  const refunds = [
    { id: 'RF12345', tourName: 'Tour Phú Quốc 3 Ngày 2 Đêm', amount: 3200000, date: '2026-04-28', status: 'success', method: 'Hoàn về thẻ Visa (•••• 4242)' },
    { id: 'RF12344', tourName: 'Tour Sapa Fansipan', amount: 1500000, date: '2026-04-20', status: 'pending', method: 'Hoàn về ví MoMo' },
  ];

  const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';

  return (
    <div className="account-page">
      <div className="container">
        <div className="account-header">
          <h1>Hoàn tiền</h1>
          <p>Theo dõi các yêu cầu hoàn tiền của bạn</p>
        </div>

        <motion.div 
          initial={{ opacity: 0, y: 20 }} 
          animate={{ opacity: 1, y: 0 }} 
          className="account-card"
        >
          {/* Info Box */}
          <div style={{ 
            background: 'var(--primary-50)', 
            border: '1px solid var(--primary-200)', 
            borderRadius: 'var(--radius-lg)',
            padding: '1rem',
            display: 'flex',
            gap: '0.75rem',
            alignItems: 'center',
            marginBottom: '1.5rem'
          }}>
            <AlertCircle size={20} style={{ color: 'var(--primary-600)' }} />
            <p style={{ color: 'var(--primary-700)', fontSize: '0.8125rem' }}>
              Quy trình hoàn tiền thường mất từ 3 - 5 ngày làm việc tùy thuộc vào phương thức thanh toán của bạn.
            </p>
          </div>

          {/* Refunds List */}
          <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
            {refunds.length === 0 ? (
              <div className="empty-state">
                <RotateCcw size={40} className="empty-state-icon" />
                <p>Bạn không có yêu cầu hoàn tiền nào</p>
              </div>
            ) : (
              refunds.map(rf => (
                <div key={rf.id} style={{ 
                  border: '1px solid var(--gray-100)', 
                  borderRadius: 'var(--radius-lg)',
                  padding: '1.25rem',
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'flex-start',
                  transition: 'all 0.2s'
                }} className="list-item-hover">
                  <div>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginBottom: '0.25rem' }}>
                      <strong style={{ fontSize: '0.9375rem', color: 'var(--gray-800)' }}>{rf.tourName}</strong>
                      <span style={{ 
                        fontSize: '0.6875rem', 
                        background: rf.status === 'success' ? 'var(--success-50)' : 'var(--warning-50)',
                        color: rf.status === 'success' ? 'var(--success-600)' : 'var(--warning-600)',
                        padding: '0.125rem 0.375rem',
                        borderRadius: 'var(--radius-sm)',
                        fontWeight: 600
                      }}>
                        {rf.status === 'success' ? 'Đã hoàn tiền' : 'Đang xử lý'}
                      </span>
                    </div>
                    <p style={{ fontSize: '0.75rem', color: 'var(--gray-500)', marginBottom: '0.5rem' }}>Mã yêu cầu: {rf.id} | Ngày yêu cầu: {new Date(rf.date).toLocaleDateString('vi-VN')}</p>
                    <p style={{ fontSize: '0.8125rem', color: 'var(--gray-600)' }}>Phương thức: {rf.method}</p>
                  </div>

                  <div style={{ textAlign: 'right' }}>
                    <div style={{ fontSize: '1.125rem', fontWeight: 800, color: 'var(--accent-600)' }}>
                      {formatPrice(rf.amount)}
                    </div>
                    <button className="btn btn-ghost btn-sm" style={{ gap: '0.25rem', marginTop: '0.5rem', fontSize: '0.75rem' }}>
                      Chi tiết <ExternalLink size={12} />
                    </button>
                  </div>
                </div>
              ))
            )}
          </div>
        </motion.div>
      </div>
    </div>
  );
}
