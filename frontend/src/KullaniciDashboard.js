import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';
import BotasLogo from './botas-logo.png';
import { API_BASE_URL } from './api';

function KullaniciDashboard() {
  const navigate = useNavigate();
  const [aktifKullanici, setAktifKullanici] = useState(null);
  const [aktifSekme, setAktifSekme] = useState('ozet');
  const [tahsilatSekmesi, setTahsilatSekmesi] = useState('tahmini');
  const [noktalar, setNoktalar] = useState([]);
  const [basvurular, setBasvurular] = useState([]);
  const [gunlukTahsilatlar, setGunlukTahsilatlar] = useState([]);
  const [capacityForm, setCapacityForm] = useState({ noktaTipi: 'kayitli', noktaId: '', yeniNoktaAdi: '', miktar: '', baslangic: new Date().toISOString().slice(0, 10), bitis: new Date(Date.now() + 86400000).toISOString().slice(0, 10) });
  const [mesaj, setMesaj] = useState('');
  const [hata, setHata] = useState('');

  const firmaId = aktifKullanici?.id ?? aktifKullanici?.Id;
  const firmaAdi = aktifKullanici?.firma_adi ?? aktifKullanici?.firmaAdi ?? 'Firma';
  const kullaniciAdi = aktifKullanici?.kullanici_adi ?? aktifKullanici?.kullaniciAdi ?? 'Kullanıcı';

  const yukle = useCallback(async () => {
    if (!firmaId) return;
    try {
      const [noktalarYaniti, basvurularYaniti, tahsilatYaniti] = await Promise.all([
        axios.get(`${API_BASE_URL}/api/Noktalar/List?firmaId=${firmaId}`),
        axios.get(`${API_BASE_URL}/api/Basvurular/List?firmaId=${firmaId}`),
        axios.get(`${API_BASE_URL}/api/Raporlar/GunlukTahsilat`),
      ]);
      setNoktalar(noktalarYaniti.data);
      setBasvurular(basvurularYaniti.data);
      setGunlukTahsilatlar(tahsilatYaniti.data);
    } catch {
      setHata('Veriler yüklenemedi. API’nin çalıştığını kontrol edin.');
    }
  }, [firmaId]);

  useEffect(() => {
    try { setAktifKullanici(JSON.parse(localStorage.getItem('aktifKullanici'))); }
    catch { navigate('/'); }
  }, [navigate]);
  useEffect(() => {
    yukle();
    const yenileme = window.setInterval(yukle, 60000);
    return () => window.clearInterval(yenileme);
  }, [yukle]);

  const onayliNoktalar = useMemo(() => noktalar.filter((nokta) => nokta.onay_durumu === 'ok'), [noktalar]);
  const handleLogout = () => { localStorage.removeItem('aktifKullanici'); navigate('/'); };

  const handleKapasiteBasvurusu = async (event) => {
    event.preventDefault(); setMesaj(''); setHata('');
    try {
      await axios.post(`${API_BASE_URL}/api/Basvurular/CreateWithPoint`, { noktaId: capacityForm.noktaTipi === 'kayitli' ? Number(capacityForm.noktaId) : null, yeniNoktaAdi: capacityForm.noktaTipi === 'yeni' ? capacityForm.yeniNoktaAdi : null, makKapasite: capacityForm.noktaTipi === 'yeni' ? Number(capacityForm.miktar) : null, girilenKapasite: Number(capacityForm.miktar), baslangicTarihi: Number(capacityForm.baslangic.replaceAll('-', '')), bitisTarihi: Number(capacityForm.bitis.replaceAll('-', '')) });
      setCapacityForm((form) => ({ ...form, noktaId: '', yeniNoktaAdi: '', miktar: '' })); setMesaj('Başvuru kaydedildi. Yeni nokta seçtiysen taşıyan onayı beklenir.'); await yukle();
    } catch (error) { setHata(error.response?.data || 'Başvuru kaydedilemedi.'); }
  };

  return <div style={styles.page}>
    <aside style={styles.sidebar}>
      <div style={styles.brand}><img src={BotasLogo} alt="BOTAŞ" style={{ width: 120 }} /><span>TAŞITAN PORTALI</span></div>
      {[['ozet', 'Genel Bakış'], ['basvuru', 'Yeni Başvuru'], ['basvurular', 'Başvurularım'], ['fatura', 'Tahsilat ve Fatura']].map(([key, label]) => <button key={key} onClick={() => setAktifSekme(key)} style={{ ...styles.menu, ...(aktifSekme === key ? styles.menuActive : {}) }}>{label}</button>)}
      <button onClick={handleLogout} style={{ ...styles.menu, marginTop: 'auto' }}>Çıkış Yap</button>
    </aside>
    <main style={styles.main}>
      <header style={styles.header}><div><strong>{firmaAdi}</strong><div style={styles.muted}>Hoş geldin, {kullaniciAdi}</div></div><span style={styles.badge}>Taşıtan</span></header>
      {(mesaj || hata) && <div role="status" style={hata ? styles.error : styles.success}>{hata || mesaj}</div>}
      {aktifSekme === 'ozet' && <section><h1>Elektronik Bülten Tablosu</h1><p style={styles.muted}>Noktalarınızı tanımlayın, taşıyıcı onayından sonra günlük kapasite başvurusu oluşturun.</p><div style={styles.cards}><Card title="Toplam Nokta" value={noktalar.length} /><Card title="Onaylı Nokta" value={onayliNoktalar.length} /><Card title="Kapasite Başvurusu" value={basvurular.length} /></div></section>}
      {aktifSekme === 'basvuru' && <section><h1>Yeni Kapasite Başvurusu</h1><div style={styles.grid}><form onSubmit={handleKapasiteBasvurusu} style={styles.card}><h3>Nokta ve kapasite bilgileri</h3><label>Nokta tercihi<select value={capacityForm.noktaTipi} onChange={(e) => setCapacityForm({ ...capacityForm, noktaTipi: e.target.value })}><option value="kayitli">Kayıtlı nokta</option><option value="yeni">Yeni nokta tanımla</option></select></label>{capacityForm.noktaTipi === 'kayitli' ? <label>Kayıtlı nokta<select required value={capacityForm.noktaId} onChange={(e) => setCapacityForm({ ...capacityForm, noktaId: e.target.value })}><option value="">Nokta seçin</option>{noktalar.map((nokta) => <option key={nokta.id} value={nokta.id}>{nokta.nokta_adi} — MAK: {nokta.mak_kapasite} ({nokta.onay_durumu === 'ok' ? 'onaylı' : 'onay bekliyor'})</option>)}</select></label> : <label>Yeni nokta adı<input required value={capacityForm.yeniNoktaAdi} onChange={(e) => setCapacityForm({ ...capacityForm, yeniNoktaAdi: e.target.value })} /></label>}<label>Başlangıç tarihi<input required type="date" value={capacityForm.baslangic} onChange={(e) => setCapacityForm({ ...capacityForm, baslangic: e.target.value })} /></label><label>Bitiş tarihi<input required type="date" value={capacityForm.bitis} onChange={(e) => setCapacityForm({ ...capacityForm, bitis: e.target.value })} /></label><label>Günlük gönderilecek kapasite{capacityForm.noktaTipi === 'yeni' && ' (bu değer yeni noktanın MAK değeri olur)'}<input required min="1" type="number" value={capacityForm.miktar} onChange={(e) => setCapacityForm({ ...capacityForm, miktar: e.target.value })} /></label><button type="submit">Başvuruyu Gönder</button></form><NoktaTable noktalar={noktalar} /></div></section>}
      {aktifSekme === 'basvurular' && <section><h1>Başvurularım</h1><BasvuruTable basvurular={basvurular} noktalar={noktalar} /></section>}
      {aktifSekme === 'fatura' && <section><h1>Tahsilat Takibi</h1><p style={styles.muted}>Her gün saat 08:00'de önceki gün kesinleşmiş tahsilata aktarılır.</p><div style={styles.tabBar}><button onClick={() => setTahsilatSekmesi('tahmini')} style={{ ...styles.tabButton, ...(tahsilatSekmesi === 'tahmini' ? styles.tabActive : {}) }}>Günlük Tahmini</button><button onClick={() => setTahsilatSekmesi('kesinlesen')} style={{ ...styles.tabButton, ...(tahsilatSekmesi === 'kesinlesen' ? styles.tabActive : {}) }}>Kesinleşmiş</button><button onClick={() => setTahsilatSekmesi('toplam')} style={{ ...styles.tabButton, ...(tahsilatSekmesi === 'toplam' ? styles.tabActive : {}) }}>Toplam</button></div>{tahsilatSekmesi === 'tahmini' && <TahsilatTable title="Günlük Tahmini Tahsilatlar" satirlar={gunlukTahsilatlar.filter((satir) => satir.durum === 'Tahmini')} />}{tahsilatSekmesi === 'kesinlesen' && <TahsilatTable title="Kesinleşmiş Tahsilatlar" satirlar={gunlukTahsilatlar.filter((satir) => satir.durum === 'Kesinleşti')} />}{tahsilatSekmesi === 'toplam' && <TahsilatToplamTable satirlar={gunlukTahsilatlar} />}</section>}
    </main>
  </div>;
}

function Card({ title, value }) { return <div style={styles.card}><div style={styles.muted}>{title}</div><strong style={{ fontSize: 32 }}>{value}</strong></div>; }
function NoktaTable({ noktalar }) { return <div style={styles.card}><h3>Nokta Listesi</h3><table><thead><tr><th>Nokta</th><th>MAK</th><th>Durum</th></tr></thead><tbody>{noktalar.map((n) => <tr key={n.id}><td>{n.nokta_adi}</td><td>{n.mak_kapasite}</td><td>{n.onay_durumu === 'ok' ? 'Onaylandı' : 'Onay bekliyor'}</td></tr>)}</tbody></table>{!noktalar.length && <p style={styles.muted}>Henüz tanımlı nokta yok.</p>}</div>; }
function BasvuruTable({ basvurular, noktalar }) { const names = Object.fromEntries(noktalar.map((n) => [n.id, n.nokta_adi])); return <div style={styles.card}><table><thead><tr><th>Tarih aralığı</th><th>Nokta</th><th>Günlük kapasite</th><th>Başvuru durumu</th></tr></thead><tbody>{basvurular.map((b) => <tr key={b.id}><td>{b.baslangic_tarihi || b.tarih} — {b.bitis_tarihi || b.tarih}</td><td>{names[b.nokta_id] || b.nokta_id}</td><td>{b.girilen_kapasite}</td><td>{b.onay_durumu === 'ok' ? 'Onaylandı' : 'Taşıyan onayı bekliyor'}</td></tr>)}</tbody></table>{!basvurular.length && <p style={styles.muted}>Henüz kapasite başvurusu yok.</p>}</div>; }
function TahsilatTable({ title, satirlar }) { return <div style={{ ...styles.card, marginBottom: 20 }}><h3>{title}</h3><table><thead><tr><th>Tarih</th><th>Nokta</th><th>Günlük Kapasite</th><th>Katsayı</th><th>Günlük Tahsilat</th></tr></thead><tbody>{satirlar.map((satir) => <tr key={`${satir.basvuruId}-${satir.tarih}`}><td>{String(satir.tarih).replace(/(\d{4})(\d{2})(\d{2})/, '$3.$2.$1')}</td><td>{satir.nokta}</td><td>{satir.gunlukKapasite}</td><td>{satir.katsayi}</td><td>{satir.tutar}</td></tr>)}</tbody></table>{!satirlar.length && <p style={styles.muted}>Kayıt bulunmuyor.</p>}</div>; }
function TahsilatToplamTable({ satirlar }) { const tahmini = satirlar.filter((satir) => satir.durum === 'Tahmini').reduce((toplam, satir) => toplam + satir.tutar, 0); const kesinlesen = satirlar.filter((satir) => satir.durum === 'Kesinleşti').reduce((toplam, satir) => toplam + satir.tutar, 0); return <div style={styles.card}><h3>Tahsilat Toplamı</h3><table><thead><tr><th>Tür</th><th>Toplam Tutar</th></tr></thead><tbody><tr><td>Günlük Tahmini Toplam</td><td>{tahmini}</td></tr><tr><td>Kesinleşmiş Toplam</td><td>{kesinlesen}</td></tr><tr><th>Genel Toplam</th><th>{tahmini + kesinlesen}</th></tr></tbody></table></div>; }

const styles = { page: { display: 'flex', minHeight: '100vh', fontFamily: 'Segoe UI, sans-serif', background: '#f6f8fb', color: '#1f2937' }, sidebar: { width: 260, padding: 20, display: 'flex', flexDirection: 'column', gap: 8, background: 'linear-gradient(#740000,#e30613)', color: 'white' }, brand: { display: 'grid', gap: 14, placeItems: 'center', padding: '16px 0 30px', fontSize: 12, letterSpacing: 1.4 }, menu: { padding: '13px 15px', border: 0, borderRadius: 8, background: 'transparent', color: 'white', textAlign: 'left', cursor: 'pointer', fontSize: 15 }, menuActive: { background: 'rgba(255,255,255,.2)', fontWeight: 700 }, main: { flex: 1, padding: '28px 42px' }, header: { display: 'flex', justifyContent: 'space-between', background: 'white', borderRadius: 12, padding: '18px 22px', marginBottom: 28 }, muted: { color: '#667085', marginTop: 5 }, badge: { background: '#fee2e2', color: '#b42318', padding: '5px 10px', borderRadius: 999 }, cards: { display: 'flex', gap: 18, flexWrap: 'wrap' }, grid: { display: 'grid', gridTemplateColumns: 'minmax(280px, .8fr) minmax(360px, 1.2fr)', gap: 20 }, tabBar: { display: 'flex', gap: 10, margin: '20px 0' }, tabButton: { border: '1px solid #d0d5dd', borderRadius: 8, background: 'white', color: '#344054', padding: '10px 16px', cursor: 'pointer', fontWeight: 600 }, tabActive: { background: '#e30613', color: 'white', borderColor: '#e30613' }, card: { display: 'grid', alignContent: 'start', gap: 14, background: 'white', padding: 24, borderRadius: 12, boxShadow: '0 2px 12px rgba(16,24,40,.07)' }, success: { padding: 14, borderRadius: 8, marginBottom: 20, background: '#dcfae6', color: '#05603a' }, error: { padding: 14, borderRadius: 8, marginBottom: 20, background: '#fee4e2', color: '#b42318' } };

export default KullaniciDashboard;
