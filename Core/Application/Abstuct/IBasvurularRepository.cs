using Domain.Entitiys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstuct
{
    public interface IBasvurularRepository  : IrepostoryBase<basvurular>
    {
        public int GetCapasiteByType();

    }
}
