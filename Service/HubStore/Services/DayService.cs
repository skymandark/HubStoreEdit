using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class DayService : BaseService<Day>,IDayService
    {
        public DayService(IRepository<Day> repository) : base(repository)
        {
                
        }
    }
}
