using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class ItemFlagsService : BaseService<ItemFlag>, IItemFlagsService
    {
        public ItemFlagsService(IRepository<ItemFlag> repository) : base(repository)
        {
        }
    }
}
