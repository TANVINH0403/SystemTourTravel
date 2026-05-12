import { motion } from 'framer-motion';
import { Receipt, Search, ArrowUpRight, ArrowDownLeft, Filter } from 'lucide-react';
import '@pages/account/Account.css';

export default function TransactionsPage() {
  const transactions = [
    { id: 'TX12345', type: 'payment', title: 'Thanh toán Tour Đà Nẵng', amount: -5400000, date: '2026-05-01', status: 'success' },
    { id: 'TX12344', type: 'refund', title: 'Hoàn tiền Tour Phú Quốc', amount: 3200000, date: '2026-04-28', status: 'success' },
    { id: 'TX12343', type: 'payment', title: 'Thanh toán Tour Sapa', amount: -4200000, date: '2026-04-15', status: 'success' },
    { id: 'TX12342', type: 'payment', title: 'Thanh toán Tour Hội An', amount: -2800000, date: '2026-04-10', status: 'pending' },
  ];

  const formatPrice = (p) => {
    const abs = Math.abs(p).toLocaleString('vi-VN') + 'đ';
    return p < 0 ? `-${abs}` : `+${abs}`;
  };

  return (
    <div className="account-page">
      <div className="container">
        <div className="account-header">
          <h1>Danh sách Giao dịch</h1>
          <p>Lịch sử thanh toán và hoàn tiền của bạn</p>
        </div>

        <motion.div 
          initial={{ opacity: 0, y: 20 }} 
          animate={{ opacity: 1, y: 0 }} 
          className="account-card"
        >
          {/* Filters */}
          <div style={{ display: 'flex', gap: '1rem', marginBottom: '1.5rem', flexWrap: 'wrap' }}>
            <div className="input-with-icon" style={{ flex: 1, minWidth: '200px' }}>
              <Search size={16} className="input-icon" />
              <input className="form-input" placeholder="Tìm kiếm mã giao dịch, tên tour..." />
            </div>
            <button className="btn btn-outline" style={{ gap: '0.5rem' }}>
              <Filter size={16} /> Bộ lọc
            </button>
          </div>

          {/* Transactions List */}
          <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
            {transactions.map(tx => (
              <div key={tx.id} style={{ 
                border: '1px solid var(--gray-100)', 
                borderRadius: 'var(--radius-lg)',
                padding: '1rem',
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                transition: 'all 0.2s'
              }} className="list-item-hover">
                <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
                  <div style={{ 
                    width: '40px', 
                    height: '40px', 
                    borderRadius: '50%', 
                    background: tx.type === 'payment' ? 'var(--danger-50)' : 'var(--success-50)',
                    color: tx.type === 'payment' ? 'var(--danger-600)' : 'var(--success-600)',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center'
                  }}>
                    {tx.type === 'payment' ? <ArrowUpRight size={20} /> : <ArrowDownLeft size={20} />}
                  </div>
                  <div>
                    <strong style={{ fontSize: '0.875rem', color: 'var(--gray-800)' }}>{tx.title}</strong>
                    <div style={{ display: 'flex', gap: '0.5rem', alignItems: 'center', marginTop: '0.125rem' }}>
                      <span style={{ fontSize: '0.75rem', color: 'var(--gray-500)' }}>Mã: {tx.id}</span>
                      <span style={{ color: 'var(--gray-300)' }}>|</span>
                      <span style={{ fontSize: '0.75rem', color: 'var(--gray-500)' }}>{new Date(tx.date).toLocaleDateString('vi-VN')}</span>
                    </div>
                  </div>
                </div>

                <div style={{ textAlign: 'right' }}>
                  <div style={{ 
                    fontSize: '0.9375rem', 
                    fontWeight: 700,
                    color: tx.type === 'payment' ? 'var(--gray-800)' : 'var(--success-600)'
                  }}>
                    {formatPrice(tx.amount)}
                  </div>
                  <span style={{ 
                    fontSize: '0.6875rem', 
                    background: tx.status === 'success' ? 'var(--success-50)' : 'var(--warning-50)',
                    color: tx.status === 'success' ? 'var(--success-600)' : 'var(--warning-600)',
                    padding: '0.125rem 0.375rem',
                    borderRadius: 'var(--radius-sm)',
                    fontWeight: 600,
                    display: 'inline-block',
                    marginTop: '0.25rem'
                  }}>
                    {tx.status === 'success' ? 'Thành công' : 'Đang xử lý'}
                  </span>
                </div>
              </div>
            ))}
          </div>
        </motion.div>
      </div>
    </div>
  );
}
