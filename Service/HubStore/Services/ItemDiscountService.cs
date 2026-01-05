using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ItemDiscountService : BaseService<ItemDiscount> , IItemDiscountService
    {
        public ItemDiscountService(IRepository<ItemDiscount> repository) : base(repository)
        {

        }



    }
}
