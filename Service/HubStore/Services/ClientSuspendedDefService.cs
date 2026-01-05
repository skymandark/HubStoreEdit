using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ClientSuspendedDefService : BaseService<ClientSuspendedDef> , IClientSuspendedDefService
    {
        public ClientSuspendedDefService(IRepository<ClientSuspendedDef> repository) : base(repository)
        {

        }
    }
}
