using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class StockInDetailBService : BaseService<StockInDetailB>, IStockInDetailBService
    {
        private readonly IRepository<StockInDetailB> _repository;
        private readonly IStockInHeaderBService _stockInHeaderService;
        private readonly ISupplierService _supplierService;
        private readonly IPurchaseOrderHeaderBService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsBService _purchaseOrderDetailsService;
        public StockInDetailBService(IRepository<StockInDetailB> repository, IStockInHeaderBService stockInHeaderService, ISupplierService supplierService, IPurchaseOrderHeaderBService purchaseOrderHeaderService, IPurchaseOrderDetailsBService purchaseOrderDetailsService) : base(repository)
        {
            _repository = repository;
            _stockInHeaderService = stockInHeaderService;
            _supplierService = supplierService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
        }

        public SuccessMessageDto AddNewStock(List<PoDetailForStockInB> poDetailForStock, string userName, string ipAddress)
        {
            var model = new SuccessMessageDto();


            var stockInId = _stockInHeaderService.GetMaxId();
            var orderHeader = _purchaseOrderHeaderService.GetAll()
                .AsQueryable().FirstOrDefault(x => x.BaseId == poDetailForStock.Select(s => s.PurchaseOrderId).FirstOrDefault());

            var orderDetail = _purchaseOrderDetailsService.GetAll().AsQueryable()
                .Where(x => x.PurchaseOrderId == poDetailForStock.Select(s => s.PurchaseOrderId).FirstOrDefault()).AsQueryable().ToList();

            var stockInIdModel = poDetailForStock.Select(x => x.StockInId).FirstOrDefault();
            if (stockInIdModel == 0)
            {
                var header = new StockInHeaderB()
                {
                    BaseId = stockInId,
                    PurchaseOrderId = poDetailForStock.Select(x => x.PurchaseOrderId).FirstOrDefault(),
                    SupplierId = orderHeader.SupplierId,
                    BranchId = orderHeader.BranchId,
                    BranchStockId = orderHeader.BranchStockId,
                    EntryDate = DateTime.Now,
                    DocDate = poDetailForStock.Select(x => x.DocDate).FirstOrDefault(),
                    IsDeleted = false,
                    ActionDate = DateTime.Now,
                    ActionType = "I",
                    Hide = false,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";")
                };

                _stockInHeaderService.Insert(header);

                var serial = 1;
                foreach (var item in poDetailForStock)
                {
                    var detail = new StockInDetailB()
                    {
                        BaseId = _repository.GetMaxId(),
                        StockInId = stockInId,
                        PurchaseOrderQuantity = item.PurchaseOrderQuantity,
                        QuantityReceived = item.QuantityReceived,
                        BonusQuantity = item.BonusQuantity,
                        RemarksArab = item.RemarksArab,
                        ItemId = item.ItemId,
                        PackageId = orderDetail.Where(x => x.ItemId == item.ItemId).Select(s => s.PackageId).FirstOrDefault(),
                        BadComment = item.BadComment,
                        BadQuantity = item.BadQuantity,
                        BonusReceived = item.BonusReceived,
                        BonusComment = item.BonusComment,
                        RejectComment = item.RejectComment,
                        RejectedQuantity = item.RejectedQuantity,
                        ExpireDate = item.ExpireDate,
                        BonusExpireDate = item.BonusExpireDate,
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        Hide = false,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        Serial = serial
                    };
                    _repository.Insert(detail);
                    _repository.SaveChanges();
                    serial++;
                }

                foreach (var item in poDetailForStock.Distinct())
                {
                    var myDetail = orderDetail.FirstOrDefault(x => x.ItemId == item.ItemId);

                    var myItemQuantity = _repository.GetAll().AsQueryable().Where(x => x.ItemId == item.ItemId && x.StockInHeaderB.PurchaseOrderId == item.PurchaseOrderId && x.StockInHeaderB.IsDeleted == false).Sum(s => s.QuantityReceived);

                    var myItemQuantityBonus = _repository.GetAll().AsQueryable().Where(x => x.ItemId == item.ItemId && x.StockInHeaderB.PurchaseOrderId == item.PurchaseOrderId && x.StockInHeaderB.IsDeleted == false).Sum(s => s.BonusReceived);

                    if (myDetail != null)
                    {
                        myDetail.InQuantity = myItemQuantity;
                        myDetail.InQuantityBonus = myItemQuantityBonus;
                        _purchaseOrderDetailsService.Update(myDetail);
                    }
                }

                model.Message = " تم اضافة أمر الإستلام بنجاح";
                model.Success = true;
            }
            else
            {
                var stockInDetailDb = _repository.GetAll().AsQueryable().Where(x => x.StockInId == stockInIdModel)
                    .ToList();
                if (stockInDetailDb.Any())
                {
                    _repository.DeleteRange(stockInDetailDb);
                    _repository.SaveChanges();
                }

                var serial = 1;
                foreach (var item in poDetailForStock)
                {
                    var detail = new StockInDetailB()
                    {
                        BaseId = _repository.GetMaxId(),
                        StockInId = stockInIdModel,
                        PurchaseOrderQuantity = item.PurchaseOrderQuantity,
                        QuantityReceived = item.QuantityReceived,
                        BonusQuantity = item.BonusQuantity,
                        RemarksArab = item.RemarksArab,
                        ItemId = item.ItemId,
                        PackageId = orderDetail.Where(x => x.ItemId == item.ItemId).Select(s => s.PackageId).FirstOrDefault(),
                        BadComment = item.BadComment,
                        BadQuantity = item.BadQuantity,
                        BonusReceived = item.BonusReceived,
                        BonusComment = item.BonusComment,
                        RejectComment = item.RejectComment,
                        RejectedQuantity = item.RejectedQuantity,
                        ExpireDate = item.ExpireDate,
                        BonusExpireDate = item.BonusExpireDate,
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        Hide = false,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        Serial = serial
                    };
                    _repository.Insert(detail);
                    _repository.SaveChanges();
                    serial++;
                }

                foreach (var item in poDetailForStock.Distinct())
                {
                    var myDetail = orderDetail.FirstOrDefault(x => x.ItemId == item.ItemId);

                    var myItemQuantity = _repository.GetAll().AsQueryable().Where(x => x.ItemId == item.ItemId && x.StockInHeaderB.PurchaseOrderId == item.PurchaseOrderId && x.StockInHeaderB.IsDeleted == false).Sum(s => s.QuantityReceived);

                    var myItemQuantityBonus = _repository.GetAll().AsQueryable().Where(x => x.ItemId == item.ItemId && x.StockInHeaderB.PurchaseOrderId == item.PurchaseOrderId && x.StockInHeaderB.IsDeleted == false).Sum(s => s.BonusReceived);

                    if (myDetail != null)
                    {
                        myDetail.InQuantity = myItemQuantity;
                        myDetail.InQuantityBonus = myItemQuantityBonus;
                        _purchaseOrderDetailsService.Update(myDetail);
                    }
                }
                model.Message = " تم تعديل أمر الإستلام بنجاح";
                model.Success = true;
            }

            return model;
        }

        public List<PoDetailForStockInB> ReadPurchaseOrder(int purchaseOrderId, int stockInId)
        {
            if (stockInId == 0)
            {
                var purchaseOrderDetail = _purchaseOrderDetailsService.GetAll().AsQueryable().Where(x => x.PurchaseOrderId == purchaseOrderId).Select(x => new PoDetailForStockInB()
                {
                    StockInId = 0,
                    ItemId = x.ItemId,
                    ItemName = x.Item.NameArab,
                    PurchaseOrderId = x.PurchaseOrderId,
                    InQuantity = x.InQuantity,
                    Serial = x.Serial,
                    PurchaseOrderQuantity = x.InQuantity.Value == 0 ? Convert.ToInt32(x.Quantity) : (Convert.ToInt32(x.Quantity) - Convert.ToInt32(x.InQuantity)),
                    QuantityReceived = 0,
                    ExpireDate = DateTime.Now.Date,
                    BonusExpireDate = DateTime.Now.Date,
                    RemarksArab = "",
                    RejectedQuantity = 0,
                    RejectComment = "",
                    BadQuantity = 0,
                    BadComment = "",
                    BonusQuantity = x.InQuantityBonus.Value == 0 ? Convert.ToInt32(x.BonusQuantity) : (Convert.ToInt32(x.BonusQuantity) - Convert.ToInt32(x.InQuantityBonus)),
                    BonusReceived = 0,
                    BonusComment = "",
                    DocDate = DateTime.Now.Date
                }).ToList();
                return purchaseOrderDetail;
            }
            else
            {
                var stockInDetail = _repository.GetAll().AsQueryable().Where(x => x.StockInId == stockInId).Select(x => new PoDetailForStockInB()
                {
                    StockInId = x.StockInId,
                    ItemId = x.ItemId,
                    ItemName = x.Item.NameArab,
                    PurchaseOrderId = x.StockInHeaderB.PurchaseOrderId,
                    Serial = x.Serial,
                    PurchaseOrderQuantity = x.PurchaseOrderQuantity,
                    QuantityReceived = x.QuantityReceived,
                    ExpireDate = x.ExpireDate,
                    BonusExpireDate = x.BonusExpireDate,
                    RemarksArab = x.RemarksArab,
                    RejectedQuantity = x.RejectedQuantity,
                    RejectComment = x.RejectComment,
                    BadQuantity = x.BadQuantity,
                    BadComment = x.BadComment,
                    BonusQuantity = x.BonusQuantity,
                    BonusReceived = x.BonusReceived,
                    BonusComment = x.BonusComment,
                    DocDate = x.StockInHeaderB.DocDate
                }).ToList();
                return stockInDetail;
            }
        }
    }
}
