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
    public class NoktalarRepository : RepositoryBase<Noktalar>, INoktalarRepository
    {
        public NoktalarRepository(AppDbContext context) : base(context)
        {
        }
    }
}
