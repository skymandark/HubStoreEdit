using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ItemFlagDetailService : BaseService<ItemFlagDetail> , IItemFlagDetailService
    {
        public ItemFlagDetailService(IRepository<ItemFlagDetail> repository) : base(repository)
        {
        }
    }
}
