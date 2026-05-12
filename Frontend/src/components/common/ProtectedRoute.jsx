import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from '@context/AuthContext';

/**
 * ProtectedRoute component - wraps routes that require authentication
 * @param {string} requiredRole - Optional role requirement ('admin', 'staff', 'customer')
 * @param {React.ReactNode} children - Child components to render
 */
export default function ProtectedRoute({ children, requiredRole }) {
  const { user, isAuthenticated, loading } = useAuth();
  const location = useLocation();

  // Show nothing while checking auth state
  if (loading) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '60vh' }}>
        <div className="auth-spinner" style={{
          width: 32, height: 32,
          border: '3px solid var(--gray-200)',
          borderTopColor: 'var(--primary-500)',
          borderRadius: '50%',
          animation: 'authSpin 0.65s linear infinite'
        }} />
      </div>
    );
  }

  // Not authenticated -> redirect to login
  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: location }} replace />;
  }

  // Role check
  if (requiredRole) {
    const hasPermission =
      requiredRole === 'admin' ? user.role === 'admin' :
      requiredRole === 'staff' ? (user.role === 'admin' || user.role === 'staff') :
      true;

    if (!hasPermission) {
      return <Navigate to="/" replace />;
    }
  }

  return children;
}
