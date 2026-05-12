import { Outlet, Link, useLocation } from 'react-router-dom';
import { motion, AnimatePresence } from 'framer-motion';
import { MapPin, Phone, Mail, Globe, MessageCircle, Search, User, Menu, X, LogOut, LogIn, ChevronDown, UserPen, CreditCard, Receipt, CalendarCheck, RotateCcw, Tag, Settings, Coins, UserCircle, ChevronRight, Bell } from 'lucide-react';
import { useState, useEffect, useRef } from 'react';
import { useAuth } from '@context/AuthContext';
import '@layouts/CustomerLayout.css';

export default function CustomerLayout() {
  const [mobileMenu, setMobileMenu] = useState(false);
  const [scrolled, setScrolled] = useState(false);
  const [userDropdown, setUserDropdown] = useState(false);
  const dropdownRef = useRef(null);
  const location = useLocation();
  const { user, isAuthenticated, isAdmin, logout } = useAuth();

  // Detect scroll for header style change
  useEffect(() => {
    const handler = () => setScrolled(window.scrollY > 60);
    window.addEventListener('scroll', handler);
    return () => window.removeEventListener('scroll', handler);
  }, []);

  // Close mobile menu on route change
  useEffect(() => { setMobileMenu(false); setUserDropdown(false); }, [location.pathname]);

  // Close dropdown on outside click
  useEffect(() => {
    const handleClickOutside = (e) => {
      if (dropdownRef.current && !dropdownRef.current.contains(e.target)) {
        setUserDropdown(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  return (
    <div className="customer-layout">
      {/* Top Bar */}
      <div className="topbar">
        <div className="container topbar-inner">
          <div className="topbar-left">
            <span><Phone size={12} /> 1900 1234</span>
            <span className="topbar-divider">|</span>
            <span><Mail size={12} /> info@tourdulich.vn</span>
          </div>
          <div className="topbar-right">
            <a href="#">Về chúng tôi</a>
            <span className="topbar-divider">|</span>
            <a href="#">Trợ giúp</a>
            <span className="topbar-divider">|</span>
            {isAuthenticated ? (
              <>
                {isAdmin && (
                  <>
                    <a href="http://localhost:5174" className="topbar-account" style={{ color: 'var(--accent-400)' }} target="_blank" rel="noreferrer">🔧 Admin</a>
                    <span className="topbar-divider">|</span>
                  </>
                )}
                <Link to="/dashboard" className="topbar-account"><User size={12} /> {user.fullName}</Link>
                <span className="topbar-divider">|</span>
                <button onClick={logout} className="topbar-account" style={{ cursor: 'pointer', background: 'none', border: 'none', color: 'inherit', fontSize: 'inherit', padding: 0 }}>
                  <LogOut size={12} /> Đăng xuất
                </button>
              </>
            ) : (
              <>
                <Link to="/login" className="topbar-account"><LogIn size={12} /> Đăng nhập</Link>
                <span className="topbar-divider">|</span>
                <Link to="/register" className="topbar-account">Đăng ký</Link>
              </>
            )}
          </div>
        </div>
      </div>

      {/* Header */}
      <header className={`header ${scrolled ? 'header--scrolled' : ''}`}>
        <div className="container header-inner">
          <Link to="/" className="logo">
            <div className="logo-mark">
              <MapPin size={22} />
            </div>
            <div>
              <span className="logo-text">TourVN</span>
              <span className="logo-sub">Du Lịch Việt</span>
            </div>
          </Link>

          <nav className={`nav ${mobileMenu ? 'nav--open' : ''}`}>
            <Link to="/" className={location.pathname === '/' ? 'active' : ''}>Trang chủ</Link>
            <Link to="/tours" className={location.pathname.startsWith('/tours') ? 'active' : ''}>Tour du lịch</Link>
            <Link to="/promotions" className={location.pathname === '/promotions' ? 'active' : ''}>Khuyến mãi</Link>
            <Link to="/saved-tours" className={location.pathname === '/saved-tours' ? 'active' : ''}>Tour đã lưu</Link>
            <Link to="/my-bookings" className={location.pathname === '/my-bookings' ? 'active' : ''}>Đơn của tôi</Link>
          </nav>

          <div className="header-actions">
            <Link to="/tours" className="btn btn-primary btn-sm header-search-btn">
              <Search size={15} /> Tìm tour
            </Link>
            {isAuthenticated ? (
              <div className="user-dropdown-wrap" ref={dropdownRef}>
                <button
                  className="user-dropdown-trigger"
                  onClick={() => setUserDropdown(!userDropdown)}
                  type="button"
                >
                  <span className="user-avatar-sm">{user.avatar || user.fullName?.charAt(0)}</span>
                  <ChevronDown size={14} className={`dropdown-chevron ${userDropdown ? 'open' : ''}`} />
                </button>

                <AnimatePresence>
                  {userDropdown && (
                    <motion.div
                      className="user-dropdown-menu"
                      initial={{ opacity: 0, y: 8, scale: 0.96 }}
                      animate={{ opacity: 1, y: 0, scale: 1 }}
                      exit={{ opacity: 0, y: 8, scale: 0.96 }}
                      transition={{ duration: 0.18 }}
                    >
                      <div className="dropdown-banner">
                        <span>Bạn là thành viên Bronze Priority</span>
                        <ChevronRight size={14} />
                      </div>
                      
                      <Link to="/account/profile" className="dropdown-item" onClick={() => setUserDropdown(false)}>
                        <UserPen size={16} /> Chỉnh sửa hồ sơ
                      </Link>
                      <Link to="/account/payment" className="dropdown-item" onClick={() => setUserDropdown(false)}>
                        <CreditCard size={16} /> Thanh toán
                      </Link>
                      
                      <div className="dropdown-divider" />
                      
                      <Link to="/my-bookings" className="dropdown-item" onClick={() => setUserDropdown(false)}>
                        <CalendarCheck size={16} /> Đặt chỗ của tôi
                      </Link>
                      <Link to="/account/transactions" className="dropdown-item" onClick={() => setUserDropdown(false)}>
                        <Receipt size={16} /> Danh sách giao dịch
                      </Link>
                      <Link to="/account/refund" className="dropdown-item" onClick={() => setUserDropdown(false)}>
                        <RotateCcw size={16} /> Refunds
                      </Link>
                      <Link to="#" className="dropdown-item" onClick={() => setUserDropdown(false)}>
                        <Bell size={16} /> Thông báo giá vé máy bay
                      </Link>
                      <Link to="/account/profile" className="dropdown-item" onClick={() => setUserDropdown(false)}>
                        <UserCircle size={16} /> Thông tin hành khách đã lưu
                      </Link>
                      <button 
                        className="dropdown-item" 
                        onClick={() => {
                          setUserDropdown(false);
                          logout();
                        }}
                        style={{ width: '100%', border: 'none', background: 'none', cursor: 'pointer', textAlign: 'left', display: 'flex', alignItems: 'center', gap: '0.5rem' }}
                      >
                        <LogOut size={16} /> Đăng xuất
                      </button>
                      

                    </motion.div>
                  )}
                </AnimatePresence>
              </div>
            ) : (
              <Link to="/login" className="btn btn-outline btn-sm" style={{ gap: '0.25rem' }}>
                <LogIn size={15} /> Đăng nhập
              </Link>
            )}
            <button className="btn-icon mobile-toggle" onClick={() => setMobileMenu(!mobileMenu)} aria-label="Menu">
              {mobileMenu ? <X size={22} /> : <Menu size={22} />}
            </button>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="main-content">
        <motion.div
          key={location.pathname}
          initial={{ opacity: 0, y: 16 }}
          animate={{ opacity: 1, y: 0 }}
          exit={{ opacity: 0, y: -16 }}
          transition={{ duration: 0.3, ease: [0.25, 0.1, 0.25, 1] }}
        >
          <Outlet />
        </motion.div>
      </main>

      {/* Footer */}
      {/* Footer - Only shown on Home Page */}
      {location.pathname === '/' && (
        <footer className="footer" style={{ background: '#111827', color: '#fff', padding: '4rem 0 2rem', marginTop: 'auto' }}>
          <div className="container">
            <div className="footer-grid" style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '2rem' }}>
              <div className="footer-col footer-brand">
                <div className="footer-logo" style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginBottom: '1rem' }}>
                  <div className="footer-logo-mark" style={{ background: 'var(--primary-500)', padding: '0.5rem', borderRadius: '0.5rem', display: 'flex', alignItems: 'center', justifyContent: 'center' }}><MapPin size={20} color="#fff" /></div>
                  <span style={{ fontSize: '1.25rem', fontWeight: 700, color: '#fff' }}>TourVN</span>
                </div>
                <p className="footer-desc" style={{ color: '#9ca3af', fontSize: '0.875rem', lineHeight: '1.6' }}>Đồng hành cùng bạn trên mọi hành trình khám phá Việt Nam và thế giới.</p>
                <div className="footer-socials" style={{ display: 'flex', gap: '1rem', marginTop: '1rem' }}>
                  <a href="#" aria-label="Globe" style={{ color: '#9ca3af' }}><Globe size={18} /></a>
                  <a href="#" aria-label="Zalo" style={{ color: '#9ca3af' }}><MessageCircle size={18} /></a>
                </div>
              </div>
              <div className="footer-col">
                <h4 style={{ fontSize: '1rem', fontWeight: 600, marginBottom: '1.25rem', color: '#fff' }}>Liên kết nhanh</h4>
                <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
                  <Link to="/tours" style={{ color: '#9ca3af', textDecoration: 'none', fontSize: '0.875rem' }}>Tour du lịch</Link>
                  <Link to="/tours?cat=domestic" style={{ color: '#9ca3af', textDecoration: 'none', fontSize: '0.875rem' }}>Tour trong nước</Link>
                  <Link to="/tours?cat=international" style={{ color: '#9ca3af', textDecoration: 'none', fontSize: '0.875rem' }}>Tour nước ngoài</Link>
                  <Link to="/my-bookings" style={{ color: '#9ca3af', textDecoration: 'none', fontSize: '0.875rem' }}>Đơn đặt tour</Link>
                </div>
              </div>
              <div className="footer-col">
                <h4 style={{ fontSize: '1rem', fontWeight: 600, marginBottom: '1.25rem', color: '#fff' }}>Hỗ trợ khách hàng</h4>
                <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
                  <a href="#" style={{ color: '#9ca3af', textDecoration: 'none', fontSize: '0.875rem' }}>Chính sách bảo mật</a>
                  <a href="#" style={{ color: '#9ca3af', textDecoration: 'none', fontSize: '0.875rem' }}>Điều khoản sử dụng</a>
                  <a href="#" style={{ color: '#9ca3af', textDecoration: 'none', fontSize: '0.875rem' }}>Chính sách hoàn tiền</a>
                  <a href="#" style={{ color: '#9ca3af', textDecoration: 'none', fontSize: '0.875rem' }}>Câu hỏi thường gặp</a>
                </div>
              </div>
              <div className="footer-col">
                <h4 style={{ fontSize: '1rem', fontWeight: 600, marginBottom: '1.25rem', color: '#fff' }}>Liên hệ</h4>
                <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem', color: '#9ca3af', fontSize: '0.875rem' }}>
                  <p style={{ display: 'flex', alignItems: 'center', gap: '0.5rem' }}><Phone size={14} /> Hotline: <strong style={{ color: '#fff' }}>1900 1234</strong></p>
                  <p style={{ display: 'flex', alignItems: 'center', gap: '0.5rem' }}><Mail size={14} /> info@tourdulich.vn</p>
                  <p style={{ display: 'flex', alignItems: 'center', gap: '0.5rem' }}><MapPin size={14} /> Quận 1, TP. Hồ Chí Minh</p>
                </div>
              </div>
            </div>
            <div className="footer-bottom" style={{ borderTop: '1px solid #374151', marginTop: '3rem', paddingTop: '1.5rem', textAlign: 'center', color: '#6b7280', fontSize: '0.875rem' }}>
              <p>© 2026 TourVN. All rights reserved. Made with ❤️ in Vietnam</p>
            </div>
          </div>
        </footer>
      )}

      {/* Live Chat Button */}
      <motion.a href="https://zalo.me" target="_blank" rel="noreferrer" className="live-chat-btn"
        whileHover={{ scale: 1.12 }} whileTap={{ scale: 0.95 }}>
        <MessageCircle size={22} />
        <span className="chat-tooltip">Chat với chúng tôi</span>
      </motion.a>
    </div>
  );
}
