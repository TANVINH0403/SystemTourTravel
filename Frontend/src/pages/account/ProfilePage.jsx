import { useState } from 'react';
import { motion } from 'framer-motion';
import { useForm } from 'react-hook-form';
import { Link } from 'react-router-dom';
import { User, Mail, Phone, Save, AlertCircle, Camera, Bell } from 'lucide-react';
import toast from 'react-hot-toast';
import '@pages/account/Account.css'; // We'll create a shared CSS file for account pages

export default function ProfilePage() {
  const { register, handleSubmit, formState: { errors } } = useForm({
    defaultValues: { fullName: 'Nguyễn Văn A', email: 'nguyenvana@email.com', phone: '0901234567', address: 'TP. Hồ Chí Minh' }
  });

  const onSaveProfile = (data) => {
    toast.success('Cập nhật thông tin thành công!');
  };

  return (
    <div className="account-page">
      <div className="container">
        <div className="account-header">
          <h1>Thông tin cá nhân</h1>
        </div>

        <div className="account-tabs" style={{ display: 'flex', gap: '1.5rem', marginBottom: '1.5rem', borderBottom: '1px solid var(--gray-200)' }}>
          <Link to="/account/profile" style={{ padding: '0.75rem 0', color: 'var(--primary-600)', fontWeight: 600, borderBottom: '2px solid var(--primary-600)', textDecoration: 'none' }}>Thông tin tài khoản</Link>
        </div>

        <motion.div
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          className="account-card"
          style={{ padding: '1.5rem' }}
        >
          <div style={{ borderBottom: '1px solid var(--gray-200)', marginBottom: '1.5rem', paddingBottom: '0.75rem' }}>
            <h3 style={{ fontSize: '1rem', fontWeight: 700, color: 'var(--gray-800)' }}>Dữ liệu cá nhân</h3>
          </div>

          <form onSubmit={handleSubmit(onSaveProfile)} className="account-form">
            <div className="form-group">
              <label className="form-label">Tên đầy đủ</label>
              <input {...register('fullName')} className="form-input" style={{ width: '100%', padding: '0.5rem', borderRadius: '0.375rem', border: '1px solid var(--gray-300)' }} />
              <span style={{ fontSize: '0.75rem', color: 'var(--gray-500)', marginTop: '0.25rem', display: 'block' }}>Tên trong hồ sơ được rút ngắn từ họ tên của bạn.</span>
            </div>

            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginTop: '1rem' }}>
              <div className="form-group">
                <label className="form-label">Giới tính</label>
                <select className="form-select" style={{ width: '100%', padding: '0.5rem', borderRadius: '0.375rem', border: '1px solid var(--gray-300)' }}>
                  <option>Chọn giới tính</option>
                  <option>Nam</option>
                  <option>Nữ</option>
                  <option>Khác</option>
                </select>
              </div>

              <div className="form-group">
                <label className="form-label">Ngày sinh</label>
                <div style={{ display: 'flex', gap: '0.5rem' }}>
                  <select className="form-select" style={{ flex: 1, padding: '0.5rem', borderRadius: '0.375rem', border: '1px solid var(--gray-300)' }}><option>Ngày</option></select>
                  <select className="form-select" style={{ flex: 1, padding: '0.5rem', borderRadius: '0.375rem', border: '1px solid var(--gray-300)' }}><option>Tháng</option></select>
                  <select className="form-select" style={{ flex: 1, padding: '0.5rem', borderRadius: '0.375rem', border: '1px solid var(--gray-300)' }}><option>Năm</option></select>
                </div>
              </div>
            </div>

            <div className="form-group" style={{ marginTop: '1rem' }}>
              <label className="form-label">Thành phố cư trú</label>
              <input className="form-input" placeholder="Thành phố cư trú" style={{ width: '100%', padding: '0.5rem', borderRadius: '0.375rem', border: '1px solid var(--gray-300)' }} />
            </div>

            <div className="form-actions" style={{ display: 'flex', justifyContent: 'flex-end', gap: '0.5rem', marginTop: '1.5rem' }}>
              <button type="button" className="btn btn-outline" style={{ padding: '0.5rem 1rem', borderRadius: '0.375rem' }}>Có lẽ để sau</button>
              <button type="submit" className="btn btn-primary" style={{ padding: '0.5rem 1rem', borderRadius: '0.375rem' }}>Lưu</button>
            </div>
          </form>
        </motion.div>

      </div>
    </div>
  );
}
