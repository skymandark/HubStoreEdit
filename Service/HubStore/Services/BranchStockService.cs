using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class BranchStockService : BaseService<BranchStock> , IBranchStockService
    {
        public BranchStockService(IRepository<BranchStock> repository) : base(repository)
        {
        }
    }
}
