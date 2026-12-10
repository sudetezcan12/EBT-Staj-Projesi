using Application.Abstuct;
using Application.Abstuct.Servises;
using Domain.Entitiys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Servises
{
    public class TahsisatServis : ITahsisatServis
    {
        private readonly ITahsisatRepository _tahsisatRepository;
        private readonly IBasvurularRepository _basvurularRepository;
        private readonly INoktalarRepository _noktalarRepository;

        // Hem tahsisatlara kayıt yapmak hem de başvurunun kapasitesini okumak için 
        // iki repository'yi de içeri alıyoruz.
        public TahsisatServis(ITahsisatRepository tahsisatRepository, IBasvurularRepository basvurularRepository, INoktalarRepository noktalarRepository)
        {
            _tahsisatRepository = tahsisatRepository;
            _basvurularRepository = basvurularRepository;
            _noktalarRepository = noktalarRepository;
        }

        public int TahsisatHesaplama(int id)
        {
            // 1. Hesaplanacak başvuruyu veritabanından bul
            var basvuru = _basvurularRepository.getall().FirstOrDefault(x => x.Id == id);

            if (basvuru == null)
            {
                throw new Exception("Hesaplanacak başvuru bulunamadı!");
            }

            if (basvuru.onay_durumu != "ok")
            {
                throw new Exception("Tahsisat yalnızca taşıyan tarafından onaylanan kapasite başvuruları için oluşturulabilir.");
            }

            var nokta = _noktalarRepository.getall().FirstOrDefault(item => item.Id == basvuru.nokta_id);
            if (nokta is null || nokta.onay_durumu != "ok")
            {
                throw new Exception("Tahsisat yalnızca taşıyan tarafından onaylanmış noktalar için oluşturulabilir.");
            }

            var baslangic = DateTime.ParseExact(basvuru.baslangic_tarihi.ToString(), "yyyyMMdd", null);
            var bitis = DateTime.ParseExact(basvuru.bitis_tarihi.ToString(), "yyyyMMdd", null);
            // Bitiş günü yeni dönemin başlangıcı kabul edilir. Örn. 21-28 Ağustos = 7 gün.
            var gunSayisi = (bitis - baslangic).Days;
            if (gunSayisi <= 0)
            {
                throw new Exception("Bitiş tarihi başlangıç tarihinden en az bir gün sonra olmalıdır.");
            }

            
            int hesaplananTutar = (int)(basvuru.girilen_kapasite * 2.5 * gunSayisi);

            
            Tahsisatlar yeniTahsisat = new Tahsisatlar
            {
                HesaplananTutar = hesaplananTutar,
                NoktaId = basvuru.nokta_id,
                firmaId = basvuru.firmaId,
                baslangıc_tarihi = basvuru.baslangic_tarihi,
                bitis_tarihi = basvuru.bitis_tarihi,
                nokta = nokta?.nokta_adi ?? string.Empty,
                miktar = basvuru.girilen_kapasite
                // Eğer entity içinde baslangic_tarihi ve bitis_tarihi varsa onları da DateTime.Now ile atayabilirsin
            };

            
            _tahsisatRepository.create(yeniTahsisat);

            
            return hesaplananTutar;
        }
    }
}
