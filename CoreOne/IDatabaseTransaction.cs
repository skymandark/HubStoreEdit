using System;

namespace CoreOne
{
    public interface IDatabaseTransaction : IDisposable
    {
        void Commit();
        void Rollback();
        IDatabaseTransaction BeginTransaction();
    }
}
