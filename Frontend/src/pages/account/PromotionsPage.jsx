import { motion } from 'framer-motion';
import { Tag, Copy, Clock, Search } from 'lucide-react';
import toast from 'react-hot-toast';
import '@pages/account/Account.css';

export default function PromotionsPage() {
  const promotions = [
    { id: 1, code: 'HE2026', title: 'Giảm 10% Tour Hè', desc: 'Áp dụng cho tất cả các tour trong nước khởi hành trong tháng 6 & 7.', expiry: '2026-06-30', discount: '10%' },
    { id: 2, code: 'CHAOANH', title: 'Giảm 500k Tour Quốc Tế', desc: 'Áp dụng cho đơn hàng từ 10 triệu đồng trở lên.', expiry: '2026-05-31', discount: '500k' },
    { id: 3, code: 'NEWUSER', title: 'Ưu đãi thành viên mới', desc: 'Giảm 5% cho đơn hàng đầu tiên.', expiry: '2026-12-31', discount: '5%' },
  ];

  const handleCopy = (code) => {
    navigator.clipboard.writeText(code);
    toast.success(`Đã sao chép mã: ${code}`);
  };

  return (
    <div className="account-page">
      <div className="container">
        <div className="account-header">
          <h1>Khuyến mãi</h1>
          <p>Mã giảm giá và ưu đãi dành riêng cho bạn</p>
        </div>

        <motion.div 
          initial={{ opacity: 0, y: 20 }} 
          animate={{ opacity: 1, y: 0 }} 
          className="account-card"
        >
          {/* Search/Filter */}
          <div className="input-with-icon" style={{ marginBottom: '1.5rem' }}>
            <Search size={16} className="input-icon" />
            <input className="form-input" placeholder="Nhập mã khuyến mãi..." />
          </div>

          {/* Promotions Grid */}
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '1rem' }}>
            {promotions.map(promo => (
              <div key={promo.id} style={{ 
                border: '1px solid var(--gray-100)', 
                borderRadius: 'var(--radius-lg)',
                overflow: 'hidden',
                display: 'flex',
                background: '#fff',
                boxShadow: '0 2px 8px rgba(0,0,0,0.02)'
              }}>
                {/* Left side - Discount */}
                <div style={{ 
                  background: 'linear-gradient(135deg, var(--primary-500), var(--primary-700))',
                  color: '#fff',
                  width: '80px',
                  display: 'flex',
                  flexDirection: 'column',
                  alignItems: 'center',
                  justifyContent: 'center',
                  padding: '0.5rem'
                }}>
                  <span style={{ fontSize: '0.6875rem', textTransform: 'uppercase', opacity: 0.8 }}>GIẢM</span>
                  <span style={{ fontSize: '1.25rem', fontWeight: 800 }}>{promo.discount}</span>
                </div>

                {/* Right side - Info */}
                <div style={{ flex: 1, padding: '1rem', display: 'flex', flexDirection: 'column', justifyContent: 'space-between' }}>
                  <div>
                    <h3 style={{ fontSize: '0.9375rem', fontWeight: 700, color: 'var(--gray-800)', marginBottom: '0.25rem' }}>{promo.title}</h3>
                    <p style={{ fontSize: '0.75rem', color: 'var(--gray-500)', lineHeight: 1.4 }}>{promo.desc}</p>
                  </div>

                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginTop: '1rem' }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.25rem', color: 'var(--gray-500)', fontSize: '0.75rem' }}>
                      <Clock size={12} />
                      <span>HSD: {new Date(promo.expiry).toLocaleDateString('vi-VN')}</span>
                    </div>

                    <button 
                      className="btn btn-secondary btn-sm" 
                      style={{ padding: '0.25rem 0.5rem', fontSize: '0.75rem', gap: '0.25rem' }}
                      onClick={() => handleCopy(promo.code)}
                    >
                      {promo.code} <Copy size={12} />
                    </button>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </motion.div>
      </div>
    </div>
  );
}
