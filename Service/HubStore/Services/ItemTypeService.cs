using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class ItemTypeService : BaseService<ItemType>, IItemTypeService
    {
        public ItemTypeService(IRepository<ItemType> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
