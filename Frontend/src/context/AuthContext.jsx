import { createContext, useContext, useState, useEffect, useCallback } from 'react';

const AuthContext = createContext(null);

// Mock users database
const MOCK_USERS = [
  { id: 1, email: 'admin@tourdulich.vn', password: 'admin123', fullName: 'Nguyễn Admin', role: 'admin', phone: '0901234567', avatar: 'AD' },
  { id: 2, email: 'user@tourdulich.vn', password: 'user123', fullName: 'Trần Khách Hàng', role: 'customer', phone: '0912345678', avatar: 'TK' },
  { id: 3, email: 'staff@tourdulich.vn', password: 'staff123', fullName: 'Lê Nhân Viên', role: 'staff', phone: '0923456789', avatar: 'LN' },
  { id: 4, email: 'khachhang@tourdulich.vn', password: 'khachhang123', fullName: 'Nguyễn Khách Hàng', role: 'customer', phone: '0987654321', avatar: 'NK' },
];

// Simulate API delay
const delay = (ms) => new Promise(resolve => setTimeout(resolve, ms));

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  // Restore session from localStorage on mount
  useEffect(() => {
    const stored = localStorage.getItem('auth_user');
    if (stored) {
      try {
        setUser(JSON.parse(stored));
      } catch { /* ignore */ }
    }
    setLoading(false);
  }, []);

  const login = useCallback(async (email, password) => {
    await delay(800);
    const found = MOCK_USERS.find(u => u.email === email && u.password === password);
    if (!found) {
      throw new Error('Email hoặc mật khẩu không đúng');
    }
    const { password: _, ...userData } = found;
    setUser(userData);
    localStorage.setItem('auth_user', JSON.stringify(userData));
    return userData;
  }, []);

  const register = useCallback(async ({ fullName, email, password, phone }) => {
    await delay(1000);
    // Check if email already exists
    if (MOCK_USERS.find(u => u.email === email)) {
      throw new Error('Email đã được sử dụng');
    }
    const newUser = {
      id: Date.now(),
      email,
      fullName,
      phone,
      role: 'customer',
      avatar: fullName.split(' ').map(w => w[0]).join('').slice(0, 2).toUpperCase(),
    };
    setUser(newUser);
    localStorage.setItem('auth_user', JSON.stringify(newUser));
    return newUser;
  }, []);

  const logout = useCallback(() => {
    setUser(null);
    localStorage.removeItem('auth_user');
  }, []);

  const value = {
    user,
    loading,
    isAuthenticated: !!user,
    isAdmin: user?.role === 'admin',
    isStaff: user?.role === 'staff' || user?.role === 'admin',
    login,
    register,
    logout,
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
