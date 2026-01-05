using CoreOne;
using Microsoft.EntityFrameworkCore.Storage;
using Repository;

namespace Service
{
    public class DatabaseTransaction : IDatabaseTransaction
    {
        private readonly ApplicationDbContext _context;
        private readonly IDbContextTransaction _transaction;


        public DatabaseTransaction(ApplicationDbContext context)
        {
            _context = context;
            _transaction = context.Database.BeginTransaction();
        }

        public IDatabaseTransaction BeginTransaction()
        {
            return new DatabaseTransaction(_context);
        }

        public void Commit()
        {
            _transaction.Commit();
        }

        public void Rollback()
        {
            _transaction.Rollback();
        }

        public void Dispose()
        {
            _transaction.Dispose();
        }
    }
}
