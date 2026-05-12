import { useState, useMemo, useEffect } from 'react';
import { useForm, useFieldArray } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';
import toast from 'react-hot-toast';

export function useBooking(tour) {
  const navigate = useNavigate();
  const [step, setStep] = useState(0);
  const [processing, setProcessing] = useState(false);
  const [holdTimer, setHoldTimer] = useState(900); // 15 min hold
  const [selectedDate, setSelectedDate] = useState(tour?.departureDates[0] || '');
  const [counts, setCounts] = useState({ adults: 1, children: 0, infants: 0 });

  const { register, control, handleSubmit, formState: { errors }, trigger } = useForm({
    defaultValues: { 
      passengers: [{ fullName: '', dob: '', idNumber: '', type: 'adult' }], 
      contactName: '', 
      contactPhone: '', 
      contactEmail: '', 
      paymentMethod: 'bank' 
    }
  });

  const { fields, append, remove } = useFieldArray({ control, name: 'passengers' });

  // Timer countdown
  useEffect(() => {
    if (step >= 1) {
      const interval = setInterval(() => setHoldTimer(t => t > 0 ? t - 1 : 0), 1000);
      return () => clearInterval(interval);
    }
  }, [step]);

  // Sync passenger fields with counts
  useEffect(() => {
    const total = counts.adults + counts.children + counts.infants;
    const currentLen = fields.length;
    if (total > currentLen) {
      for (let i = currentLen; i < total; i++) {
        const type = i < counts.adults ? 'adult' : i < counts.adults + counts.children ? 'child' : 'infant';
        append({ fullName: '', dob: '', idNumber: '', type });
      }
    } else if (total < currentLen) {
      for (let i = currentLen - 1; i >= total; i--) remove(i);
    }
  }, [counts, append, remove, fields.length]);

  const totalPrice = useMemo(() => {
    if (!tour) return 0;
    return counts.adults * tour.priceAdult + counts.children * tour.priceChild + counts.infants * tour.priceInfant;
  }, [counts, tour]);

  const slotsLeft = tour ? tour.maxSlots - tour.bookedSlots : 0;
  const totalPeople = counts.adults + counts.children + counts.infants;

  const updateCount = (type, delta) => {
    setCounts(prev => {
      const val = Math.max(type === 'adults' ? 1 : 0, prev[type] + delta);
      const newCounts = { ...prev, [type]: val };
      if (newCounts.adults + newCounts.children + newCounts.infants > slotsLeft) return prev;
      return newCounts;
    });
  };

  const nextStep = async () => {
    if (step === 0 && totalPeople > slotsLeft) { 
      toast.error('Vượt quá số chỗ còn trống!'); 
      return; 
    }
    if (step === 1) {
      const valid = await trigger('passengers');
      if (!valid) { 
        toast.error('Vui lòng điền đầy đủ thông tin hành khách'); 
        return; 
      }
      const validContact = await trigger(['contactName', 'contactPhone', 'contactEmail']);
      if (!validContact) { 
        toast.error('Vui lòng điền thông tin liên hệ'); 
        return; 
      }
    }
    setStep(s => Math.min(s + 1, 2));
  };

  const prevStep = () => {
    setStep(s => Math.max(s - 1, 0));
  };

  const submitBooking = (data) => {
    if (holdTimer <= 0) { 
      toast.error('Thời gian giữ chỗ đã hết. Vui lòng thử lại.'); 
      return; 
    }
    setProcessing(true);
    // Simulate API call
    setTimeout(() => {
      setProcessing(false);
      toast.success('Đặt tour thành công!');
      navigate('/booking/result', { 
        state: { 
          success: true, 
          bookingId: 'BK' + Date.now(), 
          tour, 
          data, 
          totalPrice, 
          counts, 
          selectedDate 
        } 
      });
    }, 2000);
  };

  return {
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
    form: {
      register,
      handleSubmit,
      errors,
      fields,
      submitBooking
    }
  };
}
