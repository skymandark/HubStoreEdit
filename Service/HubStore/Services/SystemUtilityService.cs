using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class SystemUtilityService : BaseService<SystemUtility> , ISystemUtilityService
    {
        public SystemUtilityService(IRepository<SystemUtility> repository) : base(repository)
        {

        }
    }
}
