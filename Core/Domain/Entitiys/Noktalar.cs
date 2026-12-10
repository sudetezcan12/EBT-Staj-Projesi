using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entitiys
{
    public class Noktalar : Basentitiy
    {

        public string nokta_adi { get; set; }

        public int mak_kapasite { get; set; }

        public string onay_durumu { get; set; }

        public int firma_id { get; set; }
        

    }
}
