import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';
import BotasLogo from './botas-logo.png';
import { API_BASE_URL } from './api';

function ManagerDashboard() {
  const navigate = useNavigate();
  const [sekme, setSekme] = useState('ozet');
  const [firmalar, setFirmalar] = useState([]);
  const [noktalar, setNoktalar] = useState([]);
  const [basvurular, setBasvurular] = useState([]);
  const [mesaj, setMesaj] = useState('');
  const [hata, setHata] = useState('');
  const aktifKullanici = useMemo(() => {
    try { return JSON.parse(localStorage.getItem('aktifKullanici')); }
    catch { return null; }
  }, []);
  const managerMi = String(aktifKullanici?.rol || '').toLowerCase() === 'manager';
  const hesapAdi = aktifKullanici?.firma_adi || aktifKullanici?.firmaAdi || 'Firma';

  const yukle = useCallback(async () => {
    try {
      const [firmaYaniti, noktaYaniti, basvuruYaniti] = await Promise.all([
        axios.get(`${API_BASE_URL}/api/UserControllers/List`),
        axios.get(`${API_BASE_URL}/api/Noktalar/List`),
        axios.get(`${API_BASE_URL}/api/Basvurular/List`),
      ]);
      setFirmalar(firmaYaniti.data);
      setNoktalar(noktaYaniti.data);
      setBasvurular(basvuruYaniti.data);
    } catch { setHata('Yönetim verileri yüklenemedi. API bağlantısını kontrol edin.'); }
  }, []);

  useEffect(() => { yukle(); }, [yukle]);
  const bekleyenNoktalar = useMemo(() => noktalar.filter((n) => n.onay_durumu !== 'ok'), [noktalar]);
  const firmaAdi = Object.fromEntries(firmalar.map((firma) => [firma.id, firma.firma_adi]));
  const noktaAdi = Object.fromEntries(noktalar.map((nokta) => [nokta.id, nokta.nokta_adi]));
  const noktaDurumu = Object.fromEntries(noktalar.map((nokta) => [nokta.id, nokta.onay_durumu]));
  const tahsisatSatirlari = useMemo(() => basvurular.map((basvuru) => {
    const baslangic = basvuru.baslangic_tarihi;
    const bitis = basvuru.bitis_tarihi;
    const tarihGecerli = String(baslangic).length === 8 && String(bitis).length === 8;
    const gunSayisi = tarihGecerli
      ? Math.round((new Date(`${String(bitis).slice(0, 4)}-${String(bitis).slice(4, 6)}-${String(bitis).slice(6, 8)}`) - new Date(`${String(baslangic).slice(0, 4)}-${String(baslangic).slice(4, 6)}-${String(baslangic).slice(6, 8)}`)) / 86400000)
      : 0;
    const onayli = noktaDurumu[basvuru.nokta_id] === 'ok';
    const gunlukTutar = basvuru.girilen_kapasite * 2.5;
    return { ...basvuru, gunSayisi, gunlukTutar, toplamTutar: gunSayisi * gunlukTutar, onayli };
  }), [basvurular, noktaDurumu]);

  const onayla = async (id) => {
    setMesaj(''); setHata('');
    try { await axios.put(`${API_BASE_URL}/api/Noktalar/Approve?id=${id}`); setMesaj('Nokta onaylandı.'); await yukle(); }
    catch (error) { setHata(error.response?.data || 'Nokta onaylanamadı.'); }
  };
  const basvuruOnayla = async (id) => {
    setMesaj(''); setHata('');
    try { await axios.put(`${API_BASE_URL}/api/Basvurular/Approve?id=${id}`); setMesaj('Kapasite başvurusu onaylandı.'); await yukle(); }
    catch (error) { setHata(error.response?.data || 'Kapasite başvurusu onaylanamadı.'); }
  };
  const cikis = () => { localStorage.removeItem('aktifKullanici'); navigate('/'); };
  const rolGuncelle = async (userId, rol) => {
    setMesaj(''); setHata('');
    try {
      await axios.put(`${API_BASE_URL}/api/UserControllers/UpdateRole`, { userId, rol });
      setMesaj('Kullanıcı rolü güncellendi.');
      await yukle();
    } catch (error) { setHata(error.response?.data || 'Kullanıcı rolü güncellenemedi.'); }
  };

  return <div style={styles.page}>
    <aside style={styles.sidebar}><div style={styles.brand}><img src={BotasLogo} alt="BOTAŞ" style={{ width: 120 }} /><span>TAŞIYICI YÖNETİMİ</span></div>{[['ozet', 'Genel Bakış'], ['firmalar', 'Firma Listesi'], ['noktalar', 'Nokta Onayları'], ['basvurular', 'Başvuru Onayları'], ['tahsisat', 'Tahsisat ve Fatura']].map(([key, label]) => <button key={key} onClick={() => setSekme(key)} style={{ ...styles.menu, ...(sekme === key ? styles.active : {}) }}>{label}</button>)}<button style={{ ...styles.menu, marginTop: 'auto' }} onClick={cikis}>Çıkış Yap</button></aside>
    <main style={styles.main}><header style={styles.header}><div><strong>BOTAŞ İletim ve Piyasa İşlemleri</strong><div style={styles.muted}>Taşıyıcı yönetim paneli</div></div><span style={styles.badge}>{hesapAdi} • {managerMi ? 'Manager' : 'Taşıyan'}</span></header>{(mesaj || hata) && <div role="status" style={hata ? styles.error : styles.success}>{hata || mesaj}</div>}
      {sekme === 'ozet' && <section><h1>Genel Bakış</h1><div style={styles.cards}><Stat title="Taşıtan Firma" value={firmalar.filter((firma) => firma.rol === 'Tasitan').length} /><Stat title="Bekleyen Nokta" value={bekleyenNoktalar.length} /><Stat title="Kapasite Başvurusu" value={basvurular.length} /></div></section>}
      {sekme === 'firmalar' && <section><h1>{managerMi ? 'Kullanıcı ve Rol Yönetimi' : 'Firma Listesi'}</h1><div style={styles.card}><table><thead><tr><th>Firma</th><th>Kullanıcı</th><th>Rol</th><th /></tr></thead><tbody>{firmalar.map((firma) => <tr key={firma.id}><td>{firma.firma_adi}</td><td>{firma.kullanici_adi}</td><td>{managerMi && firma.rol !== 'Manager' ? <select defaultValue={firma.rol === 'Tasiyan' ? 'Tasiyan' : 'Tasitan'} onChange={(event) => rolGuncelle(firma.id, event.target.value)}><option value="Tasitan">Taşıtan</option><option value="Tasiyan">Taşıyan</option></select> : (firma.rol === 'Manager' ? 'Manager' : firma.rol === 'Tasiyan' ? 'Taşıyan' : 'Taşıtan')}</td><td>{managerMi && firma.rol !== 'Manager' ? 'Değişiklik anında kaydedilir' : 'Görüntüleme yetkisi'}</td></tr>)}</tbody></table></div></section>}
      {sekme === 'noktalar' && <section><h1>Nokta Onayları</h1><div style={styles.card}><table><thead><tr><th>Firma</th><th>Nokta</th><th>MAK</th><th>Durum</th><th /></tr></thead><tbody>{noktalar.map((nokta) => <tr key={nokta.id}><td>{firmaAdi[nokta.firma_id] || nokta.firma_id}</td><td>{nokta.nokta_adi}</td><td>{nokta.mak_kapasite}</td><td>{nokta.onay_durumu === 'ok' ? 'Onaylandı' : 'Bekliyor'}</td><td>{nokta.onay_durumu !== 'ok' && <button onClick={() => onayla(nokta.id)}>Onayla</button>}</td></tr>)}</tbody></table></div></section>}
      {sekme === 'basvurular' && <section><h1>Kapasite Başvuru Onayları</h1><p style={styles.muted}>Nokta onaylı olsa bile her kapasite başvurusu ayrıca onaylanmalıdır.</p><div style={styles.card}><table><thead><tr><th>Firma</th><th>Nokta</th><th>Tarih Aralığı</th><th>Günlük Kapasite</th><th>Durum</th><th /></tr></thead><tbody>{basvurular.map((basvuru) => <tr key={basvuru.id}><td>{firmaAdi[basvuru.firmaId] || basvuru.firmaId}</td><td>{noktaAdi[basvuru.nokta_id] || basvuru.nokta_id}</td><td>{basvuru.baslangic_tarihi} — {basvuru.bitis_tarihi}</td><td>{basvuru.girilen_kapasite}</td><td>{basvuru.onay_durumu === 'ok' ? 'Onaylandı' : 'Bekliyor'}</td><td>{basvuru.onay_durumu !== 'ok' && <button onClick={() => basvuruOnayla(basvuru.id)}>Başvuruyu Onayla</button>}</td></tr>)}</tbody></table></div></section>}
      {sekme === 'tahsisat' && <section><h1>Tahsisat ve Fatura</h1><p style={styles.muted}>Onaylı noktalarda tahsisat, günlük kapasite × 2,5 × gün sayısı formülüyle otomatik hesaplanır.</p><div style={styles.card}><table><thead><tr><th>Firma</th><th>Nokta</th><th>Tarih Aralığı</th><th>Günlük Kapasite</th><th>Gün</th><th>Günlük Tutar</th><th>Toplam Tutar</th><th>Durum</th></tr></thead><tbody>{tahsisatSatirlari.map((satir) => <tr key={satir.id}><td>{firmaAdi[satir.firmaId] || satir.firmaId}</td><td>{noktaAdi[satir.nokta_id] || satir.nokta_id}</td><td>{satir.baslangic_tarihi} — {satir.bitis_tarihi}</td><td>{satir.girilen_kapasite}</td><td>{satir.gunSayisi || '—'}</td><td>{satir.onayli ? satir.gunlukTutar : '—'}</td><td>{satir.onayli ? satir.toplamTutar : '—'}</td><td>{satir.onayli ? 'Tahsisat hesaplandı' : 'Nokta onayı bekliyor'}</td></tr>)}</tbody></table></div></section>}
    </main>
  </div>;
}

function Stat({ title, value }) { return <div style={styles.card}><span style={styles.muted}>{title}</span><strong style={{ fontSize: 32 }}>{value}</strong></div>; }
const styles = { page: { display: 'flex', minHeight: '100vh', fontFamily: 'Segoe UI, sans-serif', background: '#f6f8fb', color: '#1f2937' }, sidebar: { width: 260, padding: 20, display: 'flex', flexDirection: 'column', gap: 8, background: 'linear-gradient(#740000,#e30613)', color: 'white' }, brand: { display: 'grid', gap: 14, placeItems: 'center', padding: '16px 0 30px', fontSize: 12, letterSpacing: 1.4 }, menu: { padding: '13px 15px', border: 0, borderRadius: 8, background: 'transparent', color: 'white', textAlign: 'left', cursor: 'pointer', fontSize: 15 }, active: { background: 'rgba(255,255,255,.2)', fontWeight: 700 }, main: { flex: 1, padding: '28px 42px' }, header: { display: 'flex', justifyContent: 'space-between', alignItems: 'center', background: 'white', borderRadius: 12, padding: '18px 22px', marginBottom: 28 }, muted: { color: '#667085', marginTop: 5 }, badge: { display: 'inline-flex', alignItems: 'center', minHeight: 30, whiteSpace: 'nowrap', background: '#fee2e2', color: '#b42318', padding: '5px 14px', borderRadius: 999 }, cards: { display: 'flex', gap: 18, flexWrap: 'wrap' }, card: { display: 'grid', gap: 14, background: 'white', padding: 24, borderRadius: 12, boxShadow: '0 2px 12px rgba(16,24,40,.07)' }, download: { width: 'max-content' }, success: { padding: 14, borderRadius: 8, marginBottom: 20, background: '#dcfae6', color: '#05603a' }, error: { padding: 14, borderRadius: 8, marginBottom: 20, background: '#fee4e2', color: '#b42318' } };
export default ManagerDashboard;
