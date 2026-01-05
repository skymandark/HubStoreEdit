using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class StatusService : BaseService<Status> , IStatusService
    {
        public StatusService(IRepository<Status> repository) : base(repository)
        {

        }
    }
}
