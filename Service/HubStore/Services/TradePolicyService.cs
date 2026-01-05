using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class TradePolicyService : BaseService<TradePolicy>, ITradePolicyService
    {
        public TradePolicyService(IRepository<TradePolicy> repository) : base(repository)
        {
        }
    }
}
