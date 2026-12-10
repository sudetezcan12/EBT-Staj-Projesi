using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entitiys
{
    public class Tahsisatlar : Basentitiy
    {
        public int firmaid;

        public int HesaplananTutar {  get; set; }

        public int NoktaId { get; set; }

        public int firmaId {  get; set; }

        public int baslangıc_tarihi { get; set; }

        public int bitis_tarihi { get; set; }  

        public string nokta {  get; set; }

        public int miktar {  get; set; }

        

    }
}
