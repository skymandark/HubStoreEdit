using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ItemFlagMasterService : BaseService<ItemFlagMaster> , IItemFlagMasterService
    {
        public ItemFlagMasterService(IRepository<ItemFlagMaster> repository) : base(repository)
        {
        }
    }
}
