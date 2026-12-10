using Domain.Entitiys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstuct.Servises
{
    public interface INoktalarServis
    {
        void NoktaEkle(Noktalar nokta);

        void NoktaOnayla(int noktaId);

        List<Noktalar> NoktalariGetir(int? firmaId = null);
    }
}
