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
    public class TahsisatRepository : RepositoryBase<Tahsisatlar>, ITahsisatRepository
    {
        public TahsisatRepository(AppDbContext context) : base(context)
        {
        }
    }
}
