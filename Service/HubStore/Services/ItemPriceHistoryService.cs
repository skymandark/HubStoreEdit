using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class ItemPriceHistoryService : BaseService<ItemPriceHistory> , IItemPriceHistoryService
    {
        public ItemPriceHistoryService(IRepository<ItemPriceHistory> repository) : base(repository)
        {

        }

        public void AddNewItemPriceHistory(List<SendItemPriceHistory> data, string userName, string ipAddress)
        {
            if (data.Any())
            {
                foreach (var item in data)
                {
                    var newHistory = new ItemPriceHistory()
                    {
                        BaseId = _repository.GetMaxId(),
                        ItemId = item.ItemId,
                        OldPrice = item.ConsumerPrice,
                        NewPrice = item.NewConsumerPrice,
                        PriceDate = DateTime.Today,
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        Hide = false
                    };
                    _repository.Insert(newHistory);
                    _repository.SaveChanges();
                }
            }
        }

        public IQueryable<ItemPriceHistoryVm> GetItemsPriceHistory()
        {
            var data = _repository.GetAll().AsQueryable().Select(x => new ItemPriceHistoryVm
            {
                BaseId = x.BaseId,
                ItemId = x.ItemId,
                ItemName = x.Item.NameArab,
                OldPrice = x.OldPrice,
                NewPrice = x.NewPrice,
                PriceDate = x.PriceDate,
                ActionDate = x.ActionDate.GetValueOrDefault(),
                UserDesc = x.UserDesc
            }).OrderByDescending(x=>x.PriceDate).ThenBy(x=>x.ItemId);

            return data;
        }

        public void AddNewItemPriceHistory(int itemId, decimal oldPrice, decimal newPrice , string userName, string ipAddress)
        {
            var itemPriceHistory = new ItemPriceHistory()
            {
                ItemId = itemId,
                OldPrice = oldPrice,
                NewPrice = newPrice,
                PriceDate = DateTime.Today,
                BaseId = _repository.GetMaxId(),
                ActionType = "I",
                UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                ActionDate = DateTime.Now,
                Hide = false
            };
            _repository.Insert(itemPriceHistory);
            _repository.SaveChanges();
        }
    }
}
