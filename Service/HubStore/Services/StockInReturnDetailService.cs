using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class StockInReturnDetailService : BaseService<StockInReturnDetail>, IStockInReturnDetailService
    {
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly ISupplierService _supplierService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly IRequestService _requestService;
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;
        private readonly IBranchService _branchService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IItemPackageService _itemPackageService;
        public StockInReturnDetailService(IRepository<StockInReturnDetail> repository, IItemService itemService, IPackageService packageService, ISupplierService supplierService, IStockInHeaderService stockInHeaderService, IBranchService branchService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IStockInDetailService stockInDetailService, IRequestService requestService , IStockInReturnHeaderService stockInReturnHeaderService , IItemPackageService itemPackageService) : base(repository)
        {
            _itemPackageService = itemPackageService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _branchService = branchService;
            _itemService = itemService;
            _packageService = packageService;
            _supplierService = supplierService;
            _stockInHeaderService = stockInHeaderService;
            _stockInDetailService = stockInDetailService;
            _requestService = requestService;
            _stockInReturnHeaderService = stockInReturnHeaderService;
        }

        public List<StockInDetailForStockInReturnVm> GetSiDetailForReturn(int supplierId, int purchaseOrderId)
        {

            // خاصة بالمحروق
            var branchClassificationId = (from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == purchaseOrderId)
                                          join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                                          select branch.BranchClassificationId).FirstOrDefault();


            var detailedList = from stockInHeader in _stockInHeaderService.GetAll().AsQueryable()
                               join stockInDetail in _stockInDetailService.GetAll().AsQueryable() on stockInHeader.BaseId equals stockInDetail.StockInId
                               join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on stockInHeader.PurchaseOrderId equals po.BaseId into res from result in res.DefaultIfEmpty()
                               join item in _itemService.GetAll().AsQueryable() on stockInDetail.ItemId equals item.BaseId
                               join itemPackage in _itemPackageService.GetAll().AsQueryable() on stockInDetail.ItemPackageId equals itemPackage.BaseId
                               join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId //---------->>> fuck area
                               join returnDetail in (from r in _repository.GetAll().AsQueryable() group r by new { r.StockInHeaderId, r.ItemId, r.ExpireDate } into g select new { g.Key.ItemId, g.Key.StockInHeaderId, g.Key.ExpireDate, Quantity = g.Sum(x => x.Quantity) ?? 0, PreviousBonus = g.Sum(x => x.BonusQuantity) ?? 0 }) on new { StoId = (int)stockInDetail.StockInId, stockInDetail.ExpireDate, stockInDetail.ItemId } equals new { StoId = (int)returnDetail.StockInHeaderId, returnDetail.ExpireDate, returnDetail.ItemId } into returnDetailList
                               from returnDetail in returnDetailList.DefaultIfEmpty()
                               where stockInHeader.SupplierId == supplierId && stockInHeader.PurchaseOrderId == purchaseOrderId
                               select new StockInDetailForStockInReturnVm
                               {
                                   ReceiptId = stockInHeader.ReceiptId,
                                   PoReceiptId = result == null ? 0 : result.ReceiptId,
                                   StockInHeaderId = stockInDetail.StockInId,
                                   BonusQuantity = 0,
                                   ExpireDate = stockInDetail.ExpireDate,
                                   ItemName = item.NameArab,
                                   ItemNameEng = item.NameEng,
                                   PackageName = package.NameArab, //-------->> fuck area
                                   Price = stockInDetail.Price,
                                   //Quantity = stockInDetail.QuantityReceived - (returnDetail == null ? 0 : returnDetail.Quantity),
                                   Quantity = 0,
                                   ItemId = stockInDetail.ItemId,
                                   BatchNumber = stockInDetail.BatchNumber,
                                   ItemPackageId = stockInDetail.ItemPackageId, //-------->> fuck area
                                   StockInQuantity = stockInDetail.QuantityReceived,
                                   PreviousQuantity = returnDetail == null ? 0 : returnDetail.Quantity,
                                   PurchaseOrderId = purchaseOrderId,
                                   ConsumerPrice = stockInDetail.ConsumerPrice,
                                   Value = stockInDetail.Price * (stockInDetail.QuantityReceived - (returnDetail == null ? 0 : returnDetail.Quantity)),
                                   StockInQuantityBonus = stockInDetail.BonusReceived,
                                   PreviousQuantityBonus = returnDetail == null ? 0 : returnDetail.PreviousBonus,
                                   AddedDiscountPercent = stockInDetail.AddedDiscountPercent,
                                   AddedDiscountValue = stockInDetail.AddedDiscountValue,
                                   DiscountValue = stockInDetail.DiscountValue,
                                   DiscountPercent = stockInDetail.DiscountPercent,
                                   TotalPrice = stockInDetail.TotalPrice,
                                   NetValue = stockInDetail.NetValue,
                                   TotalValue = stockInDetail.TotalValue,
                                   VatValue = stockInDetail.VatValue,
                                   NoVat = branchClassificationId == 2 ? true : item.NoVat.GetValueOrDefault()
                               };

            return detailedList.ToList();
        }

        public List<StockInDetailForStockInReturnVm> GetSiDetailForEditReturn(int requestId)
        {
            var request = _requestService.Request_GetRequest(requestId, 22).ToCollection<StockInReturnDetailVm>().ToList();
            var itemsIds = request.Select(x => x.ItemId).Distinct().ToList();
            var stockInIds = request.Select(x => x.StockInHeaderId).Distinct().ToList();
            var details = (
                            from stockIn in _stockInDetailService.GetAll().AsQueryable().Where(so => stockInIds.Contains(so.StockInId)
                            && itemsIds.Contains(so.ItemId))

                            join returnDetail in (from r in _repository.GetAll().AsQueryable()
                             group r by new { r.StockInHeaderId, r.ItemId, r.ExpireDate,r.PurchaseOrderHeader /*, r.ItemPackageId*/ }
                             into g 
                             select new {
                                 /*g.Key.ItemPackageId ,*/
                                 g.Key.ItemId,
                                 g.Key.StockInHeaderId,
                                 g.Key.ExpireDate,
                                 Quantity = g.Sum(x => x.Quantity ?? 0), PreviousBonus = g.Sum(x => x.BonusQuantity) ?? 0 })
                              on new { stoId = (int)stockIn.StockInId, stockIn.ExpireDate, stockIn.ItemId /*, stockIn.ItemPackageId*/ } equals new { stoId = (int)returnDetail.StockInHeaderId, returnDetail.ExpireDate, returnDetail.ItemId /*, returnDetail.ItemPackageId*/} into returnDetailList
                            from returnDetail in returnDetailList.DefaultIfEmpty()
                            select new StockInDetailForStockInReturnVm
                            {
                                StockInHeaderId = stockIn.StockInId,
                                BonusQuantity = stockIn.BonusQuantity,
                                ExpireDate = stockIn.ExpireDate,
                                ItemName = stockIn.Item.NameArab,
                                ItemNameEng = stockIn.Item.NameEng,
                                //PackageName = stockIn.ItemPackage.Package.NameArab, //-------->> fuck area
                                Price = stockIn.Price,
                                Quantity = stockIn.QuantityReceived,
                                ItemId = stockIn.ItemId,
                                BatchNumber = stockIn.BatchNumber,
                                //ItemPackageId = stockIn.ItemPackageId, //-------->> fuck area
                                StockInQuantity = stockIn.QuantityReceived,
                                PreviousQuantity = returnDetail == null ? 0 : returnDetail.Quantity,
                                StockInQuantityBonus = stockIn.BonusQuantity,
                                PreviousQuantityBonus = returnDetail == null ? 0 : returnDetail.PreviousBonus,
                                AddedDiscountPercent = stockIn.AddedDiscountPercent,
                                AddedDiscountValue = stockIn.AddedDiscountValue,
                                DiscountValue = stockIn.DiscountValue,
                                DiscountPercent = stockIn.DiscountPercent,
                                TotalPrice = stockIn.TotalPrice,
                                NetValue = stockIn.NetValue,
                                TotalValue = stockIn.TotalValue,
                                VatValue = stockIn.VatValue,
                                NoVat = stockIn.Item.NoVat.GetValueOrDefault()
                            }).ToList();

            var d = from req in request
                    join det in details.AsEnumerable() on new { req.StockInHeaderId, req.ItemId, req.ExpireDate } equals new { det.StockInHeaderId, det.ItemId, det.ExpireDate }

                    select new StockInDetailForStockInReturnVm
                    {
                        StockInHeaderId = det.StockInHeaderId,
                        BonusQuantity = req.BonusQuantity,
                        ExpireDate = det.ExpireDate,
                        ItemName = det.ItemName,
                        ItemNameEng = det.ItemNameEng,
                        PackageName = det.PackageName,
                        Price = det.Price,
                        Quantity = req.Quantity,
                        ItemId = det.ItemId,
                        BatchNumber = det.BatchNumber,
                        ItemPackageId = det.ItemPackageId,
                        StockInQuantity = det.StockInQuantity,
                        PreviousQuantity = det.PreviousQuantity ?? 0,
                        PreviousQuantityBonus = det.PreviousQuantityBonus ?? 0,
                        PurchaseOrderId = req.PurchaseOrderHeaderId,
                        ConsumerPrice = req.ConsumerPrice,
                        Value = req.Value,
                        Serial = req.Serial,
                        StockInQuantityBonus = req.StockInQuantityBonus,
                        AddedDiscountPercent = det.AddedDiscountPercent,
                        DiscountPercent = det.DiscountPercent,
                        AddedDiscountValue = det.AddedDiscountValue,
                        DiscountValue = det.DiscountValue,
                        NetValue = det.NetValue,
                        VatValue = det.VatValue,
                        TotalPrice = det.TotalPrice,
                        TotalValue = det.TotalValue,
                        NoVat = det.NoVat
                    };

            return d.ToList();
        }

        public List<StockInReturnDetailVm> GetStockInReturnRequestDetails(int id)
        {
            throw new NotImplementedException();
        }

        public List<StockInReturnDetailVm> GetStockInReturnDetails(int id)
        {
            var date =
                from stockInReturnHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                from stockInReturnDetail in _repository.GetAll().AsQueryable().Where(x=>x.StockInReturnHeaderId == stockInReturnHeader.BaseId)
                from stockInHeader in _stockInHeaderService.GetAll().AsQueryable().Where(x=>x.BaseId == stockInReturnDetail.StockInHeaderId).DefaultIfEmpty()
                from purchaseOrderHeader in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x=>x.BaseId == stockInReturnDetail.PurchaseOrderHeaderId).DefaultIfEmpty()
                join item in _itemService.GetAll().AsQueryable() on stockInReturnDetail.ItemId equals item.BaseId
                join itemPackage in _itemPackageService.GetAll().AsQueryable() on stockInReturnDetail.ItemPackageId equals itemPackage.BaseId
                join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId   //-------------->> fuck area
                where stockInReturnDetail.StockInReturnHeaderId == id
                select new StockInReturnDetailVm
                {
                    BaseId = stockInReturnDetail.BaseId,
                    StockInReturnHeaderId = stockInReturnDetail.BaseId,
                    StockInReturnReceiptId = stockInReturnHeader.ReceiptId,
                    ItemPackageId = stockInReturnDetail.ItemPackageId, //-------------->> fuck area
                    ItemId = stockInReturnDetail.ItemId,
                    BatchNumber = stockInReturnDetail.BatchNumber,
                    ConsumerPrice = stockInReturnDetail.ConsumerPrice,
                    ExpireDate = stockInReturnDetail.ExpireDate,
                    PurchaseOrderHeaderId = stockInReturnDetail.PurchaseOrderHeaderId,
                    PurchaseOrderReceiptId = purchaseOrderHeader.ReceiptId,
                    Quantity = stockInReturnDetail.Quantity,
                    Price = stockInReturnDetail.Price,
                    StockInQuantity = stockInReturnDetail.StockInQuantity,
                    StockInHeaderId = stockInReturnDetail.StockInHeaderId,
                    StockInReceiptId = stockInHeader.ReceiptId,
                    Value = stockInReturnDetail.Value,
                    Serial = stockInReturnDetail.Serial,
                    UserDesc = stockInReturnDetail.UserDesc,
                    DocHeaderId = stockInReturnDetail.DocHeaderId,
                    ItemName = item.NameArab,
                    ItemNameEng = item.NameEng,
                    PackageName = package.NameArab, //-------------->> fuck area
                    Remarks = stockInReturnDetail.Remarks,
                    Notes = stockInReturnDetail.Notes,
                    TotalPrice = stockInReturnDetail.TotalPrice,
                    TotalValue = stockInReturnDetail.TotalValue,
                    NetValue = stockInReturnDetail.NetValue,
                    AddedDiscountPercent = stockInReturnDetail.AddedDiscountPercent,
                    AddedDiscountValue = stockInReturnDetail.AddedDiscountValue,
                    DiscountPercent = stockInReturnDetail.DiscountPercent,
                    DiscountValue = stockInReturnDetail.DiscountValue,
                    VatValue = stockInReturnDetail.VatValue,
                    BonusQuantity = stockInReturnDetail.BonusQuantity,
                    StockInQuantityBonus = stockInReturnDetail.BonusQuantity
                };
            return date.ToList();
        }
    }
}
