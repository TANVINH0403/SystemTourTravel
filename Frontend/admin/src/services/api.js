import { tours } from '../data/mockData';

// Simulate API call delay
const delay = (ms) => new Promise(resolve => setTimeout(resolve, ms));

export const TourService = {
  getTours: async () => {
    await delay(300);
    return tours;
  },
  
  getTourBySlug: async (slug) => {
    await delay(300);
    const tour = tours.find(t => t.slug === slug);
    if (!tour) throw new Error('Tour not found');
    return tour;
  },

  getPopularTours: async (limit = 4) => {
    await delay(300);
    return tours.slice(0, limit);
  }
};

export const BookingService = {
  createBooking: async (bookingData) => {
    await delay(800);
    return {
      success: true,
      bookingId: 'BK' + Date.now(),
      ...bookingData
    };
  }
};
