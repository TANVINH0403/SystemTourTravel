import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AnimatePresence } from 'framer-motion';
import { Toaster } from 'react-hot-toast';

// Auth
import { AuthProvider } from '@context/AuthContext';
import AdminLoginPage from '@pages/auth/AdminLoginPage';
import ProtectedRoute from '@components/common/ProtectedRoute';

// Layout
import AdminLayout from '@layouts/AdminLayout';

// Features - Admin
import AdminDashboard from '@pages/dashboard/AdminDashboard';
import TourManagement from '@features/admin/components/TourManagement';
import BookingManagement from '@features/admin/components/BookingManagement';
import StaffManagement from '@features/admin/components/StaffManagement';
import CustomerManagement from '@features/admin/components/CustomerManagement';
import RefundManagement from '@features/admin/components/RefundManagement';
import AuditLogs from '@features/admin/components/AuditLogs';

function AdminApp() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Toaster position="top-center" />
        <AnimatePresence mode="wait">
          <Routes>
            {/* ===== AUTH ===== */}
            <Route path="/login" element={<AdminLoginPage />} />

            {/* ===== ADMIN ROUTES ===== */}
            <Route path="/" element={
              <ProtectedRoute requiredRole="staff">
                <AdminLayout />
              </ProtectedRoute>
            }>
              <Route index element={<AdminDashboard />} />
              <Route path="tours" element={<TourManagement />} />
              <Route path="bookings" element={<BookingManagement />} />
              <Route path="staff" element={<StaffManagement />} />
              <Route path="customers" element={<CustomerManagement />} />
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

export default AdminApp;
