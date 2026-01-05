using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using CoreOne;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Repository
{
    public class Repository<T> : IRepository<T> where T : BaseObject
    {
        private readonly ApplicationDbContext _context;
        private DbSet<T> _entities;
        string errorMessage = string.Empty;

        public Repository(ApplicationDbContext context)
        {
            this._context = context;
            _entities = context.Set<T>();
        }
        public IEnumerable<T> GetAll()
        {
            return _entities.AsEnumerable();
        }

        public int GetMaxId()
        {
            int Id = 1;
            try { Id = _entities.Max(a => a.BaseId) + 1; } catch { Id = 1; }
            return Id;
        }

        public T Get(int id)
        {
            return _entities.SingleOrDefault(s => s.BaseId == id);
        }

        public IQueryable<T> FindBy(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
        {
            IQueryable<T> query = _entities.Where(predicate);
            return query;
        }

        public void Insert(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity");
            }
            _entities.Add(entity);
        }

        public void Update(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity");
            }

            _context.Entry(entity).State = EntityState.Modified;
        }



        public void Delete(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity");
            }
            _entities.Remove(entity);
        }



        public void DeleteRange(IEnumerable<T> entities)
        {
            if (entities == null)
            {
                throw new ArgumentNullException(nameof(entities));
            }
            _context.Set<T>().RemoveRange(entities);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public DataTable SqlQuery(string query, string connectionString, params SqlParameter[] sqlParameters)
        {
            DataTable dataTable = new DataTable();
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query, connection);
            foreach (var param in sqlParameters)
            {
                cmd.Parameters.Add(param);
            }
            connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dataTable);
            connection.Close();
            da.Dispose();
            return dataTable;
        }

        public DataTable SqlQueryStoreProcedure(string query, string connectionString, params SqlParameter[] sqlParameters)
        {

            DataTable dataTable = new DataTable();
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.CommandType = CommandType.StoredProcedure;

            foreach (var param in sqlParameters)
            {
                cmd.Parameters.Add(param);
            }

            connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dataTable);
            connection.Close();
            da.Dispose();
            return dataTable;
        }

        public IEnumerable<T> ExecWithStoreProcedure(string query, params object[] parameters)
        {
            return _entities.FromSqlRaw(query, parameters);
        }



        //public IEnumerable<T> GetPagedRecords(Expression<Func<T, bool>> whereCondition, Expression<Func<T, string>> orderBy, int pageNo, int pageSize)
        //{
        //    return (_entities.Where(whereCondition).OrderBy(orderBy).Skip((pageNo - 1) * pageSize).Take(pageSize)).AsEnumerable();
        //}



        public int SaveChanges(string UserData)
        {
            int returndata = 0;
            foreach (var entry in this._context.ChangeTracker.Entries())
            {
                Type EntryType = entry.Entity.GetType();
                IList<PropertyInfo> Mainprops = new List<PropertyInfo>(EntryType.GetProperties());
                object instance = Activator.CreateInstance(this.GetType().Assembly.GetType(EntryType.Namespace + ".LOG_" + EntryType.Name.ToString()));
                IList<PropertyInfo> SubProps = new List<PropertyInfo>(instance.GetType().GetProperties());
                for (int i = 0; i < Mainprops.Count; i++)
                {
                    object propValue = Mainprops[i].GetValue(entry.Entity, null);
                    if (SubProps.FirstOrDefault(a => a.Name == Mainprops[i].Name) != null)
                        SubProps.FirstOrDefault(a => a.Name == Mainprops[i].Name).SetValue(instance, propValue);
                }
                SubProps.FirstOrDefault(a => a.Name == "UserInfo").SetValue(instance, UserData);
                switch (entry.State)
                {
                    case EntityState.Added:
                        SubProps.FirstOrDefault(a => a.Name == "Operation").SetValue(instance, "I");
                        break;
                    case EntityState.Deleted:
                        SubProps.FirstOrDefault(a => a.Name == "Operation").SetValue(instance, "D");
                        break;
                    case EntityState.Modified:
                        SubProps.FirstOrDefault(a => a.Name == "Operation").SetValue(instance, "M");
                        break;
                }
                SubProps.FirstOrDefault(a => a.Name == "ActionTime").SetValue(instance, DateTime.Now);

                this._context.Entry(instance).State = EntityState.Added;
                this._context.SaveChanges();
                returndata = this._context.SaveChanges();
            }
            return returndata;
        }

        public IDbContextTransaction BeginTransaction()
        {
            return _context.Database.BeginTransaction();
        }
    }
}
