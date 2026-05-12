import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { motion, useMotionValue, useTransform } from 'framer-motion';
import { Search, MapPin, Calendar, Star, ArrowRight, Shield, Headphones, CreditCard, Users, Compass, TrendingUp, Heart, ChevronRight, ChevronLeft, Globe, Plane, Camera } from 'lucide-react';
import { tours } from '@/data/mockData';
import toast from 'react-hot-toast';
import '@pages/tours/HomePage.css';

const stagger = { hidden: {}, show: { transition: { staggerChildren: 0.12 } } };
const fadeUp = { hidden: { opacity: 0, y: 40 }, show: { opacity: 1, y: 0, transition: { duration: 0.6, ease: [0.25, 0.1, 0.25, 1] } } };
const scaleIn = { hidden: { opacity: 0, scale: 0.85 }, show: { opacity: 1, scale: 1, transition: { duration: 0.5 } } };

const destinations = [
  { name: 'Đà Nẵng', img: 'https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?w=400&h=300&fit=crop', tours: 15 },
  { name: 'Phú Quốc', img: 'https://images.unsplash.com/photo-1540202404-a2f29016b523?w=400&h=300&fit=crop', tours: 12 },
  { name: 'Sapa', img: 'https://images.unsplash.com/photo-1570366583862-f91883984fde?w=400&h=300&fit=crop', tours: 8 },
  { name: 'Hội An', img: 'https://images.unsplash.com/photo-1555921015-5532091f6026?w=400&h=300&fit=crop', tours: 10 },
  { name: 'Nha Trang', img: 'https://images.unsplash.com/photo-1573790387438-4da905039392?w=400&h=300&fit=crop', tours: 9 },
  { name: 'Hạ Long', img: 'https://images.unsplash.com/photo-1528127269322-539801943592?w=400&h=300&fit=crop', tours: 7 },
];

const testimonials = [
  { name: 'Nguyễn Minh Anh', avatar: '👩', text: 'Dịch vụ tuyệt vời, hướng dẫn viên nhiệt tình. Chuyến đi Đà Nẵng là kỷ niệm đẹp nhất!', rating: 5, tour: 'Đà Nẵng - Hội An' },
  { name: 'Trần Đức Huy', avatar: '👨', text: 'Đặt tour rất dễ dàng, giá cả hợp lý. Sẽ quay lại lần sau chắc chắn!', rating: 5, tour: 'Phú Quốc Island' },
  { name: 'Lê Thu Hà', avatar: '👩', text: 'Lịch trình được sắp xếp khoa học, khách sạn sạch đẹp. 10 điểm!', rating: 5, tour: 'Sapa - Fansipan' },
];

export default function HomePage() {
  const [searchQuery, setSearchQuery] = useState('');
  const [activeTestimonial, setActiveTestimonial] = useState(0);
  const navigate = useNavigate();
  const popularTours = tours.slice(0, 4);

  // Auto-rotate testimonials
  useEffect(() => {
    const timer = setInterval(() => setActiveTestimonial(p => (p + 1) % testimonials.length), 5000);
    return () => clearInterval(timer);
  }, []);

  const nextTestimonial = () => setActiveTestimonial(p => (p + 1) % testimonials.length);
  const prevTestimonial = () => setActiveTestimonial(p => (p - 1 + testimonials.length) % testimonials.length);

  const handleSearch = (e) => {
    e.preventDefault();
    navigate(`/tours?q=${encodeURIComponent(searchQuery)}`);
  };

  const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';

  return (
    <div className="home-page">
      {/* ===== HERO ===== */}
      <section className="hero">
        <div className="hero-bg">
          <img src="https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?w=1920&h=1080&fit=crop" alt="Vietnam landscape" />
          <div className="hero-overlay" />
        </div>
        {/* Animated particles */}
        <div className="hero-particles">
          {[...Array(20)].map((_, i) => <div key={i} className="particle" style={{ '--i': i, '--x': `${Math.random() * 100}%`, '--delay': `${Math.random() * 5}s`, '--size': `${Math.random() * 4 + 2}px` }} />)}
        </div>
        <div className="container hero-content">
          <motion.div initial={{ opacity: 0, y: 50 }} animate={{ opacity: 1, y: 0 }} transition={{ duration: 0.8, ease: [0.25, 0.1, 0.25, 1] }}>
            <span className="hero-badge">
              <Compass size={14} className="hero-badge-icon" /> Khám phá Việt Nam & Thế giới
            </span>
            <h1 className="hero-title">
              Hành trình<br /><span>tuyệt vời</span> đang chờ bạn
            </h1>
            <p className="hero-sub">Đặt tour du lịch trực tuyến nhanh chóng, an toàn với hàng trăm điểm đến hấp dẫn trên khắp Việt Nam và thế giới.</p>
          </motion.div>

          <motion.form className="hero-search" onSubmit={handleSearch} initial={{ opacity: 0, y: 30 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: 0.4, duration: 0.6 }}>
            <div className="search-field">
              <MapPin size={20} className="search-icon" />
              <input type="text" placeholder="Bạn muốn đi đâu? Nhập điểm đến..." value={searchQuery} onChange={e => setSearchQuery(e.target.value)} />
            </div>
            <div className="search-field search-field--date">
              <Calendar size={20} className="search-icon" />
              <input type="text" placeholder="Chọn ngày khởi hành" onFocus={(e) => e.target.type = 'date'} onBlur={(e) => { if (!e.target.value) e.target.type = 'text'; }} />
            </div>
            <button type="submit" className="btn btn-primary btn-search">
              <Search size={20} /> Tìm tour
            </button>
          </motion.form>

          <motion.div className="hero-stats" initial={{ opacity: 0 }} animate={{ opacity: 1 }} transition={{ delay: 0.8 }}>
            {[
              { value: '500+', label: 'Tour hấp dẫn', icon: Plane },
              { value: '10K+', label: 'Khách hàng', icon: Users },
              { value: '4.9', label: 'Đánh giá', icon: Star },
              { value: '100%', label: 'Cam kết', icon: Shield },
            ].map((s, i) => (
              <motion.div key={i} className="stat-item" whileHover={{ y: -4 }}>
                <s.icon size={16} className="stat-icon" />
                <strong>{s.value}</strong>
                <span>{s.label}</span>
              </motion.div>
            ))}
          </motion.div>
        </div>
        {/* Scroll indicator */}
        <div className="scroll-indicator">
          <div className="scroll-dot" />
        </div>
      </section>

      {/* ===== FEATURES ===== */}
      <section className="features-section">
        <div className="container">
          <motion.div className="features-grid" variants={stagger} initial="hidden" whileInView="show" viewport={{ once: true, margin: '-50px' }}>
            {[
              { icon: Shield, title: 'An toàn tuyệt đối', desc: 'Bảo hiểm du lịch toàn diện cho mọi chuyến đi', color: '#10b981' },
              { icon: CreditCard, title: 'Thanh toán linh hoạt', desc: 'Hỗ trợ VNPay, MoMo, chuyển khoản ngân hàng', color: '#6366f1' },
              { icon: Headphones, title: 'Hỗ trợ 24/7', desc: 'Đội ngũ tư vấn viên chuyên nghiệp luôn sẵn sàng', color: '#f59e0b' },
              { icon: TrendingUp, title: 'Giá tốt nhất', desc: 'Cam kết giá tốt nhất, hoàn tiền nếu tìm thấy rẻ hơn', color: '#ef4444' },
            ].map((f, i) => (
              <motion.div key={i} className="feature-card" variants={fadeUp} whileHover={{ y: -8, transition: { duration: 0.2 } }}>
                <div className="feature-icon-wrap" style={{ '--feature-color': f.color }}>
                  <f.icon size={26} />
                </div>
                <h3>{f.title}</h3>
                <p>{f.desc}</p>
                <div className="feature-glow" style={{ '--feature-color': f.color }} />
              </motion.div>
            ))}
          </motion.div>
        </div>
      </section>

      {/* ===== DESTINATIONS ===== */}
      <section className="destinations-section">
        <div className="container">
          <motion.div className="section-header" initial={{ opacity: 0, y: 20 }} whileInView={{ opacity: 1, y: 0 }} viewport={{ once: true }}>
            <div>
              <span className="section-label"><Globe size={14} /> Điểm đến nổi bật</span>
              <h2 className="section-title">Khám phá điểm đến yêu thích</h2>
              <p className="section-sub">Những địa danh được du khách lựa chọn nhiều nhất</p>
            </div>
          </motion.div>
          <motion.div className="dest-grid" variants={stagger} initial="hidden" whileInView="show" viewport={{ once: true }}>
            {destinations.map((d, i) => (
              <motion.div key={i} variants={scaleIn} whileHover={{ scale: 1.03 }}>
                <Link to={`/tours?q=${d.name}`} className="dest-card">
                  <img src={d.img} alt={d.name} />
                  <div className="dest-overlay" />
                  <div className="dest-info">
                    <h3>{d.name}</h3>
                    <span>{d.tours} tour</span>
                  </div>
                  <div className="dest-arrow"><ArrowRight size={18} /></div>
                </Link>
              </motion.div>
            ))}
          </motion.div>
        </div>
      </section>

      {/* ===== POPULAR TOURS ===== */}
      <section className="tours-section">
        <div className="container">
          <motion.div className="section-header" initial={{ opacity: 0, y: 20 }} whileInView={{ opacity: 1, y: 0 }} viewport={{ once: true }}>
            <div>
              <span className="section-label"><Heart size={14} /> Được yêu thích</span>
              <h2 className="section-title">Tour phổ biến nhất</h2>
              <p className="section-sub">Những hành trình được đặt nhiều nhất trong tháng</p>
            </div>
            <Link to="/tours" className="btn btn-outline btn-view-all">Xem tất cả <ArrowRight size={16} /></Link>
          </motion.div>
          <motion.div className="tours-grid" variants={stagger} initial="hidden" whileInView="show" viewport={{ once: true }}>
            {popularTours.map((tour, i) => (
              <motion.div key={tour.id} variants={fadeUp}>
                <Link to={`/tours/${tour.slug}`} className="tour-card">
                  <div className="tour-card-img">
                    <img src={tour.thumbnail} alt={tour.name} />
                    <span className="tour-card-badge">{tour.category === 'domestic' ? '🇻🇳 Trong nước' : '🌍 Nước ngoài'}</span>
                    <div className="tour-card-overlay">
                      <span><Camera size={16} /> Xem chi tiết</span>
                    </div>
                    <button 
                      className="tour-card-fav" 
                      onClick={(e) => { 
                        e.preventDefault(); 
                        e.stopPropagation(); 
                        toast.success(`Đã lưu tour: ${tour.name}`);
                      }}
                      style={{ border: 'none', background: 'none', cursor: 'pointer' }}
                    >
                      <Heart size={16} />
                    </button>
                  </div>
                  <div className="tour-card-body">
                    <div className="tour-card-loc"><MapPin size={14} /> {tour.location}</div>
                    <h3 className="tour-card-name">{tour.name}</h3>
                    <div className="tour-card-meta">
                      <span><Calendar size={14} /> {tour.duration} ngày</span>
                      <span className="tour-card-rating"><Star size={14} className="star-icon" /> {tour.rating}</span>
                    </div>
                    <div className="tour-card-footer">
                      <div className="tour-card-price">
                        <span className="price-label">Chỉ từ</span>
                        <span className="price-value">{formatPrice(tour.priceAdult)}</span>
                      </div>
                      <div className="tour-card-slots-wrap">
                        <div className="slots-bar">
                          <div className="slots-fill" style={{ width: `${(tour.bookedSlots / tour.maxSlots) * 100}%` }} />
                        </div>
                        <span className="tour-card-slots">Còn <strong>{tour.maxSlots - tour.bookedSlots}</strong> chỗ</span>
                      </div>
                    </div>
                  </div>
                </Link>
              </motion.div>
            ))}
          </motion.div>
        </div>
      </section>

      {/* ===== TESTIMONIALS ===== */}
      <section className="testimonials-section">
        <div className="container">
          <motion.div className="section-header" style={{ justifyContent: 'center', textAlign: 'center' }} initial={{ opacity: 0, y: 20 }} whileInView={{ opacity: 1, y: 0 }} viewport={{ once: true }}>
            <div>
              <span className="section-label"><Star size={14} /> Khách hàng nói gì</span>
              <h2 className="section-title">Đánh giá từ khách hàng</h2>
              <p className="section-sub">Hơn 10,000+ khách hàng hài lòng với dịch vụ</p>
            </div>
          </motion.div>
          <div className="testimonial-slider-wrap">
            <button className="slider-nav-btn prev" onClick={prevTestimonial}><ChevronLeft size={24} /></button>
            <div className="testimonial-slider">
              {testimonials.map((t, i) => (
                <motion.div key={i} className={`testimonial-card ${i === activeTestimonial ? 'active' : ''}`}
                  initial={false} animate={{ opacity: i === activeTestimonial ? 1 : 0.3, scale: i === activeTestimonial ? 1 : 0.92, x: (i - activeTestimonial) * 380 }}
                  transition={{ duration: 0.5 }}>
                  <div className="testimonial-stars">
                    {[...Array(t.rating)].map((_, j) => <Star key={j} size={14} className="star-icon" />)}
                  </div>
                  <p className="testimonial-text">"{t.text}"</p>
                  <div className="testimonial-author">
                    <span className="testimonial-avatar">{t.avatar}</span>
                    <div>
                      <strong>{t.name}</strong>
                      <span>{t.tour}</span>
                    </div>
                  </div>
                </motion.div>
              ))}
            </div>
            <button className="slider-nav-btn next" onClick={nextTestimonial}><ChevronRight size={24} /></button>
          </div>
          <div className="testimonial-dots">
            {testimonials.map((_, i) => (
              <button key={i} className={`dot ${i === activeTestimonial ? 'active' : ''}`} onClick={() => setActiveTestimonial(i)} />
            ))}
          </div>
        </div>
      </section>

      {/* ===== CTA ===== */}
      <section className="cta-section">
        <div className="container">
          <motion.div className="cta-inner" initial={{ opacity: 0, scale: 0.95 }} whileInView={{ opacity: 1, scale: 1 }} viewport={{ once: true }}>
            <div className="cta-bg-pattern" />
            <div className="cta-content">
              <span className="cta-badge">🎉 Ưu đãi đặc biệt</span>
              <h2>Sẵn sàng cho chuyến đi tiếp theo?</h2>
              <p>Đăng ký ngay để nhận ưu đãi độc quyền lên đến <strong>30%</strong> cho chuyến đi đầu tiên</p>
              <div className="cta-actions">
                <Link to="/tours" className="btn btn-accent btn-lg">Khám phá ngay <ArrowRight size={18} /></Link>
                <a href="#" className="btn btn-ghost">Tìm hiểu thêm <ChevronRight size={16} /></a>
              </div>
            </div>
          </motion.div>
        </div>
      </section>
    </div>
  );
}
