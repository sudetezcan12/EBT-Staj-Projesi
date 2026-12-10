import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';
import BotasLogo from '../botas-logo.png';
import { API_BASE_URL } from '../api';

function Register() {
  const navigate = useNavigate();
  const [form, setForm] = useState({ firmaAdi: '', kullaniciAdi: '', sifre: '' });
  const [hata, setHata] = useState('');
  const [bekliyor, setBekliyor] = useState(false);

  const submit = async (event) => {
    event.preventDefault();
    const sifre = Number(form.sifre);
    if (!Number.isInteger(sifre)) { setHata('Şifre yalnızca sayılardan oluşmalıdır.'); return; }
    setBekliyor(true); setHata('');
    try {
      await axios.post(`${API_BASE_URL}/api/UserControllers/Register`, { ...form, sifre, rol: 'Tasitan' });
      alert('Firma kaydı oluşturuldu. Giriş yapabilirsiniz.');
      navigate('/');
    } catch (error) { setHata(error.response?.data || 'Kayıt oluşturulamadı.'); }
    finally { setBekliyor(false); }
  };

  return <div style={styles.page}><img src={BotasLogo} alt="BOTAŞ" style={{ width: 150 }} /><h2>Taşıtan Firma Kaydı</h2><form onSubmit={submit} style={styles.card}><p style={styles.note}>Kayıt tamamlandığında sistem erişiminiz açılır.</p><label>Firma adı<input required value={form.firmaAdi} onChange={(e) => setForm({ ...form, firmaAdi: e.target.value })} /></label><label>Kullanıcı adı<input required value={form.kullaniciAdi} onChange={(e) => setForm({ ...form, kullaniciAdi: e.target.value.replaceAll(' ', '') })} /></label><label>Sayısal şifre<input required inputMode="numeric" type="password" value={form.sifre} onChange={(e) => setForm({ ...form, sifre: e.target.value })} /></label>{hata && <div style={styles.error}>{hata}</div>}<button disabled={bekliyor} type="submit">{bekliyor ? 'Kaydediliyor…' : 'Kayıt Ol'}</button><button type="button" style={styles.secondary} onClick={() => navigate('/')}>Girişe Dön</button></form></div>;
}

const styles = { page: { minHeight: '100vh', display: 'grid', alignContent: 'center', justifyItems: 'center', gap: 14, background: '#f8fafc', fontFamily: 'Segoe UI, sans-serif' }, card: { display: 'grid', gap: 16, width: 360, padding: 30, borderRadius: 12, background: '#fff', boxShadow: '0 5px 20px rgba(16,24,40,.12)' }, note: { color: '#667085', margin: 0 }, error: { color: '#b42318', background: '#fee4e2', padding: 10, borderRadius: 7 }, secondary: { color: '#344054', background: '#eaecf0' } };
export default Register;
