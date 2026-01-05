using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using CoreOne;



namespace Service
{
    public class BaseService<T> : IBaseService<T> where T : BaseObject
    {
        public IRepository<T> _repository;

        public BaseService(IRepository<T> repository)
        {
            _repository = repository;
        }

        public void Delete(int id)
        {
            _repository.Delete(_repository.Get(id));
            _repository.SaveChanges();
        }
        public void RemoveRange(IEnumerable<T> entities)
        {
            _repository.DeleteRange(entities);
            _repository.SaveChanges();
        }

        public IQueryable<T> FindBy(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
        {
            return _repository.FindBy(predicate);
        }

        public IEnumerable<T> GetAll()
        {
            return _repository.GetAll();
        }

        public T GetID(int id)
        {
            return _repository.Get(id);
        }

        public void Insert(T entity)
        {
            _repository.Insert(entity);
            _repository.SaveChanges();
        }

        public int GetMaxId()
        {
            return _repository.GetMaxId();
        }

        public void Update(T entity)
        {
            _repository.Update(entity);
            _repository.SaveChanges();
        }

        public DataTable SqlQuery(string query, string connectionString)
        {
            return _repository.SqlQuery(query, connectionString);
        }
        public DataTable SqlQueryWithParameters(string query, string connectionString, params SqlParameter[] parameters)
        {
            return _repository.SqlQuery(query, connectionString, parameters);
        }
    }



}
