using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class BranchContractInfoService : BaseService<BranchContractInfo>, IBranchContractInfoService
    {
        public BranchContractInfoService(IRepository<BranchContractInfo> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
