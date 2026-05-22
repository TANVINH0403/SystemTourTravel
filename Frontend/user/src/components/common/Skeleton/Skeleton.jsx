import '@components/common/Skeleton/Skeleton.css';

/**
 * Skeleton loading component for shimmer effects
 * @param {string} variant - 'text' | 'circle' | 'rect' | 'card' | 'table-row'
 * @param {string|number} width - CSS width
 * @param {string|number} height - CSS height
 * @param {number} count - Number of skeleton items to render
 * @param {string} className - Additional CSS class
 */
export function Skeleton({ variant = 'text', width, height, count = 1, className = '', style = {} }) {
  const items = Array.from({ length: count }, (_, i) => (
    <div
      key={i}
      className={`skeleton skeleton--${variant} ${className}`}
      style={{
        width: width || undefined,
        height: height || undefined,
        ...style,
      }}
    />
  ));
  return count > 1 ? <div className="skeleton-group">{items}</div> : items[0];
}

/**
 * Skeleton for a Tour Card
 */
export function TourCardSkeleton({ count = 4 }) {
  return (
    <div className="skeleton-tour-grid">
      {Array.from({ length: count }, (_, i) => (
        <div key={i} className="skeleton-tour-card">
          <Skeleton variant="rect" width="100%" height="200px" className="skeleton-tour-img" />
          <div className="skeleton-tour-body">
            <Skeleton variant="text" width="60%" height="12px" />
            <Skeleton variant="text" width="90%" height="18px" />
            <div className="skeleton-tour-meta">
              <Skeleton variant="text" width="70px" height="14px" />
              <Skeleton variant="text" width="50px" height="14px" />
            </div>
            <div className="skeleton-tour-footer">
              <Skeleton variant="text" width="120px" height="20px" />
              <Skeleton variant="text" width="70px" height="14px" />
            </div>
          </div>
        </div>
      ))}
    </div>
  );
}

/**
 * Skeleton for Admin Table rows
 */
export function TableSkeleton({ rows = 5, cols = 6 }) {
  return (
    <div className="skeleton-table">
      <div className="skeleton-table-header">
        {Array.from({ length: cols }, (_, i) => (
          <Skeleton key={i} variant="text" height="14px" width={`${60 + Math.random() * 40}%`} />
        ))}
      </div>
      {Array.from({ length: rows }, (_, row) => (
        <div key={row} className="skeleton-table-row" style={{ animationDelay: `${row * 0.05}s` }}>
          {Array.from({ length: cols }, (_, col) => (
            <Skeleton key={col} variant="text" height="14px" width={`${50 + Math.random() * 40}%`} />
          ))}
        </div>
      ))}
    </div>
  );
}

/**
 * Skeleton for Dashboard Stat Cards
 */
export function StatCardSkeleton({ count = 4 }) {
  return (
    <div className="skeleton-stats-grid">
      {Array.from({ length: count }, (_, i) => (
        <div key={i} className="skeleton-stat-card" style={{ animationDelay: `${i * 0.1}s` }}>
          <Skeleton variant="circle" width="48px" height="48px" />
          <div className="skeleton-stat-body">
            <Skeleton variant="text" width="80px" height="12px" />
            <Skeleton variant="text" width="120px" height="24px" />
            <Skeleton variant="text" width="100px" height="12px" />
          </div>
        </div>
      ))}
    </div>
  );
}

/**
 * Skeleton for Tour Detail Page
 */
export function TourDetailSkeleton() {
  return (
    <div className="skeleton-detail">
      <Skeleton variant="rect" width="100%" height="400px" className="skeleton-detail-hero" />
      <div className="skeleton-detail-content">
        <div className="skeleton-detail-main">
          <Skeleton variant="text" width="200px" height="14px" />
          <Skeleton variant="text" width="80%" height="28px" />
          <Skeleton variant="text" width="100%" height="16px" />
          <Skeleton variant="text" width="95%" height="16px" />
          <Skeleton variant="text" width="70%" height="16px" />
          <div style={{ marginTop: '2rem' }}>
            <Skeleton variant="text" width="150px" height="20px" />
            <Skeleton variant="text" width="100%" height="80px" style={{ marginTop: '0.75rem' }} />
            <Skeleton variant="text" width="100%" height="80px" style={{ marginTop: '0.5rem' }} />
            <Skeleton variant="text" width="100%" height="80px" style={{ marginTop: '0.5rem' }} />
          </div>
        </div>
        <div className="skeleton-detail-sidebar">
          <Skeleton variant="rect" width="100%" height="320px" className="skeleton-sidebar-card" />
        </div>
      </div>
    </div>
  );
}

/**
 * Skeleton for Booking Page
 */
export function BookingPageSkeleton() {
  return (
    <div className="skeleton-booking">
      <div className="skeleton-booking-main">
        <Skeleton variant="rect" width="100%" height="60px" />
        <Skeleton variant="rect" width="100%" height="300px" style={{ marginTop: '1.5rem' }} />
      </div>
      <div className="skeleton-booking-sidebar">
        <Skeleton variant="rect" width="100%" height="280px" className="skeleton-sidebar-card" />
      </div>
    </div>
  );
}

/**
 * Full page skeleton with configurable layout
 */
export function PageSkeleton({ variant = 'default' }) {
  if (variant === 'dashboard') {
    return (
      <div className="skeleton-page">
        <StatCardSkeleton />
        <div className="skeleton-charts-grid" style={{ marginTop: '1.5rem' }}>
          <Skeleton variant="rect" width="100%" height="300px" className="skeleton-chart" />
          <Skeleton variant="rect" width="100%" height="300px" className="skeleton-chart" />
        </div>
        <TableSkeleton rows={4} cols={6} />
      </div>
    );
  }

  if (variant === 'table') {
    return (
      <div className="skeleton-page">
        <div className="skeleton-toolbar">
          <Skeleton variant="rect" width="300px" height="40px" />
          <Skeleton variant="rect" width="140px" height="40px" />
        </div>
        <TableSkeleton rows={6} cols={7} />
      </div>
    );
  }

  return (
    <div className="skeleton-page">
      <Skeleton variant="rect" width="100%" height="200px" style={{ borderRadius: 'var(--radius-xl)' }} />
      <TourCardSkeleton count={4} />
    </div>
  );
}
