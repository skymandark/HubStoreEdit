using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ContractDiscountTypeService : BaseService<ContractDiscountType> , IContractDiscountTypeService
    {
        public ContractDiscountTypeService(IRepository<ContractDiscountType> repository) : base(repository)
        {

        }
    }
}
