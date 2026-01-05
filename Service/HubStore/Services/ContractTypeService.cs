using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ContractTypeService : BaseService<ContractType> , IContractTypeService
    {
        public ContractTypeService(IRepository<ContractType> repository) : base(repository)
        {

        }
    }
}
