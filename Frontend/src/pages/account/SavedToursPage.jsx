import { motion } from 'framer-motion';
import { Heart, MapPin, Calendar, Clock, Trash2 } from 'lucide-react';
import toast from 'react-hot-toast';
import '@pages/account/Account.css';

export default function SavedToursPage() {
  const savedTours = [
    { 
      id: 1, 
      title: 'Tour Du Lịch Phú Quốc 3 Ngày 2 Đêm: Vui Chơi VinWonders', 
      price: 3500000, 
      image: 'https://images.unsplash.com/photo-1540206351-d6465b3ac5c1?ixlib=rb-1.2.1&auto=format&fit=crop&w=500&q=60', 
      location: 'Phú Quốc',
      duration: '3 ngày 2 đêm',
      date: 'Hàng ngày'
    },
    { 
      id: 2, 
      title: 'Tour Khám Phá Hà Giang 4 Ngày 3 Đêm: Mã Pì Lèng - Đồng Văn', 
      price: 4200000, 
      image: 'https://images.unsplash.com/photo-1621252179027-94459d278660?ixlib=rb-1.2.1&auto=format&fit=crop&w=500&q=60', 
      location: 'Hà Giang',
      duration: '4 ngày 3 đêm',
      date: 'Thứ 5 hàng tuần'
    },
    { 
      id: 3, 
      title: 'Tour Nghỉ Dưỡng Đà Lạt 3 Ngày 2 Đêm: Check-in Điểm Hot', 
      price: 2800000, 
      image: 'https://images.unsplash.com/photo-1583417319070-4a69db38a482?ixlib=rb-1.2.1&auto=format&fit=crop&w=500&q=60', 
      location: 'Đà Lạt',
      duration: '3 ngày 2 đêm',
      date: 'Hàng ngày'
    },
  ];

  const handleRemove = (id) => {
    toast.success('Đã xóa tour khỏi danh sách yêu thích!');
  };

  return (
    <div className="account-page">
      <div className="container">
        <div className="account-header">
          <h1>Tour đã lưu</h1>
          <p>Danh sách các tour bạn đã yêu thích và lưu lại</p>
        </div>

        <motion.div 
          initial={{ opacity: 0, y: 20 }} 
          animate={{ opacity: 1, y: 0 }} 
          className="account-card"
          style={{ padding: '1.5rem' }}
        >
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '1.5rem' }}>
            {savedTours.map(tour => (
              <div key={tour.id} className="saved-tour-card" style={{ 
                border: '1px solid var(--gray-100)', 
                borderRadius: 'var(--radius-lg)', 
                overflow: 'hidden',
                background: '#fff',
                transition: 'transform 0.2s, box-shadow 0.2s',
                cursor: 'pointer'
              }}
              onMouseEnter={(e) => {
                e.currentTarget.style.transform = 'translateY(-4px)';
                e.currentTarget.style.boxShadow = '0 10px 20px rgba(0,0,0,0.05)';
              }}
              onMouseLeave={(e) => {
                e.currentTarget.style.transform = 'translateY(0)';
                e.currentTarget.style.boxShadow = 'none';
              }}
              >
                <div style={{ position: 'relative', height: '180px' }}>
                  <img src={tour.image} alt={tour.title} style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                  <button 
                    onClick={(e) => { e.stopPropagation(); handleRemove(tour.id); }}
                    style={{ 
                      position: 'absolute', 
                      top: '0.75rem', 
                      right: '0.75rem', 
                      background: '#fff', 
                      border: 'none', 
                      borderRadius: '50%', 
                      width: '2rem', 
                      height: '2rem', 
                      display: 'flex', 
                      alignItems: 'center', 
                      justifyContent: 'center',
                      boxShadow: '0 2px 8px rgba(0,0,0,0.1)',
                      color: 'var(--danger-500)'
                    }}
                  >
                    <Heart size={16} fill="currentColor" />
                  </button>
                </div>

                <div style={{ padding: '1rem' }}>
                  <h3 style={{ fontSize: '0.9375rem', fontWeight: 700, color: 'var(--gray-800)', marginBottom: '0.5rem', display: '-webkit-box', WebkitLineClamp: 2, WebkitBoxOrient: 'vertical', overflow: 'hidden', height: '2.5rem' }}>{tour.title}</h3>
                  
                  <div style={{ display: 'flex', flexDirection: 'column', gap: '0.25rem', marginBottom: '0.75rem' }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.25rem', color: 'var(--gray-500)', fontSize: '0.75rem' }}>
                      <MapPin size={12} /> <span>{tour.location}</span>
                    </div>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.25rem', color: 'var(--gray-500)', fontSize: '0.75rem' }}>
                      <Clock size={12} /> <span>{tour.duration}</span>
                    </div>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.25rem', color: 'var(--gray-500)', fontSize: '0.75rem' }}>
                      <Calendar size={12} /> <span>Khởi hành: {tour.date}</span>
                    </div>
                  </div>

                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', paddingTop: '0.75rem', borderTop: '1px solid var(--gray-100)' }}>
                    <div>
                      <span style={{ fontSize: '0.75rem', color: 'var(--gray-500)' }}>Giá từ</span>
                      <div style={{ fontSize: '1.125rem', fontWeight: 700, color: 'var(--primary-600)' }}>{tour.price.toLocaleString('vi-VN')}đ</div>
                    </div>
                    <button className="btn btn-primary btn-sm" style={{ padding: '0.25rem 0.75rem', fontSize: '0.75rem' }}>Đặt ngay</button>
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
