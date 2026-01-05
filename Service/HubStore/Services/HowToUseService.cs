using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class HowToUseService : BaseService<HowToUse> , IHowToUSeService
    {
        public HowToUseService(IRepository<HowToUse> repository) : base(repository)
        {

        }
    }
}
