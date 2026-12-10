import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';
import BotasLogo from '../botas-logo.png'; 
import { API_BASE_URL } from '../api';

function Login() {
  const [kullaniciAdi, setKullaniciAdi] = useState('');
  const [sifre, setSifre] = useState('');
  const navigate = useNavigate();

  const handleLogin = async (e) => {
    e.preventDefault();
    const sayisalSifre = Number(sifre);

    if (!Number.isInteger(sayisalSifre)) {
      alert('Şifre yalnızca rakamlardan oluşmalıdır.');
      return;
    }

    try {
      const response = await axios.post(`${API_BASE_URL}/api/UserControllers/Login`, {
        kullaniciAdi,
        sifre: sayisalSifre,
      });
      const bulunanKullanici = response.data;

      if (bulunanKullanici) {
        localStorage.setItem('aktifKullanici', JSON.stringify(bulunanKullanici));
        
        const rol = bulunanKullanici.rol || bulunanKullanici.Rol;
        if (rol === 'Manager' || rol === 'Tasiyan') {
          navigate('/manager');
        } else {
          navigate('/kullanici');
        }
      } else {
        alert("Kullanıcı adı veya şifre hatalı!");
      }
    } catch (error) {
      console.error("Giriş Hatası:", error);
      alert(error.response?.status === 404
        ? 'Kullanıcı adı veya şifre hatalı!'
        : 'Sunucuya bağlanırken bir hata oluştu. API’nin http://localhost:5287 adresinde çalıştığından emin olun.');
    }
  };

  return (
    <div style={{ 
      display: 'flex', 
      alignItems: 'center', 
      justifyContent: 'center', 
      minHeight: '100vh', 
      /* İŞTE BURASI: Koyu bordodan BOTAŞ kırmızısına harika bir geçiş */
      background: 'linear-gradient(135deg, #7c0000 0%, #E30613 100%)', 
      fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif" 
    }}>
      
      {/* MODERN BEYAZ GİRİŞ KARTI */}
      <div style={{ 
        backgroundColor: 'white', 
        padding: '50px 40px', 
        borderRadius: '24px', 
        boxShadow: '0 20px 40px rgba(0, 0, 0, 0.3)', // Arka plan koyulaştığı için gölgeyi siyahlaştırdık
        width: '100%',
        maxWidth: '400px' 
      }}>
        
        {/* ÜST KISIM: LOGO VE BAŞLIKLAR */}
        <div style={{ textAlign: 'center', marginBottom: '35px' }}>
          <div style={{ 
            display: 'inline-block', 
            padding: '10px 20px', 
            backgroundColor: 'white', 
            borderRadius: '16px', 
            boxShadow: '0 4px 15px rgba(0,0,0,0.05)',
            marginBottom: '20px' 
          }}>
            <img 
              src={BotasLogo} 
              alt="BOTAŞ Logo" 
              style={{ width: '130px', display: 'block' }} 
            />
          </div>
          <h2 style={{ color: '#2D3748', margin: '0 0 8px 0', fontSize: '24px', fontWeight: 'bold' }}>
            Gaz Tahsisat Sistemi
          </h2>
          <p style={{ color: '#A0AEC0', margin: 0, fontSize: '14px' }}>
            Sisteme erişmek için bilgilerinizi giriniz
          </p>
        </div>

        {/* GİRİŞ FORMU */}
        <form onSubmit={handleLogin} style={{ display: 'flex', flexDirection: 'column', gap: '20px' }}>
          
          <div>
            <label style={{ display: 'block', marginBottom: '8px', fontWeight: '600', color: '#4A5568', fontSize: '14px' }}>
              Kullanıcı Adı
            </label>
            <input
              type="text"
              placeholder="Örn: sude123"
              value={kullaniciAdi}
              onChange={(e) => setKullaniciAdi(e.target.value.replace(/\s/g, ''))}
              required
              style={inputStyle}
            />
          </div>

          <div>
            <label style={{ display: 'block', marginBottom: '8px', fontWeight: '600', color: '#4A5568', fontSize: '14px' }}>
              Şifre
            </label>
            <input
              type="password"
              inputMode="numeric"
              placeholder="••••••••"
              value={sifre}
              onChange={(e) => setSifre(e.target.value)}
              required
              style={inputStyle}
            />
          </div>

          <button type="submit" style={buttonStyle}>
            GİRİŞ YAP
          </button>

          <div style={{ marginTop: '15px', textAlign: 'center' }}>
            <span style={{ fontSize: '14px', color: '#718096' }}>Sisteme kayıtlı değil misiniz? </span>
            <span 
              onClick={() => navigate('/register')} 
              style={{ fontSize: '14px', color: '#E30613', cursor: 'pointer', fontWeight: 'bold', textDecoration: 'none' }}
            >
              Yeni Kayıt Oluştur
            </span>
          </div>

        </form>
      </div>
    </div>
  );
}

// MODERN İNPUT STİLİ
const inputStyle = {
  width: '100%',
  padding: '14px 16px',
  boxSizing: 'border-box',
  border: '1px solid #E2E8F0',
  borderRadius: '12px',
  fontSize: '15px',
  color: '#2D3748',
  backgroundColor: '#F7FAFC',
  outline: 'none',
  transition: 'border-color 0.2s',
};

// MODERN BUTON STİLİ
const buttonStyle = {
  width: '100%',
  padding: '16px',
  backgroundColor: '#E30613',
  color: 'white',
  border: 'none',
  borderRadius: '12px',
  fontSize: '16px',
  fontWeight: 'bold',
  cursor: 'pointer',
  boxShadow: '0 8px 20px rgba(227, 6, 19, 0.4)', 
  marginTop: '10px',
  transition: 'transform 0.1s'
};

export default Login;//
