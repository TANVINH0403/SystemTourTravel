import { useState } from 'react';
import { motion } from 'framer-motion';
import { useForm } from 'react-hook-form';
import { User, Lock, Mail, Phone, Save, AlertCircle } from 'lucide-react';
import toast from 'react-hot-toast';
import '@pages/dashboard/CustomerDashboard.css';

export default function CustomerDashboard() {
  const [tab, setTab] = useState('profile');
  const { register, handleSubmit, formState: { errors } } = useForm({
    defaultValues: { fullName: 'Nguyễn Văn A', email: 'nguyenvana@email.com', phone: '0901234567', address: 'TP. Hồ Chí Minh' }
  });
  const { register: regPw, handleSubmit: handlePw, formState: { errors: pwErrors }, watch } = useForm();

  const onSaveProfile = (data) => { toast.success('Cập nhật thành công!'); };
  const onChangePw = (data) => { toast.success('Đổi mật khẩu thành công!'); };

  return (
    <div className="dashboard-page">
      <div className="container">
        <h1 className="page-heading">Tài khoản của tôi</h1>
        <div className="dash-grid">
          <aside className="dash-sidebar">
            <div className="dash-avatar"><div className="avatar-circle-lg">NA</div><strong>Nguyễn Văn A</strong><span>nguyenvana@email.com</span></div>
            <nav className="dash-nav">
              <button className={tab === 'profile' ? 'active' : ''} onClick={() => setTab('profile')}><User size={18} /> Thông tin cá nhân</button>
              <button className={tab === 'password' ? 'active' : ''} onClick={() => setTab('password')}><Lock size={18} /> Đổi mật khẩu</button>
            </nav>
          </aside>

          <main className="dash-main">
            {tab === 'profile' && (
              <motion.div initial={{ opacity: 0 }} animate={{ opacity: 1 }} className="card" style={{ padding: '1.5rem' }}>
                <h2 style={{ fontSize: '1.125rem', fontWeight: 700, marginBottom: '1.25rem' }}>Thông tin cá nhân</h2>
                <form onSubmit={handleSubmit(onSaveProfile)}>
                  <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem' }}>
                    <div className="form-group"><label className="form-label">Họ tên</label><input {...register('fullName', { required: 'Bắt buộc' })} className={`form-input ${errors.fullName ? 'error' : ''}`} />{errors.fullName && <span className="form-error"><AlertCircle size={12} /> {errors.fullName.message}</span>}</div>
                    <div className="form-group"><label className="form-label">Email</label><input {...register('email')} className="form-input" disabled /></div>
                    <div className="form-group"><label className="form-label">Số điện thoại</label><input {...register('phone', { required: 'Bắt buộc' })} className="form-input" /></div>
                    <div className="form-group"><label className="form-label">Địa chỉ</label><input {...register('address')} className="form-input" /></div>
                  </div>
                  <button type="submit" className="btn btn-primary" style={{ marginTop: '1.25rem' }}><Save size={16} /> Lưu thay đổi</button>
                </form>
              </motion.div>
            )}
            {tab === 'password' && (
              <motion.div initial={{ opacity: 0 }} animate={{ opacity: 1 }} className="card" style={{ padding: '1.5rem', maxWidth: 480 }}>
                <h2 style={{ fontSize: '1.125rem', fontWeight: 700, marginBottom: '1.25rem' }}>Đổi mật khẩu</h2>
                <form onSubmit={handlePw(onChangePw)}>
                  <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
                    <div className="form-group"><label className="form-label">Mật khẩu hiện tại</label><input type="password" {...regPw('currentPw', { required: 'Bắt buộc' })} className={`form-input ${pwErrors.currentPw ? 'error' : ''}`} /></div>
                    <div className="form-group"><label className="form-label">Mật khẩu mới</label><input type="password" {...regPw('newPw', { required: 'Bắt buộc', minLength: { value: 6, message: 'Tối thiểu 6 ký tự' } })} className={`form-input ${pwErrors.newPw ? 'error' : ''}`} />{pwErrors.newPw && <span className="form-error"><AlertCircle size={12} /> {pwErrors.newPw.message}</span>}</div>
                    <div className="form-group"><label className="form-label">Xác nhận mật khẩu</label><input type="password" {...regPw('confirmPw', { validate: v => v === watch('newPw') || 'Không khớp' })} className={`form-input ${pwErrors.confirmPw ? 'error' : ''}`} />{pwErrors.confirmPw && <span className="form-error"><AlertCircle size={12} /> {pwErrors.confirmPw.message}</span>}</div>
                  </div>
                  <button type="submit" className="btn btn-primary" style={{ marginTop: '1.25rem' }}><Lock size={16} /> Đổi mật khẩu</button>
                </form>
              </motion.div>
            )}
          </main>
        </div>
      </div>
    </div>
  );
}
