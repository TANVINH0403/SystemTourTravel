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
import AdminLayout from '@layouts/AdminLayout';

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

// Features - Admin (migrated to feature module)
import AdminDashboard from '@pages/dashboard/AdminDashboard';
import TourManagement from '@features/admin/components/TourManagement';
import BookingManagement from '@features/admin/components/BookingManagement';
import StaffManagement from '@features/admin/components/StaffManagement';
import RefundManagement from '@features/admin/components/RefundManagement';
import AuditLogs from '@features/admin/components/AuditLogs';

function App() {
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
              <Route path="/my-bookings" element={
                <ProtectedRoute>
                  <MyBookings />
                </ProtectedRoute>
              } />
            </Route>

            {/* ===== ADMIN ROUTES ===== */}
            <Route path="/admin" element={
              <ProtectedRoute requiredRole="staff">
                <AdminLayout />
              </ProtectedRoute>
            }>
              <Route index element={<AdminDashboard />} />
              <Route path="tours" element={<TourManagement />} />
              <Route path="bookings" element={<BookingManagement />} />
              <Route path="staff" element={<StaffManagement />} />
              <Route path="refunds" element={<RefundManagement />} />
              <Route path="audit-logs" element={<AuditLogs />} />
            </Route>

            {/* Catch-all */}
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </AnimatePresence>
      </BrowserRouter>
    </AuthProvider>
  );
}

export default App;
