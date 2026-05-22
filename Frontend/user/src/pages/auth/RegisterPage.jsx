import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import { Mail, Lock, Eye, EyeOff, User, Phone, UserPlus, MapPin, ArrowRight, AlertCircle, CheckCircle } from 'lucide-react';
import { useAuth } from '@context/AuthContext';
import toast from 'react-hot-toast';
import '@pages/auth/Auth.css';

export default function RegisterPage() {
  const [formData, setFormData] = useState({ fullName: '', email: '', phone: '', password: '', confirmPassword: '' });
  const [showPassword, setShowPassword] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [agreed, setAgreed] = useState(false);
  const { register } = useAuth();
  const navigate = useNavigate();

  const handleChange = (field) => (e) => setFormData(prev => ({ ...prev, [field]: e.target.value }));

  const passwordStrength = (pw) => {
    if (!pw) return { score: 0, label: '', color: '' };
    let score = 0;
    if (pw.length >= 6) score++;
    if (pw.length >= 8) score++;
    if (/[A-Z]/.test(pw)) score++;
    if (/[0-9]/.test(pw)) score++;
    if (/[^A-Za-z0-9]/.test(pw)) score++;
    if (score <= 1) return { score: 1, label: 'Yếu', color: 'var(--danger-500)' };
    if (score <= 2) return { score: 2, label: 'Trung bình', color: 'var(--warning-500)' };
    if (score <= 3) return { score: 3, label: 'Khá', color: 'var(--accent-500)' };
    return { score: 4, label: 'Mạnh', color: 'var(--success-500)' };
  };

  const strength = passwordStrength(formData.password);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    if (!formData.fullName || !formData.email || !formData.password) {
      setError('Vui lòng nhập đầy đủ thông tin bắt buộc');
      return;
    }
    if (formData.password.length < 6) {
      setError('Mật khẩu phải có ít nhất 6 ký tự');
      return;
    }
    if (formData.password !== formData.confirmPassword) {
      setError('Mật khẩu xác nhận không khớp');
      return;
    }
    if (!agreed) {
      setError('Vui lòng đồng ý với điều khoản sử dụng');
      return;
    }

    setLoading(true);
    try {
      await register(formData);
      toast.success('Đăng ký thành công! Chào mừng bạn đến với TourVN!');
      navigate('/');
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-page">
      {/* Background */}
      <div className="auth-bg">
        <div className="auth-bg-pattern" />
        <img 
          src="https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=1920&h=1080&fit=crop" 
          alt="Beach paradise" 
          className="auth-bg-img"
        />
        <div className="auth-bg-overlay" />
      </div>

      {/* Floating particles */}
      <div className="auth-particles">
        {[...Array(12)].map((_, i) => (
          <div key={i} className="auth-particle" style={{
            '--i': i,
            '--x': `${Math.random() * 100}%`,
            '--delay': `${Math.random() * 6}s`,
            '--size': `${Math.random() * 5 + 3}px`
          }} />
        ))}
      </div>

      <motion.div 
        className="auth-container auth-container--register"
        initial={{ opacity: 0, y: 30, scale: 0.96 }}
        animate={{ opacity: 1, y: 0, scale: 1 }}
        transition={{ duration: 0.6, ease: [0.25, 0.1, 0.25, 1] }}
      >
        {/* Left side - Branding */}
        <div className="auth-brand auth-brand--register">
          <div className="auth-brand-content">
            <motion.div 
              className="auth-brand-logo"
              initial={{ opacity: 0, x: -30 }}
              animate={{ opacity: 1, x: 0 }}
              transition={{ delay: 0.3 }}
            >
              <div className="auth-logo-mark">
                <MapPin size={28} />
              </div>
              <div>
                <span className="auth-logo-text">TourVN</span>
                <span className="auth-logo-sub">Du Lịch Việt</span>
              </div>
            </motion.div>

            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.5 }}
            >
              <h2 className="auth-brand-title">Tham gia cộng đồng<br />du lịch lớn nhất!</h2>
              <p className="auth-brand-desc">
                Tạo tài khoản miễn phí để bắt đầu hành trình khám phá thế giới cùng TourVN.
              </p>
            </motion.div>

            <motion.div 
              className="auth-brand-features"
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.7 }}
            >
              {[
                'Ưu đãi 30% cho thành viên mới',
                'Tích điểm thưởng trên mỗi chuyến đi',
                'Quản lý booking dễ dàng, mọi lúc mọi nơi',
              ].map((text, i) => (
                <div key={i} className="auth-feature-item">
                  <CheckCircle size={14} />
                  <span>{text}</span>
                </div>
              ))}
            </motion.div>
          </div>
        </div>

        {/* Right side - Form */}
        <div className="auth-form-section">
          <div className="auth-form-header">
            <h1>Đăng ký</h1>
            <p>Tạo tài khoản mới để bắt đầu</p>
          </div>

          {error && (
            <motion.div 
              className="auth-error"
              initial={{ opacity: 0, y: -8 }}
              animate={{ opacity: 1, y: 0 }}
            >
              <AlertCircle size={16} />
              <span>{error}</span>
            </motion.div>
          )}

          <form onSubmit={handleSubmit} className="auth-form">
            <div className="auth-row">
              <div className="auth-field">
                <label className="auth-label">Họ tên *</label>
                <div className="auth-input-wrap">
                  <User size={18} className="auth-input-icon" />
                  <input
                    type="text"
                    placeholder="Nhập họ tên"
                    value={formData.fullName}
                    onChange={handleChange('fullName')}
                    className="auth-input"
                  />
                </div>
              </div>

              <div className="auth-field">
                <label className="auth-label">Số điện thoại</label>
                <div className="auth-input-wrap">
                  <Phone size={18} className="auth-input-icon" />
                  <input
                    type="tel"
                    placeholder="Nhập số điện thoại"
                    value={formData.phone}
                    onChange={handleChange('phone')}
                    className="auth-input"
                  />
                </div>
              </div>
            </div>

            <div className="auth-field">
              <label className="auth-label">Email *</label>
              <div className="auth-input-wrap">
                <Mail size={18} className="auth-input-icon" />
                <input
                  type="email"
                  placeholder="Nhập email của bạn"
                  value={formData.email}
                  onChange={handleChange('email')}
                  className="auth-input"
                  autoComplete="email"
                />
              </div>
            </div>

            <div className="auth-field">
              <label className="auth-label">Mật khẩu *</label>
              <div className="auth-input-wrap">
                <Lock size={18} className="auth-input-icon" />
                <input
                  type={showPassword ? 'text' : 'password'}
                  placeholder="Tối thiểu 6 ký tự"
                  value={formData.password}
                  onChange={handleChange('password')}
                  className="auth-input"
                  autoComplete="new-password"
                />
                <button type="button" className="auth-toggle-pw" onClick={() => setShowPassword(!showPassword)}>
                  {showPassword ? <EyeOff size={16} /> : <Eye size={16} />}
                </button>
              </div>
              {formData.password && (
                <div className="password-strength">
                  <div className="strength-bar">
                    {[1, 2, 3, 4].map(level => (
                      <div key={level} className="strength-segment" style={{ background: level <= strength.score ? strength.color : 'var(--gray-200)' }} />
                    ))}
                  </div>
                  <span style={{ color: strength.color }}>{strength.label}</span>
                </div>
              )}
            </div>

            <div className="auth-field">
              <label className="auth-label">Xác nhận mật khẩu *</label>
              <div className="auth-input-wrap">
                <Lock size={18} className="auth-input-icon" />
                <input
                  type={showPassword ? 'text' : 'password'}
                  placeholder="Nhập lại mật khẩu"
                  value={formData.confirmPassword}
                  onChange={handleChange('confirmPassword')}
                  className="auth-input"
                  autoComplete="new-password"
                />
                {formData.confirmPassword && formData.password === formData.confirmPassword && (
                  <CheckCircle size={16} className="auth-match-icon" />
                )}
              </div>
            </div>

            <div className="auth-remember">
              <label className="auth-checkbox">
                <input type="checkbox" checked={agreed} onChange={e => setAgreed(e.target.checked)} />
                <span className="checkmark" />
                <span>Tôi đồng ý với <a href="#">Điều khoản sử dụng</a> và <a href="#">Chính sách bảo mật</a></span>
              </label>
            </div>

            <button type="submit" className="btn btn-primary auth-submit" disabled={loading}>
              {loading ? (
                <span className="auth-spinner" />
              ) : (
                <>
                  <UserPlus size={18} />
                  Đăng ký
                </>
              )}
            </button>
          </form>

          <p className="auth-switch">
            Đã có tài khoản? <Link to="/login">Đăng nhập</Link>
          </p>
        </div>
      </motion.div>
    </div>
  );
}
