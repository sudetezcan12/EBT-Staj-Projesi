using Domain.Entitiys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstuct.Servises
{
    public interface IBasvurularServis
    {
        void KapasiteBasvurusuYap(basvurular basvuru);

        List<basvurular> BasvurulariGetir(int? firmaId = null);
        void BasvuruOnayla(int basvuruId);
    }
}
