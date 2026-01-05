using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class PackageService : BaseService<Package> , IPackageService
    {
        public PackageService(IRepository<Package> repository) : base(repository)
        {
        }
    }
}
