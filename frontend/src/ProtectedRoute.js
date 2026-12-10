import React from 'react';
import { Navigate } from 'react-router-dom';

function ProtectedRoute({ children, izinVerilenRol }) {
  // 1. Tarayıcı hafızasında aktif bir kullanıcı var mı diye bakıyoruz
  const kullaniciVerisi = localStorage.getItem('aktifKullanici');

  // Eğer giriş yapmamışsa, direkt olarak Login sayfasına (/) geri postala
  if (!kullaniciVerisi) {
    return <Navigate to="/" replace />;
  }

  // 2. Giriş yapmışsa rolünü kontrol et
  let aktifKullanici;
  try {
    aktifKullanici = JSON.parse(kullaniciVerisi);
  } catch {
    localStorage.removeItem('aktifKullanici');
    return <Navigate to="/" replace />;
  }
  const rol = aktifKullanici.rol || aktifKullanici.Rol; // C#'tan gelen büyük/küçük harf ihtimali

  // Eğer sayfa için özel bir rol isteniyorsa (Örn: Manager) ve kullanıcının rolü buna uymuyorsa geri postala
  const rolYetkili = izinVerilenRol === 'Manager'
    ? rol === 'Manager' || rol === 'Tasiyan'
    : rol === izinVerilenRol;

  if (izinVerilenRol && !rolYetkili) {
    alert("Bu sayfaya giriş yetkiniz yok!");
    return <Navigate to="/" replace />;
  }

  // Her şey yolundaysa sayfanın (children) açılmasına izin ver
  return children;
}

export default ProtectedRoute;
