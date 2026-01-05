using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class DealerService : BaseService<Dealer> , IDealerService
    {
        public DealerService(IRepository<Dealer> repository) : base(repository)
        {

        }
    }
}
