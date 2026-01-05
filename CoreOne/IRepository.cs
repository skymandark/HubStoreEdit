using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace CoreOne
{
    public interface IRepository<T> where T : BaseObject
    {
        IEnumerable<T> GetAll();
        T Get(int id);
        IQueryable<T> FindBy(System.Linq.Expressions.Expression<Func<T, bool>> predicate);
        void Insert(T entity);
        void Update(T entity);
        void Delete(T entity);
    
        void DeleteRange(IEnumerable<T> entities);
        int GetMaxId();
        DataTable SqlQuery(string query, string connectionString, params SqlParameter[] sqlParameters);
        DataTable SqlQueryStoreProcedure(string query, string connectionString, params SqlParameter[] sqlParameters);
        IEnumerable<T> ExecWithStoreProcedure(string query, params object[] parameters);
        //IEnumerable<T> GetPagedRecords(Expression<Func<T, bool>> whereCondition, Expression<Func<T, string>> orderBy, int pageNo, int pageSize);
        int SaveChanges(string i);
        void SaveChanges();
        IDbContextTransaction BeginTransaction();
    }
}
