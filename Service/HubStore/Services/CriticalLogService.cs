using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
   public class CriticalLogService : BaseService<CriticalLog>,ICriticalLogService
    {
        public CriticalLogService(IRepository<CriticalLog> repository) : base(repository)
        {

        }
    }
}
