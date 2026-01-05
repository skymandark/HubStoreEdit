using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ItemFlagValueService : BaseService<ItemFlagValue> , IItemFlagValueService
    {
        public ItemFlagValueService(IRepository<ItemFlagValue> repository) : base(repository)
        {

        }
    }
}
