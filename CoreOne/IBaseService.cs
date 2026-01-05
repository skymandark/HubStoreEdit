using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace CoreOne
{
    public interface IBaseService<T> where T : CoreOne.BaseObject
    {
        IEnumerable<T> GetAll();
        T GetID(int id);
        void Insert(T entity);
        void Update(T entity);
        void Delete(int id);
        void RemoveRange(IEnumerable<T> entities);
        int GetMaxId();
        //int NewInsert();

        DataTable SqlQuery(string query, string connectionString);
        IQueryable<T> FindBy(System.Linq.Expressions.Expression<Func<T, bool>> predicate);
    }
}
