using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class FlagNatureService : BaseService<FlagNature>, IFlagNatureService
    {
        public FlagNatureService(IRepository<FlagNature> repository) : base(repository)
        {
        }
    }
}
