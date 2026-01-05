using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class PackageTransactionTypeService : BaseService<PackageTransactionType>, IPackageTransactionTypeService
    {
        public PackageTransactionTypeService(IRepository<PackageTransactionType> repository) : base(repository)
        {
        }
    }
}
