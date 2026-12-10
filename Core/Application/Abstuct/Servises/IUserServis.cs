using Domain.Entitiys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstuct.Servises
{
    public interface IUserServis
    {
        Users Login(string kullaniciAdi, int sifre);
    }
}
