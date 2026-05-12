import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import { Mail, Lock, Eye, EyeOff, LogIn, Shield, AlertCircle } from 'lucide-react';
import { useAuth } from '@context/AuthContext';
import toast from 'react-hot-toast';
import '@pages/auth/AdminLogin.css';

export default function AdminLoginPage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    if (!email || !password) {
      setError('Vui lòng nhập đầy đủ thông tin');
      return;
    }
    setLoading(true);
    try {
      const user = await login(email, password);
      if (user.role !== 'admin' && user.role !== 'staff') {
        setError('Tài khoản không có quyền truy cập Admin');
        return;
      }
      toast.success(`Chào mừng ${user.fullName}!`);
      navigate('/', { replace: true });
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const quickFill = (role) => {
    if (role === 'admin') {
      setEmail('admin@tourdulich.vn');
      setPassword('admin123');
    } else {
      setEmail('staff@tourdulich.vn');
      setPassword('staff123');
    }
  };

  return (
    <div className="admin-login-page">
      <motion.div
        className="admin-login-card"
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.4, ease: [0.25, 0.1, 0.25, 1] }}
      >
        {/* Header */}
        <div className="admin-login-header">
          <div className="admin-login-icon">
            <Shield size={28} />
          </div>
          <h1>Admin Panel</h1>
          <p>Đăng nhập để quản trị hệ thống</p>
        </div>

        {/* Error */}
        {error && (
          <motion.div
            className="admin-login-error"
            initial={{ opacity: 0, y: -8 }}
            animate={{ opacity: 1, y: 0 }}
          >
            <AlertCircle size={16} />
            <span>{error}</span>
          </motion.div>
        )}

        {/* Form */}
        <form onSubmit={handleSubmit} className="admin-login-form">
          <div className="admin-login-field">
            <label>Email</label>
            <div className="admin-login-input-wrap">
              <Mail size={18} className="admin-login-input-icon" />
              <input
                type="email"
                placeholder="Nhập email"
                value={email}
                onChange={e => setEmail(e.target.value)}
                autoComplete="email"
              />
            </div>
          </div>

          <div className="admin-login-field">
            <label>Mật khẩu</label>
            <div className="admin-login-input-wrap">
              <Lock size={18} className="admin-login-input-icon" />
              <input
                type={showPassword ? 'text' : 'password'}
                placeholder="Nhập mật khẩu"
                value={password}
                onChange={e => setPassword(e.target.value)}
                autoComplete="current-password"
              />
              <button type="button" className="admin-login-toggle-pw" onClick={() => setShowPassword(!showPassword)}>
                {showPassword ? <EyeOff size={16} /> : <Eye size={16} />}
              </button>
            </div>
          </div>

          <button type="submit" className="admin-login-submit" disabled={loading}>
            {loading ? (
              <span className="admin-login-spinner" />
            ) : (
              <>
                <LogIn size={18} />
                Đăng nhập
              </>
            )}
          </button>
        </form>

        {/* Quick fill role buttons */}
        <div className="admin-login-roles">
          <span>Đăng nhập nhanh:</span>
          <div className="admin-login-role-btns">
            <button type="button" onClick={() => quickFill('admin')}>
              <Shield size={14} /> Admin
            </button>
            <button type="button" onClick={() => quickFill('staff')}>
              <Shield size={14} /> Staff
            </button>
          </div>
        </div>
      </motion.div>
    </div>
  );
}
