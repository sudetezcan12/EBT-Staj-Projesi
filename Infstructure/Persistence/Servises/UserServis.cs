using Application.Abstuct;
using Application.Abstuct.Servises;
using Domain.Entitiys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Servises
{
    public class UserServis : IUserServis
    {
        private readonly IUserRepository _repository;

        public UserServis(IUserRepository repository)
        {
            _repository = repository;
        }

        public Users Login(string kullaniciAdi, int sifre)
        {
            var user = _repository.getall().FirstOrDefault(x => x.kullanici_adi == kullaniciAdi && x.sifre == sifre);

            return user;
        }

        
    }
}