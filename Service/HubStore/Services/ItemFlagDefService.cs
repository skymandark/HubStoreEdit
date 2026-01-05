using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class ItemFlagDefService : BaseService<ItemFlagDef>, IItemFlagDefService
    {
        public ItemFlagDefService(IRepository<ItemFlagDef> repository) : base(repository)
        {
        }
    }
}
