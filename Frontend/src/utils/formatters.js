export const formatPrice = (price) => {
  if (price === undefined || price === null) return '';
  return price.toLocaleString('vi-VN') + 'đ';
};

export const formatTime = (seconds) => {
  const m = Math.floor(seconds / 60).toString().padStart(2, '0');
  const s = (seconds % 60).toString().padStart(2, '0');
  return `${m}:${s}`;
};

export const formatDate = (dateString) => {
  if (!dateString) return '';
  const date = new Date(dateString);
  return date.toLocaleDateString('vi-VN');
};

export const calculateRefundAmount = (totalPrice, daysToDeparture) => {
  if (daysToDeparture > 14) return totalPrice;
  if (daysToDeparture > 7) return totalPrice * 0.7;
  if (daysToDeparture > 3) return totalPrice * 0.5;
  return 0;
};
