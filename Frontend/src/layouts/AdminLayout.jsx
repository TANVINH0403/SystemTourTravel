import { Outlet, NavLink, useLocation, useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import { LayoutDashboard, Map, CalendarCheck, Users, RotateCcw, FileText, Bell, ChevronLeft, LogOut, MapPin } from 'lucide-react';
import { useState } from 'react';
import { useAuth } from '@context/AuthContext';
import '@layouts/AdminLayout.css';

const navItems = [
  { path: '/', icon: LayoutDashboard, label: 'Dashboard', end: true },
  { path: '/tours', icon: Map, label: 'Quản lý Tour' },
  { path: '/bookings', icon: CalendarCheck, label: 'Booking' },
  { path: '/refunds', icon: RotateCcw, label: 'Hoàn tiền' },
  { path: '/customers', icon: Users, label: 'Khách hàng' },
  { path: '/staff', icon: Users, label: 'Nhân viên' },
  { path: '/audit-logs', icon: FileText, label: 'Audit Logs' },
];

export default function AdminLayout() {
  const [collapsed, setCollapsed] = useState(false);
  const location = useLocation();
  const navigate = useNavigate();
  const { user, logout } = useAuth();

  const visibleNavItems = navItems.filter(item => {
    if (user?.role === 'admin' && item.path === '/customers') return false;
    return true;
  });

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className={`admin-layout ${collapsed ? 'collapsed' : ''}`}>
      <aside className="sidebar">
        <div className="sidebar-header">
          {!collapsed && (
            <div className="sidebar-logo">
              <MapPin size={24} className="logo-icon" />
              <span>TourVN Admin</span>
            </div>
          )}
          <button className="collapse-btn" onClick={() => setCollapsed(!collapsed)}>
            <ChevronLeft size={18} style={{ transform: collapsed ? 'rotate(180deg)' : 'none', transition: 'transform 0.3s' }} />
          </button>
        </div>

        <nav className="sidebar-nav">
          {visibleNavItems.map(item => (
            <NavLink key={item.path} to={item.path} end={item.end} className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}>
              <item.icon size={20} />
              {!collapsed && <span>{item.label}</span>}
            </NavLink>
          ))}
        </nav>

        <div className="sidebar-footer">
          <a href="http://localhost:5173" className="nav-item" target="_blank" rel="noreferrer">
            <Map size={20} />
            {!collapsed && <span>Về trang chủ</span>}
          </a>
          <button className="nav-item" onClick={handleLogout} style={{ width: '100%', textAlign: 'left' }}>
            <LogOut size={20} />
            {!collapsed && <span>Đăng xuất</span>}
          </button>
        </div>
      </aside>

      <div className="admin-main">
        <header className="admin-header">
          <div className="admin-header-left">
            <h2 className="admin-page-title">
              {navItems.find(n => location.pathname === n.path || (!n.end && location.pathname.startsWith(n.path)))?.label || 'Admin'}
            </h2>
          </div>
          <div className="admin-header-right">
            <button className="btn btn-ghost btn-icon notification-btn">
              <Bell size={20} />
              <span className="notif-badge">3</span>
            </button>
            <div className="admin-avatar">
              <div className="avatar-circle">{user?.avatar || 'AD'}</div>
              <span>{user?.fullName || 'Admin'}</span>
            </div>
          </div>
        </header>

        <div className="admin-content">
          <motion.div
            key={location.pathname}
            initial={{ opacity: 0, y: 12 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.25 }}
          >
            <Outlet />
          </motion.div>
        </div>
      </div>
    </div>
  );
}
