using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using CoreOne.HubStore.Contracts;

namespace Service.HubStore.Services
{
    public class ClientRequestedItemService : BaseService<ClientRequestedItem>, IClientRequestedItemService
    {

        private readonly IClientService _clientService;
        private readonly IVendorService _vendorService;
        private readonly IMainItemService _mainItemService;
        private readonly ISectionService _sectionService;
        private readonly ISubItemService _subItemService;
        private readonly IItemService _itemService;
        public ClientRequestedItemService(IRepository<ClientRequestedItem> repository, IClientService clientService, IVendorService vendorService, ISectionService sectionService, ISubItemService subItemService, IItemService itemService, IMainItemService mainItemService) : base(repository)
        {
            _mainItemService = mainItemService;
            _itemService = itemService;
            _subItemService = subItemService;
            _sectionService = sectionService;
            _clientService = clientService;
            _vendorService = vendorService;

        }

        public SuccessMessageDto AddNewClientRequestedItem(int clientId, int itemId, int askQuantity, int balanceQuantity,
            string userName, string ipAddress)
        {
            var result = new SuccessMessageDto();
            try
            {
                var model = new ClientRequestedItem()
                {
                    BaseId = _repository.GetMaxId(),
                    ItemId = itemId,
                    ClientId = clientId,
                    AskQuantity = askQuantity,
                    BalanceQuantity = balanceQuantity,
                    EntryDate = DateTime.Today,
                    ActionDate = DateTime.Now,
                    ActionType = "I",
                    Hide = false,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";")
                };
                _repository.Insert(model);
                _repository.SaveChanges();
                result.Success = true;
                result.Message = "تم إدراج الكمية المطلوبة للعميل";
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                result.Success = false;
                result.Message = "لم تتم عملية إدراج الكمية المطلوبة للعميل";
            }

            return result;
        }


        // for sellOrder popup
        public IQueryable<SellOrderLostItemsDto> GetLostItems()
        {
            var data = from clientReqItem in _repository.GetAll().AsQueryable().Where(x => x.StockInQty > 0 && x.IsDelivered == false)
                       join item in _itemService.GetAll().AsQueryable() on clientReqItem.ItemId equals item.BaseId
                       join client in _clientService.GetAll().AsQueryable() on clientReqItem.ClientId equals client.BaseId
                       select new SellOrderLostItemsDto
                       {
                           BaseId = clientReqItem.BaseId,
                           ClientId = clientReqItem.ClientId,
                           ClientName = client.NameArab,
                           ItemId = clientReqItem.ItemId,
                           ItemName = clientReqItem.Item.NameArab,
                           AskQuantity = clientReqItem.AskQuantity,
                           IsDelivered = clientReqItem.IsDelivered,
                           StockInQty = clientReqItem.StockInQty
                       };
            return data;

        }

        public IQueryable<LostSalesReportVm> GetLostSalesData(bool IsGrouped)
        {
            return IsGrouped == false ? GetDetailedLostSales() : GetGroupedLostSales();
        }

        public SuccessMessageDto UpdateDeliverState(List<DeliveredItemVm> deliveredItems)
        {

            var successModel = new SuccessMessageDto();
            foreach (var item in deliveredItems)
            {
                var clientItem = _repository.GetAll().AsQueryable().Where(x => x.BaseId == item.BaseId).FirstOrDefault();
                if (clientItem != null)
                {

                    try
                    {
                        clientItem.IsDelivered = item.IsDelivered;
                        _repository.Update(clientItem);
                        _repository.SaveChanges();
                        successModel.Success = true;
                        successModel.Message = "تم الحفظ بنجاح";
                    }
                    catch (Exception e)
                    {
                        successModel.Success = false;
                        successModel.Message = "نأسف حدث خطأ اثناء الحفظ ، نرجو المحاولة مرة اخرى";

                    }
                }
            }

            return successModel;
        }

        private IQueryable<LostSalesReportVm> GetDetailedLostSales()
        {
            var data = from clientReqItem in _repository.GetAll().AsQueryable()
                       join item in _itemService.GetAll().AsQueryable() on clientReqItem.ItemId equals item.BaseId
                       join client in _clientService.GetAll().AsQueryable() on clientReqItem.ClientId equals client.BaseId
                       join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
                       join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
                       join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
                       join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId
                       select new LostSalesReportVm
                       {
                           ClientId = clientReqItem.ClientId,
                           ClientName = client.NameArab,
                           MainItemId = clientReqItem.Item.MainItemId,
                           MainItemName = mainItem.MainItemName,
                           ItemId = clientReqItem.ItemId,
                           ItemName = clientReqItem.Item.NameArab,
                           SectionId = item.SectionId,
                           SectionName = section.SectionName,
                           VendorId = item.VendorId,
                           VendorName = vendor.NameArab,
                           SubItemId = item.SubItemId,
                           SubItemName = subItem.SubItemName,
                           AskQuantity = clientReqItem.AskQuantity,
                           ActionDate = clientReqItem.ActionDate,
                           BalanceQuantity = clientReqItem.BalanceQuantity,
                           MissingQuantity = (clientReqItem.AskQuantity - clientReqItem.BalanceQuantity),
                           ItemPrice = (decimal)item.BasicPrice,
                           MissingPrice = (decimal)item.BasicPrice * (clientReqItem.AskQuantity - clientReqItem.BalanceQuantity) <0 ? ((decimal)item.BasicPrice * (clientReqItem.AskQuantity - clientReqItem.BalanceQuantity))*-1 : (decimal)item.BasicPrice * (clientReqItem.AskQuantity - clientReqItem.BalanceQuantity)

                       };
            return data;

        }

        private IQueryable<LostSalesReportVm> GetGroupedLostSales()
        {
            var data = from clientReqItem in _repository.GetAll().AsQueryable()
                       from item in _itemService.GetAll().AsQueryable().Where(x => x.BaseId == clientReqItem.ItemId)
                       from mainItem in _mainItemService.GetAll().AsQueryable().Where(x => x.BaseId == item.MainItemId)
                       from subItem in _subItemService.GetAll().AsQueryable().Where(x => x.BaseId == item.SubItemId)
                       from section in _sectionService.GetAll().AsQueryable().Where(x => x.BaseId == item.SectionId)
                       from vendor in _vendorService.GetAll().AsQueryable().Where(x => x.BaseId == item.VendorId)
                       group new { clientReqItem, item, mainItem, subItem, section, vendor } by new { MainItemId = item.MainItemId, MainItemName = mainItem.MainItemName, ItemId = clientReqItem.ItemId, ItemName = item.NameArab, SectionId = item.SectionId, SectionName = section.SectionName, VendorId = item.VendorId, VendorName = vendor.NameArab, SubItemId = item.SubItemId, SubItemName = subItem.SubItemName} into g
                       select new LostSalesReportVm
                       {
                           MainItemId = g.Key.MainItemId,
                           MainItemName = g.Key.MainItemName,
                           ItemId = g.Key.ItemId,
                           ItemName = g.Key.ItemName,
                           SectionId = g.Key.SectionId,
                           SectionName = g.Key.SectionName,
                           VendorId = g.Key.VendorId,
                           VendorName = g.Key.VendorName,
                           SubItemId = g.Key.SubItemId,
                           SubItemName = g.Key.SubItemName,
                           AskQuantity = g.Sum(x => x.clientReqItem.AskQuantity)
                         
                       };
            return data;

        }

    }
}
