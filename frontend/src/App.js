import ProtectedRoute from './ProtectedRoute';
import React from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Login from './pages/Login';
import ManagerDashboard from './ManagerDashboard';
import Register from './pages/Register'; // Yeni sayfamızı dahil ettik
import KullaniciDashboard from './KullaniciDashboard';



function App() {
  return (
    <BrowserRouter>
      <Routes>
      <Route path="/" element={<Login />} />
      <Route path="/register" element={<Register />} />

      {/* Güvenli Yönetici (Manager) Sayfası */}
      <Route 
        path="/manager" 
        element={
          <ProtectedRoute izinVerilenRol="Manager">
            <ManagerDashboard /> 
          </ProtectedRoute>
        } 
      />

      {/* Güvenli Taşıtan (Kullanıcı) Sayfası */}
      <Route 
        path="/kullanici" 
        element={
          <ProtectedRoute>
            <KullaniciDashboard />
          </ProtectedRoute>
        } 
      />
    </Routes>
    </BrowserRouter>
  );
}

export default App;