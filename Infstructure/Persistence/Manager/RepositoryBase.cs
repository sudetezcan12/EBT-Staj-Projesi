using Application.Abstuct;
using Infrastcture.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Manager
{
    public class RepositoryBase<T> : IrepostoryBase<T> where T: class 
    {
        private readonly AppDbContext _Context;

        public RepositoryBase(AppDbContext context)
        {
            _Context = context;
        }

        public string create(T entity)
        {
             _Context.Set<T>().Add(entity);
            _Context.SaveChanges();

            return "Başarılı";
        }

        public string delete(T entity)
        {
            _Context.Set<T>().Remove(entity);
            _Context.SaveChanges();

            return "Başarılı";
        }

        public IQueryable<T> Find(System.Linq.Expressions.Expression<Func<T, bool>> filter)
        {
            return _Context.Set<T>().Where(filter);

        }

        public List<T> getall()
        {
            return _Context.Set<T>().ToList();
        }

        public int update(T entity)
        {
             _Context.Set<T>().Update(entity);
            _Context.SaveChanges();

            return 1;
        }
    }
}
