import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AnimatePresence } from 'framer-motion';
import { Toaster } from 'react-hot-toast';

// Auth
import { AuthProvider } from '@context/AuthContext';
import LoginPage from '@pages/auth/LoginPage';
import RegisterPage from '@pages/auth/RegisterPage';
import ProtectedRoute from '@components/common/ProtectedRoute';

// Layouts
import CustomerLayout from '@layouts/CustomerLayout';

// Features - Tours
import HomePage from '@pages/tours/HomePage';
import TourListPage from '@pages/tours/TourListPage';
import TourDetailPage from '@pages/tours/TourDetailPage';

// Features - Booking
import BookingPage from '@pages/booking/BookingPage';
import BookingResultPage from '@pages/booking/BookingResultPage';
import MyBookings from '@pages/booking/MyBookings';

// Features - Dashboard
import CustomerDashboard from '@pages/dashboard/CustomerDashboard';

// Features - Account
import ProfilePage from '@pages/account/ProfilePage';
import PaymentPage from '@pages/account/PaymentPage';
import TransactionsPage from '@pages/account/TransactionsPage';
import RefundPage from '@pages/account/RefundPage';
import PromotionsPage from '@pages/account/PromotionsPage';
import SavedToursPage from '@pages/account/SavedToursPage';
import AccountSettingsPage from '@pages/account/AccountSettingsPage';
import AccountLayout from '@pages/account/AccountLayout';

function CustomerApp() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Toaster position="top-center" />
        <AnimatePresence mode="wait">
          <Routes>
            {/* ===== AUTH ROUTES ===== */}
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />

            {/* ===== CUSTOMER ROUTES ===== */}
            <Route element={<CustomerLayout />}>
              <Route path="/" element={<HomePage />} />
              <Route path="/tours" element={<TourListPage />} />
              <Route path="/tours/:slug" element={<TourDetailPage />} />
              <Route path="/booking/:slug" element={<BookingPage />} />
              <Route path="/booking/result" element={<BookingResultPage />} />
              <Route path="/dashboard" element={
                <ProtectedRoute>
                  <CustomerDashboard />
                </ProtectedRoute>
              } />
              {/* Account Section with Sidebar */}
              <Route element={
                <ProtectedRoute>
                  <AccountLayout />
                </ProtectedRoute>
              }>
                <Route path="/my-bookings" element={<MyBookings />} />
                <Route path="/account/profile" element={<ProfilePage />} />
                <Route path="/account/payment" element={<PaymentPage />} />
                <Route path="/account/transactions" element={<TransactionsPage />} />
                <Route path="/account/refund" element={<RefundPage />} />
                <Route path="/promotions" element={<PromotionsPage />} />
                <Route path="/saved-tours" element={<SavedToursPage />} />
                <Route path="/account/settings" element={<AccountSettingsPage />} />
              </Route>
            </Route>

            {/* Catch-all */}
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </AnimatePresence>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default CustomerApp;
