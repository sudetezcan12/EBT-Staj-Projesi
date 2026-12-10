using Application.Abstuct;
using Application.Abstuct.Servises;
using Domain.Entitiys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Servises
{
    public class NoktalarServis : INoktalarServis
    {
        private readonly INoktalarRepository _repository;

        public NoktalarServis(INoktalarRepository repository)
        {
            _repository = repository;
        }

        public void NoktaEkle(Noktalar nokta)
        {
            
            var mevcutNokta = _repository.getall().FirstOrDefault(x => x.nokta_adi == nokta.nokta_adi);

            if (mevcutNokta != null)
            {
                throw new Exception("Bu isimde bir nokta zaten mevcut!");
            }

            
            nokta.onay_durumu = "bekliyor";

            _repository.create(nokta);
        }

        

        public void NoktaOnayla(int noktaId)
        {
            var nokta = _repository.getall().FirstOrDefault(x => x.Id == noktaId);
            if (nokta != null)
            {
                
                nokta.onay_durumu = "ok";
                _repository.update(nokta);
            }
        }

        public List<Noktalar> NoktalariGetir(int? firmaId = null)
        {
            var noktalar = _repository.getall();
            return firmaId.HasValue
                ? noktalar.Where(x => x.firma_id == firmaId.Value).ToList()
                : noktalar;
        }
    }
}
