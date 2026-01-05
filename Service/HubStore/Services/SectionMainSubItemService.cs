using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class SectionMainSubItemService : BaseService<SectionMainSubItem>,ISectionMainSubItemsService
    {
        public SectionMainSubItemService(IRepository<SectionMainSubItem> repository ) : base(repository)
        {

        }
    }
}
