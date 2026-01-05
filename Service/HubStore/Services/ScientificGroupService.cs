using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class ScientificGroupService : BaseService<ScientificGroup> , IScientificGroupService
    {
        public ScientificGroupService(IRepository<ScientificGroup> repository) : base(repository)
        {

        }
    }
}
