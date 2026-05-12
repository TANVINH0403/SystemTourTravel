import { Outlet, Link, useLocation } from 'react-router-dom';
import { motion } from 'framer-motion';
import { CreditCard, CalendarCheck, Receipt, RotateCcw, Settings, Coins, ChevronRight, LogOut } from 'lucide-react';
import { useAuth } from '@context/AuthContext';
import '@pages/account/Account.css';

export default function AccountLayout() {
  const location = useLocation();
  const { user, logout } = useAuth();

  return (
    <div className="account-layout-page">
      <div className="container account-layout-container">
        {/* Sidebar */}
        <div className="account-sidebar">
          {/* User Info */}
          <div className="sidebar-user-info">
            <div className="sidebar-avatar">{user?.avatar || user?.fullName?.charAt(0) || 'U'}</div>
            <div>
              <div className="sidebar-username">{user?.fullName || 'Người dùng'}</div>
              <div className="sidebar-user-sub">Google</div>
            </div>
          </div>

          {/* Banner */}
          <div className="dropdown-banner sidebar-banner">
            <span>Bạn là thành viên Bronze Priority</span>
            <ChevronRight size={14} />
          </div>

          {/* Menu */}
          <div className="sidebar-menu">
            <div className="sidebar-item points-item">
              <Coins size={18} />
              <span>0</span>
            </div>
            
            <Link 
              to="/account/payment" 
              className={`sidebar-item ${location.pathname === '/account/payment' ? 'active' : ''}`}
            >
              <CreditCard size={18} />
              <span>Thanh toán</span>
            </Link>

            <div className="dropdown-divider" />

            <Link 
              to="/my-bookings" 
              className={`sidebar-item ${location.pathname === '/my-bookings' ? 'active' : ''}`}
            >
              <CalendarCheck size={18} />
              <span>Đặt chỗ của tôi</span>
            </Link>
            <Link 
              to="/account/transactions" 
              className={`sidebar-item ${location.pathname === '/account/transactions' ? 'active' : ''}`}
            >
              <Receipt size={18} />
              <span>Danh sách giao dịch</span>
            </Link>
            <Link 
              to="/account/refund" 
              className={`sidebar-item ${location.pathname === '/account/refund' ? 'active' : ''}`}
            >
              <RotateCcw size={18} />
              <span>Refunds</span>
            </Link>
            <Link 
              to="/account/settings" 
              className={`sidebar-item ${location.pathname === '/account/settings' ? 'active' : ''}`}
            >
              <Settings size={18} />
              <span>Cài đặt thông báo</span>
            </Link>

            <div className="dropdown-divider" />

            <Link 
              to="/account/profile" 
              className={`sidebar-item ${location.pathname === '/account/profile' ? 'active' : ''}`}
            >
              <Settings size={18} />
              <span>Tài khoản</span>
            </Link>

            <div className="dropdown-divider" />

            <button 
              className="sidebar-item" 
              onClick={() => logout()} 
              style={{ width: '100%', border: 'none', background: 'none', cursor: 'pointer', textAlign: 'left', display: 'flex', alignItems: 'center', gap: '0.75rem' }}
            >
              <LogOut size={18} />
              <span>Đăng xuất</span>
            </button>
          </div>
        </div>

        {/* Content Area */}
        <div className="account-content-area">
          <Outlet />
        </div>
      </div>
    </div>
  );
}
