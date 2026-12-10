using Application.Abstuct;
using Application.Abstuct.Servises;
using Domain.Entitiys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Servises
{
    public class BasvurularServis : IBasvurularServis
    {

        private readonly IBasvurularRepository _basvurularRepository;
        private readonly INoktalarRepository _noktalarRepository;

        public BasvurularServis(IBasvurularRepository basvurularRepository, INoktalarRepository noktalarRepository)
        {
            _basvurularRepository = basvurularRepository;
            _noktalarRepository = noktalarRepository;
        }

        public void KapasiteBasvurusuYap(basvurular basvuru)
        {


            var nokta = _noktalarRepository.getall().FirstOrDefault(x => x.Id == basvuru.nokta_id);

            if (nokta == null)
            {
                throw new Exception("Böyle bir nokta bulunamadı!");
            }

            if (nokta.firma_id != basvuru.firmaId)
            {
                throw new Exception("Başvuru yalnızca firmanıza ait bir nokta için yapılabilir.");
            }

            if (basvuru.girilen_kapasite > nokta.mak_kapasite)
            {
                throw new Exception($"Hata: Girdiğiniz kapasite ({basvuru.girilen_kapasite}), noktanın maksimum kapasitesini ({nokta.mak_kapasite}) aşamaz!");
            }

            if (basvuru.girilen_kapasite <= 0)
            {
                throw new Exception("Kapasite sıfırdan büyük olmalıdır.");
            }

            if (basvuru.baslangic_tarihi <= 0 || basvuru.bitis_tarihi <= basvuru.baslangic_tarihi)
            {
                throw new Exception("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
            }

            basvuru.onay_durumu = "bekliyor";

            _basvurularRepository.create(basvuru); 
        }

        public List<basvurular> BasvurulariGetir(int? firmaId = null)
        {
            var basvurular = _basvurularRepository.getall();
            return firmaId.HasValue
                ? basvurular.Where(x => x.firmaId == firmaId.Value).ToList()
                : basvurular;
        }

        public void BasvuruOnayla(int basvuruId)
        {
            var basvuru = _basvurularRepository.getall().FirstOrDefault(item => item.Id == basvuruId);
            if (basvuru is null) throw new Exception("Başvuru bulunamadı.");
            basvuru.onay_durumu = "ok";
            _basvurularRepository.update(basvuru);
        }


    }
}
