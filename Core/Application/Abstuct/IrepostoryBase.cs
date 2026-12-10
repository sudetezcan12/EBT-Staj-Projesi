using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Application.Abstuct
{
    public interface IrepostoryBase<T>
    {
        public List<T> getall( );

        public string create(T entity);

        public int update(T entity);

        public string delete(T entity);

        public IQueryable<T> Find(Expression<Func<T, bool>>  filter );




    }
}
