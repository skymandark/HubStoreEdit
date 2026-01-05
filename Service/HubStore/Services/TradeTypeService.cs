using System;
using System.Collections.Generic;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;

namespace Service.HubStore.Services
{
    public class TradeTypeService : BaseService<TradeType> , ITradeTypeService
    {
        public TradeTypeService(IRepository<TradeType> repository) : base(repository)
        {
        }
    }

}
