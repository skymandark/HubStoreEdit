using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class FlagTypeService : BaseService<FlagType>, IFlagTypeService
    {
        public FlagTypeService(IRepository<FlagType> repository) : base(repository)
        {
        }
    }
}
