using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using static Newtonsoft.Json.JsonConvert;

namespace Service.HubStore.Services
{
    public class PharmaReplenishmentDetailService : BaseService<PharmaReplenishmentDetail>, IPharmaReplenishmentDetailService
    {
        private readonly IItemService _itemService;
        private readonly ISupplierService _supplierService;
        private readonly ILogService _logService;

        public PharmaReplenishmentDetailService(IRepository<PharmaReplenishmentDetail> repository, IItemService itemService, ISupplierService supplierService , ILogService logService) : base(repository)
        {
            _itemService = itemService;
            _supplierService = supplierService;
            _logService = logService;
        }

        public IQueryable<ReplenishmentDetailVm> GetReplenishmentDetailById(int id)
        {
            var data =
                from replenishmentDetail in _repository.GetAll().AsQueryable()
                join item in _itemService.GetAll().AsQueryable() on replenishmentDetail.ItemId equals item.BaseId
                join supplier in _supplierService.GetAll().AsQueryable() on replenishmentDetail.SupplierId equals
                    supplier.BaseId into supplierList
                from supplier in supplierList.DefaultIfEmpty()
                where replenishmentDetail.ReplenishmentId == id
                select new ReplenishmentDetailVm
                {
                    ItemId = replenishmentDetail.ItemId,
                    ItemName = item.NameArab,
                    ReplenishmentId = replenishmentDetail.ReplenishmentId,
                    PurchaseOrderId = replenishmentDetail.PurchaseOrderId,
                    RequestQuantity = replenishmentDetail.RequestQuantity,
                    PurchaseOrderQuantity = replenishmentDetail.PurchaseOrderQuantity,
                    BalanceQuantity = replenishmentDetail.BalanceQuantity,
                    TotalQuantity = replenishmentDetail.TotalQuantity,
                    NotReceivedQuantity = replenishmentDetail.NotReceivedQuantity,
                    SupplierId = supplier != null ? replenishmentDetail.SupplierId : null,
                    SupplierName = supplier != null ? supplier.Name_Arab : "",
                    Price = replenishmentDetail.Price,
                    ActualAverage = replenishmentDetail.ActualAverage,
                    IsDeficient = replenishmentDetail.IsDeficient
                };
            return data;
        }

        public SuccessMessageDto InsertReplenishmentDetail(ReplenishmentVm replenishment, int headerId, string userName, string ipAddress)
        {
            var result = new SuccessMessageDto();
            //foreach (var detail in replenishment.ReplenishmentDetail)
            //{
            //    var model = new ReplenishmentDetail()
            //    {
            //        BaseId = _repository.GetMaxId(),
            //        ReplenishmentId = headerId,
            //        SupplierId = detail.SupplierId != 0 ? detail.SupplierId : null,
            //        ItemId = detail.ItemId,
            //        PurchaseOrderId = detail.PurchaseOrderId,
            //        NotReceivedQuantity = detail.NotReceivedQuantity,
            //        PurchaseOrderQuantity = detail.PurchaseOrderQuantity,
            //        TotalQuantity = detail.TotalQuantity,
            //        RequestQuantity = detail.RequestQuantity,
            //        BalanceQuantity = detail.BalanceQuantity,
            //        Price = detail.Price,
            //        ActionDate = DateTime.Now,
            //        ActualAverage = detail.ActualAverage,
            //        Hide = false,
            //        ActionType = "I",
            //        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
            //        IsDeficient = detail.IsDeficient
            //    };
            //    _repository.Insert(model);
            //    _repository.SaveChanges();
            //    _logService.AddLog(LogData.ReplenishmentDetails, null, SerializeObject(model));
            //}

            result.Success = true;
            return result;
        }
    }
}
