using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ClientCategoryService : BaseService<ClientCategory> , IClientCategoryService
    {
        public ClientCategoryService(IRepository<ClientCategory> repository) : base(repository)
        {
        }
    }
}
