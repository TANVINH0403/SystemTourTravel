import { Link } from 'react-router-dom';
import { motion } from 'framer-motion';
import { Search, MapPin, Calendar, Star, SlidersHorizontal, ChevronLeft, ChevronRight, X, Heart } from 'lucide-react';
import { useTours } from '@hooks/useTours';
import { TourCardSkeleton } from '@components/common/Skeleton/Skeleton';
import toast from 'react-hot-toast';
import '@pages/tours/TourListPage.css';

const fadeUp = { hidden: { opacity: 0, y: 24 }, show: { opacity: 1, y: 0, transition: { duration: 0.4 } } };
const stagger = { hidden: {}, show: { transition: { staggerChildren: 0.08 } } };

export default function TourListPage() {
  const {
    search, setSearch,
    category, setCategory,
    priceRange, setPriceRange,
    durationFilter, setDurationFilter,
    sortBy, setSortBy,
    page, setPage,
    showFilters, setShowFilters,
    loading,
    filtered, paginated, totalPages
  } = useTours();

  const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';

  return (
    <div className="tourlist-page">
      <div className="tourlist-hero">
        <div className="container">
          <h1>Khám phá Tour Du Lịch</h1>
          <p>Tìm kiếm hành trình hoàn hảo cho bạn</p>
          <div className="tourlist-searchbar">
            <Search size={18} />
            <input value={search} onChange={e => { setSearch(e.target.value); setPage(1); }} placeholder="Tìm theo tên tour hoặc địa điểm..." />
            {search && <button onClick={() => setSearch('')}><X size={16} /></button>}
          </div>
        </div>
      </div>

      <div className="container tourlist-content">
        <div className="tourlist-toolbar">
          <div className="toolbar-left">
            <button className={`btn btn-sm ${showFilters ? 'btn-primary' : 'btn-secondary'}`} onClick={() => setShowFilters(!showFilters)}>
              <SlidersHorizontal size={16} /> Bộ lọc
            </button>
            <div className="cat-tabs">
              {[['all','Tất cả'],['domestic','Trong nước'],['international','Nước ngoài']].map(([val, lab]) => (
                <button key={val} className={`cat-tab ${category === val ? 'active' : ''}`} onClick={() => { setCategory(val); setPage(1); }}>{lab}</button>
              ))}
            </div>
          </div>
          <div className="toolbar-right">
            <span className="result-count">{filtered.length} tour</span>
            <select className="form-select sort-select" value={sortBy} onChange={e => setSortBy(e.target.value)}>
              <option value="popular">Phổ biến nhất</option>
              <option value="price-asc">Giá tăng dần</option>
              <option value="price-desc">Giá giảm dần</option>
              <option value="rating">Đánh giá cao</option>
            </select>
          </div>
        </div>

        {showFilters && (
          <motion.div className="filters-panel" initial={{ height: 0, opacity: 0 }} animate={{ height: 'auto', opacity: 1 }} exit={{ height: 0, opacity: 0 }}>
            <div className="filter-group">
              <label>Khoảng giá</label>
              <div className="price-inputs">
                <input type="number" placeholder="Từ" value={priceRange[0]} onChange={e => setPriceRange([+e.target.value, priceRange[1]])} />
                <span>-</span>
                <input type="number" placeholder="Đến" value={priceRange[1]} onChange={e => setPriceRange([priceRange[0], +e.target.value])} />
              </div>
            </div>
            <div className="filter-group">
              <label>Số ngày</label>
              <select value={durationFilter} onChange={e => setDurationFilter(e.target.value)}>
                <option value="all">Tất cả</option>
                <option value="2">2 ngày</option>
                <option value="3">3 ngày</option>
                <option value="4">4 ngày</option>
                <option value="5">5+ ngày</option>
              </select>
            </div>
          </motion.div>
        )}

        {loading ? (
          <TourCardSkeleton count={6} />
        ) : (
          <motion.div className="tours-grid" variants={stagger} initial="hidden" animate="show" key={`${page}-${sortBy}-${category}`}>
            {paginated.map(tour => (
              <motion.div key={tour.id} variants={fadeUp}>
                <Link to={`/tours/${tour.slug}`} className="tour-card card">
                  <div className="tour-card-img" style={{ position: 'relative' }}>
                    <img src={tour.thumbnail} alt={tour.name} />
                    <span className="tour-card-badge badge badge-primary">{tour.category === 'domestic' ? 'Trong nước' : 'Nước ngoài'}</span>
                    <button 
                      className="tour-card-fav" 
                      onClick={(e) => { 
                        e.preventDefault(); 
                        e.stopPropagation(); 
                        toast.success(`Đã lưu tour: ${tour.name}`);
                      }}
                      style={{ 
                        position: 'absolute', 
                        top: '0.5rem', 
                        right: '0.5rem', 
                        background: 'rgba(255,255,255,0.8)', 
                        border: 'none', 
                        borderRadius: '50%', 
                        width: '2rem', 
                        height: '2rem', 
                        display: 'flex', 
                        alignItems: 'center', 
                        justifyContent: 'center',
                        cursor: 'pointer',
                        color: 'var(--danger-500)'
                      }}
                    >
                      <Heart size={16} />
                    </button>
                  </div>
                  <div className="tour-card-body">
                    <div className="tour-card-loc"><MapPin size={14} /> {tour.location}</div>
                    <h3 className="tour-card-name">{tour.name}</h3>
                    <div className="tour-card-meta">
                      <span><Calendar size={14} /> {tour.duration} ngày</span>
                      <span className="tour-card-rating"><Star size={14} className="star filled" /> {tour.rating} ({tour.reviewCount})</span>
                    </div>
                    <div className="tour-card-footer">
                      <div className="tour-card-price">
                        <span className="price-label">Từ</span>
                        <span className="price-value">{formatPrice(tour.priceAdult)}</span>
                      </div>
                      <div className="tour-card-slots">Còn <strong>{tour.maxSlots - tour.bookedSlots}</strong> chỗ</div>
                    </div>
                  </div>
                </Link>
              </motion.div>
            ))}
          </motion.div>
        )}

        {filtered.length === 0 && <div className="empty-state"><p>Không tìm thấy tour phù hợp.</p></div>}

        {totalPages > 1 && (
          <div className="pagination">
            <button className="btn btn-ghost btn-icon" disabled={page === 1} onClick={() => setPage(p => p - 1)}><ChevronLeft size={18} /></button>
            {Array.from({ length: totalPages }, (_, i) => (
              <button key={i} className={`btn btn-ghost page-num ${page === i + 1 ? 'active' : ''}`} onClick={() => setPage(i + 1)}>{i + 1}</button>
            ))}
            <button className="btn btn-ghost btn-icon" disabled={page === totalPages} onClick={() => setPage(p => p + 1)}><ChevronRight size={18} /></button>
          </div>
        )}
      </div>
    </div>
  );
}
