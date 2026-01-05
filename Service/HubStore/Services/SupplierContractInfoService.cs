using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class SupplierContractInfoService : BaseService<SupplierContractInfo>, ISupplierContractInfoService
    {
        public SupplierContractInfoService(IRepository<SupplierContractInfo> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
