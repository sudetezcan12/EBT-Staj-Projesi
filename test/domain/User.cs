using System;
using System.Collections.Generic;
using System.Text;

namespace test.domain
{
   public class User : BaseEntity
    {
        

        public string Name { get; set; }

        public string email { get; set; }

        public bool isaktif { get; set; }

    }
}
