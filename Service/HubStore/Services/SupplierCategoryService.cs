using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class SupplierCategoryService : BaseService<SupplierCategory>, ISupplierCategoryService
    {
        public SupplierCategoryService(IRepository<SupplierCategory> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
