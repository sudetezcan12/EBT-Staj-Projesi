using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entitiys
{
    public class basvurular : Basentitiy
    {

        public int girilen_kapasite {  get; set; }  

        public int tarih {  get; set; }

        public int baslangic_tarihi { get; set; }

        public int bitis_tarihi { get; set; }

        public string onay_durumu { get; set; } = "bekliyor";

        public int nokta_id { get; set; }

        public int firmaId { get; set; }

        
    }
}
