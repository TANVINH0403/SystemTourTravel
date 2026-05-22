import { useParams } from 'react-router-dom';
import { motion } from 'framer-motion';
import { Users, CreditCard, Check, ArrowRight, ArrowLeft, Minus, Plus, AlertCircle, Clock, Shield, CalendarDays, UserRound, Baby, Sparkles, Info } from 'lucide-react';
import { tours } from '@/data/mockData';
import { useBooking } from '@hooks/useBooking';
import '@pages/booking/BookingPage.css';

const STEPS = ['Chọn ngày & số người', 'Thông tin hành khách', 'Thanh toán'];

const formatPrice = (p) => p.toLocaleString('vi-VN') + 'đ';
const formatTime = (s) => `${Math.floor(s / 60).toString().padStart(2, '0')}:${(s % 60).toString().padStart(2, '0')}`;

export default function BookingPage() {
  const { slug } = useParams();
  const tour = tours.find(t => t.slug === slug);
  
  const {
    step,
    holdTimer,
    selectedDate,
    setSelectedDate,
    counts,
    updateCount,
    totalPrice,
    slotsLeft,
    totalPeople,
    processing,
    nextStep,
    prevStep,
    form: { register, handleSubmit, errors, fields, submitBooking }
  } = useBooking(tour);

  if (!tour) return <div className="container" style={{ padding: '4rem', textAlign: 'center' }}><h2>Tour không tồn tại</h2></div>;

  return (
    <div className="booking-page">
      <div className="container">
        {/* Progress */}
        <div className="booking-progress">
          {STEPS.map((s, i) => (
            <div key={i} className={`progress-step ${i <= step ? 'active' : ''} ${i < step ? 'done' : ''}`}>
              <div className="step-circle">{i < step ? <Check size={16} /> : i + 1}</div>
              <span>{s}</span>
            </div>
          ))}
        </div>

        {/* Timer */}
        {step >= 1 && (
          <div className={`hold-timer ${holdTimer < 120 ? 'urgent' : ''}`}>
            <Clock size={16} />
            <span>Giữ chỗ còn: <strong>{formatTime(holdTimer)}</strong></span>
          </div>
        )}

        <div className="booking-grid">
          <div className="booking-main">
            <form onSubmit={handleSubmit(submitBooking)}>
              {/* Step 1: Select Date & Count */}
              {step === 0 && (
                <motion.div initial={{ opacity: 0, x: 30 }} animate={{ opacity: 1, x: 0 }} className="booking-card step1-card">
                  <div className="step1-header">
                    <div className="step1-icon-wrap"><CalendarDays size={24} /></div>
                    <div>
                      <h2>Chọn ngày khởi hành & số người</h2>
                      <p className="card-sub">Chọn lịch trình phù hợp và số lượng hành khách</p>
                    </div>
                  </div>

                  {/* Date Cards */}
                  <div className="date-section">
                    <label className="section-label"><CalendarDays size={15} /> Ngày khởi hành</label>
                    <div className="date-cards">
                      {tour.departureDates.map(d => {
                        const date = new Date(d);
                        const isSelected = selectedDate === d;
                        return (
                          <motion.button
                            type="button"
                            key={d}
                            className={`date-card ${isSelected ? 'selected' : ''}`}
                            onClick={() => setSelectedDate(d)}
                            whileHover={{ scale: 1.03 }}
                            whileTap={{ scale: 0.97 }}
                          >
                            {isSelected && <div className="date-check"><Check size={14} /></div>}
                            <span className="date-weekday">{date.toLocaleDateString('vi-VN', { weekday: 'short' })}</span>
                            <span className="date-day">{date.getDate()}</span>
                            <span className="date-month">Tháng {date.getMonth() + 1}</span>
                            <span className="date-year">{date.getFullYear()}</span>
                          </motion.button>
                        );
                      })}
                    </div>
                  </div>

                  {/* Passenger Count */}
                  <div className="passenger-section">
                    <label className="section-label"><Users size={15} /> Số lượng hành khách</label>
                    <div className="count-cards">
                      {[
                        { key: 'adults', label: 'Người lớn', sub: 'Từ 12 tuổi trở lên', price: tour.priceAdult, icon: UserRound, color: 'var(--primary-500)', bg: 'var(--primary-50)' },
                        { key: 'children', label: 'Trẻ em', sub: '2 – 11 tuổi', price: tour.priceChild, icon: Users, color: 'var(--accent-500)', bg: 'var(--accent-50)' },
                        { key: 'infants', label: 'Em bé', sub: 'Dưới 2 tuổi', price: tour.priceInfant, icon: Baby, color: 'var(--success-500)', bg: 'var(--success-50)' },
                      ].map((item, idx) => (
                        <motion.div
                          key={item.key}
                          className={`count-card ${counts[item.key] > 0 ? 'has-value' : ''}`}
                          initial={{ opacity: 0, y: 16 }}
                          animate={{ opacity: 1, y: 0 }}
                          transition={{ delay: idx * 0.08 }}
                        >
                          <div className="count-card-left">
                            <div className="count-card-icon" style={{ background: item.bg, color: item.color }}>
                              <item.icon size={20} />
                            </div>
                            <div className="count-card-info">
                              <strong>{item.label}</strong>
                              <span className="count-sub">{item.sub}</span>
                              <span className="count-price">{formatPrice(item.price)}<small>/người</small></span>
                            </div>
                          </div>
                          <div className="count-card-right">
                            <div className="counter-modern">
                              <button type="button" className="counter-btn-modern minus" onClick={() => updateCount(item.key, -1)} disabled={item.key === 'adults' ? counts.adults <= 1 : counts[item.key] <= 0}>
                                <Minus size={16} />
                              </button>
                              <motion.span
                                className="counter-val-modern"
                                key={counts[item.key]}
                                initial={{ scale: 1.4, color: item.color }}
                                animate={{ scale: 1, color: 'var(--gray-800)' }}
                                transition={{ duration: 0.25 }}
                              >
                                {counts[item.key]}
                              </motion.span>
                              <button type="button" className="counter-btn-modern plus" onClick={() => updateCount(item.key, 1)}>
                                <Plus size={16} />
                              </button>
                            </div>
                            {counts[item.key] > 0 && (
                              <motion.span className="count-subtotal" initial={{ opacity: 0 }} animate={{ opacity: 1 }}>
                                {formatPrice(counts[item.key] * item.price)}
                              </motion.span>
                            )}
                          </div>
                        </motion.div>
                      ))}
                    </div>
                  </div>

                  {/* Slots Progress */}
                  <div className="slots-section">
                    <div className="slots-header">
                      <span className="slots-label"><Info size={14} /> Tình trạng chỗ ngồi</span>
                      <span className="slots-count">Còn <strong>{slotsLeft - totalPeople >= 0 ? slotsLeft - totalPeople : 0}</strong> / {tour.maxSlots} chỗ</span>
                    </div>
                    <div className="slots-bar">
                      <motion.div
                        className="slots-bar-filled"
                        initial={{ width: 0 }}
                        animate={{ width: `${((tour.bookedSlots + totalPeople) / tour.maxSlots) * 100}%` }}
                        transition={{ duration: 0.5 }}
                        style={{ background: totalPeople > slotsLeft ? 'var(--danger-500)' : 'linear-gradient(90deg, var(--primary-400), var(--primary-600))' }}
                      />
                      <motion.div
                        className="slots-bar-pending"
                        initial={{ width: 0 }}
                        animate={{ width: `${(totalPeople / tour.maxSlots) * 100}%`, left: `${(tour.bookedSlots / tour.maxSlots) * 100}%` }}
                        transition={{ duration: 0.5 }}
                      />
                    </div>
                    <div className="slots-legend">
                      <span><i className="dot dot-booked"></i> Đã đặt ({tour.bookedSlots})</span>
                      <span><i className="dot dot-yours"></i> Bạn chọn ({totalPeople})</span>
                      <span><i className="dot dot-available"></i> Còn trống</span>
                    </div>
                    {totalPeople > slotsLeft && (
                      <motion.div className="slots-error" initial={{ opacity: 0, height: 0 }} animate={{ opacity: 1, height: 'auto' }}>
                        <AlertCircle size={16} /> Vượt quá số chỗ còn trống! Vui lòng giảm số lượng.
                      </motion.div>
                    )}
                  </div>

                  {/* Live Price Summary */}
                  <motion.div className="live-pricing" layout>
                    <div className="live-pricing-header">
                      <Sparkles size={16} /> <span>Tổng chi phí ước tính</span>
                    </div>
                    <div className="live-pricing-rows">
                      {counts.adults > 0 && <div className="lp-row"><span>Người lớn × {counts.adults}</span><span>{formatPrice(counts.adults * tour.priceAdult)}</span></div>}
                      {counts.children > 0 && <div className="lp-row"><span>Trẻ em × {counts.children}</span><span>{formatPrice(counts.children * tour.priceChild)}</span></div>}
                      {counts.infants > 0 && <div className="lp-row"><span>Em bé × {counts.infants}</span><span>{formatPrice(counts.infants * tour.priceInfant)}</span></div>}
                    </div>
                    <div className="lp-total">
                      <span>Tổng cộng</span>
                      <motion.span
                        className="lp-total-amount"
                        key={totalPrice}
                        initial={{ scale: 1.15 }}
                        animate={{ scale: 1 }}
                      >
                        {formatPrice(totalPrice)}
                      </motion.span>
                    </div>
                  </motion.div>
                </motion.div>
              )}

              {/* Step 2: Passenger Info */}
              {step === 1 && (
                <motion.div initial={{ opacity: 0, x: 30 }} animate={{ opacity: 1, x: 0 }} className="booking-card">
                  <h2><Users size={20} /> Thông tin hành khách</h2>
                  <p className="card-sub">Vui lòng nhập chính xác thông tin theo CCCD/Passport</p>

                  {fields.map((field, index) => (
                    <motion.div key={field.id} className="passenger-card" initial={{ opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: index * 0.08 }}>
                      <div className="passenger-header">
                        <span className="passenger-num">Hành khách {index + 1}</span>
                        <span className={`badge badge-${field.type === 'adult' ? 'primary' : field.type === 'child' ? 'warning' : 'neutral'}`}>
                          {field.type === 'adult' ? 'Người lớn' : field.type === 'child' ? 'Trẻ em' : 'Em bé'}
                        </span>
                      </div>
                      <div className="passenger-fields">
                        <div className="form-group">
                          <label className="form-label">Họ và tên *</label>
                          <input {...register(`passengers.${index}.fullName`, { required: 'Bắt buộc' })} className={`form-input ${errors.passengers?.[index]?.fullName ? 'error' : ''}`} placeholder="Nguyễn Văn A" />
                          {errors.passengers?.[index]?.fullName && <span className="form-error"><AlertCircle size={12} /> {errors.passengers[index].fullName.message}</span>}
                        </div>
                        <div className="form-group">
                          <label className="form-label">Ngày sinh *</label>
                          <input type="date" {...register(`passengers.${index}.dob`, { required: 'Bắt buộc' })} className={`form-input ${errors.passengers?.[index]?.dob ? 'error' : ''}`} />
                          {errors.passengers?.[index]?.dob && <span className="form-error"><AlertCircle size={12} /> {errors.passengers[index].dob.message}</span>}
                        </div>
                        <div className="form-group">
                          <label className="form-label">CCCD / Passport *</label>
                          <input {...register(`passengers.${index}.idNumber`, { required: 'Bắt buộc', minLength: { value: 9, message: 'Tối thiểu 9 ký tự' } })} className={`form-input ${errors.passengers?.[index]?.idNumber ? 'error' : ''}`} placeholder="012345678901" />
                          {errors.passengers?.[index]?.idNumber && <span className="form-error"><AlertCircle size={12} /> {errors.passengers[index].idNumber.message}</span>}
                        </div>
                      </div>
                    </motion.div>
                  ))}

                  <div className="contact-section">
                    <h3>Thông tin liên hệ</h3>
                    <div className="contact-fields">
                      <div className="form-group">
                        <label className="form-label">Họ tên *</label>
                        <input {...register('contactName', { required: 'Bắt buộc' })} className={`form-input ${errors.contactName ? 'error' : ''}`} />
                        {errors.contactName && <span className="form-error"><AlertCircle size={12} /> {errors.contactName.message}</span>}
                      </div>
                      <div className="form-group">
                        <label className="form-label">Số điện thoại *</label>
                        <input {...register('contactPhone', { required: 'Bắt buộc', pattern: { value: /^0\d{9}$/, message: 'SĐT không hợp lệ' } })} className={`form-input ${errors.contactPhone ? 'error' : ''}`} placeholder="0901234567" />
                        {errors.contactPhone && <span className="form-error"><AlertCircle size={12} /> {errors.contactPhone.message}</span>}
                      </div>
                      <div className="form-group">
                        <label className="form-label">Email *</label>
                        <input type="email" {...register('contactEmail', { required: 'Bắt buộc', pattern: { value: /^\S+@\S+$/i, message: 'Email không hợp lệ' } })} className={`form-input ${errors.contactEmail ? 'error' : ''}`} />
                        {errors.contactEmail && <span className="form-error"><AlertCircle size={12} /> {errors.contactEmail.message}</span>}
                      </div>
                    </div>
                  </div>
                </motion.div>
              )}

              {/* Step 3: Payment */}
              {step === 2 && (
                <motion.div initial={{ opacity: 0, x: 30 }} animate={{ opacity: 1, x: 0 }} className="booking-card">
                  <h2><CreditCard size={20} /> Thanh toán</h2>
                  <div className="payment-methods">
                    {[
                      { value: 'bank', label: 'Chuyển khoản ngân hàng', desc: 'Chuyển khoản qua tài khoản ngân hàng' },
                      { value: 'momo', label: 'Ví MoMo', desc: 'Thanh toán qua ví điện tử MoMo' },
                      { value: 'vnpay', label: 'VNPay', desc: 'Thanh toán qua cổng VNPay' },
                    ].map(method => (
                      <label key={method.value} className={`payment-option ${method.value}`}>
                        <input type="radio" value={method.value} {...register('paymentMethod')} />
                        <div className="payment-info">
                          <strong>{method.label}</strong>
                          <span>{method.desc}</span>
                        </div>
                        <Check size={18} className="payment-check" />
                      </label>
                    ))}
                  </div>

                  <div className="payment-note">
                    <Shield size={16} />
                    <div>
                      <strong>Thanh toán an toàn & bảo mật</strong>
                      <p>Thông tin thanh toán của bạn được mã hóa và bảo vệ 100%.</p>
                    </div>
                  </div>
                </motion.div>
              )}

              {/* Navigation */}
              <div className="booking-nav">
                {step > 0 && <button type="button" className="btn btn-secondary" onClick={prevStep}><ArrowLeft size={16} /> Quay lại</button>}
                <div style={{ flex: 1 }} />
                {step < 2 && <button type="button" className="btn btn-primary btn-lg" onClick={nextStep}>Tiếp tục <ArrowRight size={16} /></button>}
                {step === 2 && <button type="submit" className="btn btn-accent btn-lg" disabled={processing}>{processing ? 'Đang xử lý...' : 'Xác nhận đặt tour'}</button>}
              </div>
            </form>
          </div>

          {/* Order Summary Sidebar */}
          <div className="booking-summary">
            <div className="summary-card">
              <img src={tour.thumbnail} alt={tour.name} className="summary-img" />
              <h3>{tour.name}</h3>
              <div className="summary-rows">
                <div className="sr"><span>Ngày khởi hành</span><strong>{new Date(selectedDate).toLocaleDateString('vi-VN')}</strong></div>
                <div className="sr"><span>Thời gian</span><strong>{tour.duration} ngày</strong></div>
                {counts.adults > 0 && <div className="sr"><span>Người lớn x{counts.adults}</span><strong>{formatPrice(counts.adults * tour.priceAdult)}</strong></div>}
                {counts.children > 0 && <div className="sr"><span>Trẻ em x{counts.children}</span><strong>{formatPrice(counts.children * tour.priceChild)}</strong></div>}
                {counts.infants > 0 && <div className="sr"><span>Em bé x{counts.infants}</span><strong>{formatPrice(counts.infants * tour.priceInfant)}</strong></div>}
              </div>
              <div className="summary-total">
                <span>Tổng cộng</span>
                <span className="total-amount">{formatPrice(totalPrice)}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
