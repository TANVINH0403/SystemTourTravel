import { useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { motion, AnimatePresence } from 'framer-motion';
import { MapPin, Calendar, Star, Clock, Users, ChevronLeft, ChevronRight, Shield, Check, X, ArrowRight } from 'lucide-react';
import { tours } from '@/data/mockData';
import '@pages/tours/TourDetailPage.css';

export default function TourDetailPage() {
  const { slug } = useParams();
  const tour = tours.find(t => t.slug === slug);
  const [currentImg, setCurrentImg] = useState(0);
  const [activeTab, setActiveTab] = useState('overview');

  if (!tour) return <div className="container" style={{ padding: '4rem', textAlign: 'center' }}><h2>Tour không tồn tại</h2><Link to="/tours" className="btn btn-primary" style={{ marginTop: '1rem' }}>Quay lại</Link></div>;

  const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';
  const slotsLeft = tour.maxSlots - tour.bookedSlots;

  return (
    <div className="detail-page">
      {/* Breadcrumb */}
      <div className="container breadcrumb-bar">
        <Link to="/tours">← Tour du lịch</Link>
        <span>/</span>
        <span>{tour.name}</span>
      </div>

      <div className="container detail-grid">
        {/* Left Column */}
        <div className="detail-left">
          {/* Gallery */}
          <div className="gallery">
            <AnimatePresence mode="wait">
              <motion.img
                key={currentImg}
                src={tour.images[currentImg]}
                alt={tour.name}
                className="gallery-main"
                initial={{ opacity: 0 }}
                animate={{ opacity: 1 }}
                exit={{ opacity: 0 }}
                transition={{ duration: 0.3 }}
              />
            </AnimatePresence>
            {tour.images.length > 1 && (
              <>
                <button className="gallery-nav prev" onClick={() => setCurrentImg(i => i === 0 ? tour.images.length - 1 : i - 1)}><ChevronLeft size={20} /></button>
                <button className="gallery-nav next" onClick={() => setCurrentImg(i => i === tour.images.length - 1 ? 0 : i + 1)}><ChevronRight size={20} /></button>
              </>
            )}
            <div className="gallery-thumbs">
              {tour.images.map((img, i) => (
                <img key={i} src={img} alt="" className={`thumb ${i === currentImg ? 'active' : ''}`} onClick={() => setCurrentImg(i)} />
              ))}
            </div>
            <span className="gallery-badge badge badge-primary">{tour.category === 'domestic' ? 'Trong nước' : 'Nước ngoài'}</span>
          </div>

          {/* Info Header */}
          <div className="detail-header">
            <div className="detail-loc"><MapPin size={16} /> {tour.location}</div>
            <h1 className="detail-title">{tour.name}</h1>
            <div className="detail-meta">
              <span><Calendar size={15} /> {tour.duration} ngày {tour.duration - 1} đêm</span>
              <span><Star size={15} className="star filled" /> {tour.rating} ({tour.reviewCount} đánh giá)</span>
              <span><Users size={15} /> Còn <strong>{slotsLeft}</strong> chỗ</span>
            </div>
          </div>

          {/* Tabs */}
          <div className="detail-tabs">
            {[['overview', 'Tổng quan'], ['itinerary', 'Lịch trình'], ['policy', 'Chính sách']].map(([key, label]) => (
              <button key={key} className={`tab-btn ${activeTab === key ? 'active' : ''}`} onClick={() => setActiveTab(key)}>{label}</button>
            ))}
          </div>

          {/* Tab Content */}
          <motion.div key={activeTab} initial={{ opacity: 0, y: 12 }} animate={{ opacity: 1, y: 0 }} className="tab-content">
            {activeTab === 'overview' && (
              <div className="overview-tab">
                <p className="tour-desc">{tour.description}</p>
                <h3>Điểm nổi bật</h3>
                <div className="highlights-list">
                  {tour.highlights.map((h, i) => (
                    <div key={i} className="highlight-item"><Check size={16} /> {h}</div>
                  ))}
                </div>
              </div>
            )}

            {activeTab === 'itinerary' && (
              <div className="itinerary-tab">
                <div className="timeline">
                  {tour.itinerary.map((item, i) => (
                    <motion.div
                      key={i}
                      className="timeline-item"
                      initial={{ opacity: 0, x: -20 }}
                      animate={{ opacity: 1, x: 0 }}
                      transition={{ delay: i * 0.12 }}
                    >
                      <div className="timeline-dot">
                        <span>{item.day}</span>
                      </div>
                      <div className="timeline-content">
                        <h4>Ngày {item.day}: {item.title}</h4>
                        <p>{item.desc}</p>
                      </div>
                    </motion.div>
                  ))}
                </div>
              </div>
            )}

            {activeTab === 'policy' && (
              <div className="policy-tab">
                <div className="policy-block">
                  <h4><Shield size={16} /> Chính sách hủy tour</h4>
                  <p>{tour.policies.cancel}</p>
                </div>
                <div className="policy-block">
                  <h4><Check size={16} /> Bao gồm</h4>
                  <p>{tour.policies.includes}</p>
                </div>
                <div className="policy-block">
                  <h4><X size={16} /> Không bao gồm</h4>
                  <p>{tour.policies.excludes}</p>
                </div>
              </div>
            )}
          </motion.div>

          {/* Reviews */}
          <div className="reviews-section">
            <h3>Đánh giá từ khách hàng</h3>
            <div className="review-summary">
              <div className="review-score">
                <span className="score-big">{tour.rating}</span>
                <div className="stars">
                  {[1,2,3,4,5].map(s => <Star key={s} size={18} className={`star ${s <= Math.round(tour.rating) ? 'filled' : ''}`} />)}
                </div>
                <span className="review-total">{tour.reviewCount} đánh giá</span>
              </div>
            </div>
            {[
              { name: 'Nguyễn Văn A', date: '15/05/2026', rating: 5, text: 'Tour rất tuyệt vời, hướng dẫn viên nhiệt tình. Sẽ đi lại lần nữa!' },
              { name: 'Trần Thị B', date: '10/05/2026', rating: 4, text: 'Phong cảnh đẹp, khách sạn tốt. Chỉ tiếc thời gian hơi gấp.' },
            ].map((r, i) => (
              <div key={i} className="review-item">
                <div className="review-header">
                  <div className="review-avatar">{r.name[0]}</div>
                  <div>
                    <strong>{r.name}</strong>
                    <span className="review-date">{r.date}</span>
                  </div>
                  <div className="stars" style={{ marginLeft: 'auto' }}>
                    {[1,2,3,4,5].map(s => <Star key={s} size={14} className={`star ${s <= r.rating ? 'filled' : ''}`} />)}
                  </div>
                </div>
                <p>{r.text}</p>
              </div>
            ))}
          </div>
        </div>

        {/* Right Sidebar - Booking Widget */}
        <div className="detail-right">
          <div className="booking-widget">
            <div className="bw-price">
              <span className="bw-label">Giá từ</span>
              <span className="bw-amount">{formatPrice(tour.priceAdult)}</span>
              <span className="bw-per">/người</span>
            </div>

            <div className="bw-info">
              <div className="bw-row"><Clock size={15} /> <span>{tour.duration} ngày {tour.duration - 1} đêm</span></div>
              <div className="bw-row"><Calendar size={15} /> <span>Khởi hành: {new Date(tour.departureDate).toLocaleDateString('vi-VN')}</span></div>
              <div className="bw-row"><Users size={15} /> <span>Còn <strong className="text-success">{slotsLeft}</strong> chỗ trống</span></div>
            </div>

            <div className="bw-dates">
              <label className="form-label">Ngày khởi hành</label>
              <select className="form-select">
                {tour.departureDates.map(d => (
                  <option key={d} value={d}>{new Date(d).toLocaleDateString('vi-VN')}</option>
                ))}
              </select>
            </div>

            <div className="bw-pricing">
              <div className="price-row"><span>Người lớn</span><span className="price-tag">{formatPrice(tour.priceAdult)}</span></div>
              <div className="price-row"><span>Trẻ em (2-11)</span><span className="price-tag">{formatPrice(tour.priceChild)}</span></div>
              <div className="price-row"><span>Em bé (&lt;2)</span><span className="price-tag">{formatPrice(tour.priceInfant)}</span></div>
            </div>

            <Link to={`/booking/${tour.slug}`} className="btn btn-accent btn-lg" style={{ width: '100%' }}>
              Đặt tour ngay <ArrowRight size={18} />
            </Link>

            <p className="bw-note">🔒 Giữ chỗ tạm thời 15 phút sau khi đặt</p>
          </div>
        </div>
      </div>
    </div>
  );
}
