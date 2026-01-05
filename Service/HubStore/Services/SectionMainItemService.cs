using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class SectionMainItemService : BaseService<SectionMainItem> , ISectionMainItemsService
    {
        public SectionMainItemService(IRepository<SectionMainItem> repository) : base(repository)
        {
                
        }
    }
}
