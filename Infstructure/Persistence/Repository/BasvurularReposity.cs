using Application.Abstuct;
using Domain.Entitiys;
using Infrastcture.Persistence;
using Persistence.Manager;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Persistence.Repository
{
    public class BasvurularReposity : RepositoryBase<basvurular>, IBasvurularRepository
    {
        public BasvurularReposity(AppDbContext context) : base(context)
        {
        }

        public int GetCapasiteByType()
        {
            throw new NotImplementedException();
        }
    }
}
