using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface ISellOrderBonusLevelsService : IBaseService<SellOrderBonusLevel>
    {
        IQueryable<SellOrderBonusLevelsDto> GetAllBonusLevels();
        SuccessMessageDto AddNewBonusLevel(string UserId,string UserName,string IpAddress,SellOrderBonusLevelsDto sellOrderBonusLevelsDto);
        SuccessMessageDto DeleteBonusLevel(int id);
        decimal GetBonusQty(int Quantity, int ItemId, DateTime DocDate);
        IQueryable<SellOrderBonusLevelsDto> GetItemPrevBonus(int ItemId);
    }
}
