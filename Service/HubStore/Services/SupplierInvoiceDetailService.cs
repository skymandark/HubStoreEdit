using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using Newtonsoft.Json;
using PowerfulExtensions.Linq;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class SupplierInvoiceDetailService : BaseService<SupplierInvoiceDetail>, ISupplierInvoiceDetailService
    {
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IPurchaseOrderDetailsService _purchaseOrderDetailsService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly IPurchaseOrderReturnDetailService _purchaseOrderReturnDetailService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly ISupplierInvoiceHeaderService _invoiceHeaderService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;
        private readonly IRequestService _requestService;
        private readonly IBranchService _branchService;
        private readonly ISupplierService _supplierService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly IItemPackageService _itemPackageService;

        public SupplierInvoiceDetailService(IRepository<SupplierInvoiceDetail> repository, IPurchaseOrderHeaderService purchaseOrderHeaderService, IPurchaseOrderDetailsService purchaseOrderDetailsService, IStockInDetailService stockInDetailService, IPurchaseOrderReturnDetailService purchaseOrderReturnDetailService, IItemService itemService, IPackageService packageService, IStockInHeaderService stockInHeaderService, ISupplierInvoiceHeaderService invoiceHeaderService, IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService, IRequestService requestService, IBranchService branchService,IItemPackageService itemPackageService, ISupplierService supplierService, ISectionService sectionService, IMainItemService mainItemService, ISubItemService subItemService) : base(repository)
        {
            _itemPackageService = itemPackageService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _purchaseOrderDetailsService = purchaseOrderDetailsService;
            _stockInDetailService = stockInDetailService;
            _purchaseOrderReturnDetailService = purchaseOrderReturnDetailService;
            _itemService = itemService;
            _packageService = packageService;
            _stockInHeaderService = stockInHeaderService;
            _invoiceHeaderService = invoiceHeaderService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
            _requestService = requestService;
            _branchService = branchService;
            _supplierService = supplierService;
            _sectionService = sectionService;
            _mainItemService = mainItemService;
            _subItemService = subItemService;
        }

        public List<PoDetailInvoice> GetPoDetailForInvoice(int purchaseOrderId, string userId)
        {

            #region  GetPendingRequests

            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 8 && x.Status == 12 && x.UserId == userId && (x.RequestDefId == 5 || x.RequestDefId == 6)).ToList();
            var invoiceHeaders = new List<SupplierInvoiceHeader>();
            var invoiceDetails = new List<SupplierInvoiceDetail>();
            foreach (var item in req)
            {
                if (item.RequestDefId == 5)
                {
                    var inHeader = JsonConvert.DeserializeObject<SupplierInvoiceHeader>(item.RequestContent);
                    inHeader.BaseId = item.RequestId;
                    invoiceHeaders.Add(inHeader);
                }
                if (item.RequestDefId == 6)
                {

                    var inDetail = JsonConvert.DeserializeObject<SupplierInvoiceDetail>(item.RequestContent);
                    inDetail.InvoiceHeaderId = item.RequestId;
                    invoiceDetails.Add(inDetail);
                }
            }


            var models = from head in invoiceHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                         join detail in invoiceDetails on head.BaseId equals detail.InvoiceHeaderId
                         group new { head, detail } by new { detail.ItemId } into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault())
                         };

            #endregion

            var branchClassificationId = (from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == purchaseOrderId)
                                          join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                                          select branch.BranchClassificationId).FirstOrDefault();

            // get current purchase order with items and packages data
            var pod = from ph in _purchaseOrderHeaderService.GetAll().AsQueryable()
                      join pd in _purchaseOrderDetailsService.GetAll().AsQueryable() on ph.BaseId equals pd.PurchaseOrderId
                      join itm in _itemService.GetAll().AsQueryable() on pd.ItemId equals itm.BaseId
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on pd.ItemPackageId equals itemPackage.BaseId
                      join pack in _packageService.GetAll() on itemPackage.PackageId equals pack.BaseId //----------------->>> fuck area
                     where ph.BaseId == purchaseOrderId
                      select new
                      {
                          PurachaseOrderId = ph.BaseId,
                          ItemId = itm.BaseId,
                          ItemName = itm.NameArab,
                          ItemNameEng = itm.NameEng,
                          Quantity = pd.Quantity,
                          BounceQuantity = pd.BonusQuantity,
                          ItemPackageId = pd.ItemPackageId,
                          PackageName = pack.NameArab,
                          NetValue = pd.NetValue,
                          VatValue = pd.VatValue,
                          TotalValue = pd.TotalValue,
                          Price = pd.Price,
                          AddedDiscountPercent = pd.AddedDiscountPercent,
                          AddedDiscountValue = pd.AddedDiscountValue,
                          MainDiscountValue = pd.MainDiscountValue,
                          MainDiscountPercent = pd.MainDiscountPercent,
                          TotalPrice = pd.TotalPrice,
                          NoVat = branchClassificationId ==2 ?true :  itm.NoVat

                      };



            // get previous stokin for the current purchase order
            var stIn = from stockInH in _stockInHeaderService.GetAll().AsQueryable()
                       join stockInD in _stockInDetailService.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockInId
                       where stockInH.PurchaseOrderId == purchaseOrderId
                       group new { stockInH, stockInD } by new { stockInD.ItemId, stockInH.BaseId, stockInH.TransactionTypeId, stockInD.ConsumerPrice, stockInD.ExpireDate, stockInD.BatchNumber, stockInH.ReceiptId , TransactionDetailId =stockInD.BaseId}
                into g
                       select new
                       {
                           TransactionId = g.Key.BaseId,
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.stockInD.QuantityReceived),
                           BounceQuantity = g.Sum(x => x.stockInD.BonusReceived),
                           TransactionTypeId = g.Key.TransactionTypeId,
                           ConsumerPrice = g.Key.ConsumerPrice,
                           ExpireDate = g.Key.ExpireDate,
                           BatchNumber = g.Key.BatchNumber,
                           ReceiptId = g.Key.ReceiptId,
                           TransactionDetailId = g.Key.TransactionDetailId

                       };

            // get the purchase order returns of the current purchase order
            var poRet = from poRetH in _purchaseOrderReturnHeaderService.GetAll().AsQueryable()
                        join poRetD in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on poRetH.BaseId equals poRetD.PoReturnId
                        where poRetH.PurchaseOrderId == purchaseOrderId
                        group new { poRetH, poRetD } by new { poRetD.ItemId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.poRetD.Quantity)
                        };


            // get the purchase order invoices of the current purchase order
            var inv = from invH in _invoiceHeaderService.GetAll().AsQueryable()
                      join invD in _repository.GetAll().AsQueryable() on invH.BaseId equals invD.InvoiceHeaderId
                      where invH.PurchaseOrderId == purchaseOrderId
                      group new { invH, invD } by new { invD.ItemId }
                into g
                      select new
                      {
                          ItemId = g.Key.ItemId,
                          Quantity = g.Sum(x => x.invD.Quantity)
                      };


            var dataForm = from poList in pod.AsEnumerable()
                           from stInList in stIn.AsEnumerable().Distinct().Where(st => st.ItemId == poList.ItemId).DefaultIfEmpty()
                           from poRetList in poRet.AsEnumerable().Distinct().Where(poR => poR.ItemId == poList.ItemId).DefaultIfEmpty()
                           from prevReq in models.AsEnumerable().Where(pr => pr.ItemId == poList.ItemId).DefaultIfEmpty()
                           from invList in inv.AsEnumerable().Where(invoice => invoice.ItemId == poList.ItemId).DefaultIfEmpty()
                           where (((stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                  + (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity)))
                                 - ((prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity))
                                    + (invList == null ? 0 : Convert.ToInt32(invList.Quantity))) > 0 || (poList.BounceQuantity > 0))
                           select new PoDetailInvoice()
                           {
                               ItemId = poList.ItemId,
                               PurchaseOrderQuantity = poList.Quantity,
                               PurchaseOrderBonusQuantity = poList.BounceQuantity,
                               ItemName = poList.ItemName,
                               ItemNameEng = poList.ItemNameEng,
                               PurchaseOrderId = purchaseOrderId,
                               PreviousQuantity = invList == null ? 0 : invList.Quantity,
                               ReturnQuantity = poRetList == null ? 0 : poRetList.Quantity,
                               StockInQuantity = stInList == null ? 0 : stInList.Quantity,
                               ItemPackageId = poList.ItemPackageId, //----------------->>> fuck area
                               PackageName = poList.PackageName, //----------------->>> fuck area
                               InvoiceQuantity = ((stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                                  + (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity)))
                                                  - ((prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity))
                                                  + (invList == null ? 0 : Convert.ToInt32(invList.Quantity))),
                               RequestPendingQuantity = prevReq == null ? 0 : prevReq.Quantity,
                               InvoicePrice = Math.Round(poList.Price, 2),
                               VatValue = poList.VatValue.GetValueOrDefault(),
                               //  ConsumerPrice = poList.Price,
                               TotalValue = poList.TotalValue,
                               NetValue = poList.NetValue.GetValueOrDefault(),
                               AddedDiscountPercent = poList.AddedDiscountPercent.GetValueOrDefault(),
                               AddedDiscountValue = poList.AddedDiscountValue.GetValueOrDefault(),
                               DiscountValue = poList.MainDiscountValue.GetValueOrDefault(),
                               DiscountPercent = poList.MainDiscountPercent.GetValueOrDefault(),
                               TotalPrice = poList.TotalPrice,
                               NoVat = poList.NoVat.GetValueOrDefault(),
                               TransactionTypeName = stInList.TransactionTypeId == 1 ? "اذن استلام" : "طلب شراء",
                               ConsumerPrice = stInList.ConsumerPrice,
                               ExpireDate = stInList.ExpireDate,
                               BatchNumber = stInList.BatchNumber,
                               StockInBonusQuantity = stInList.BounceQuantity,
                               TransactionReceiptId = stInList.ReceiptId,
                               TransactionTypeId = stInList.TransactionTypeId == 1 ? 2 : stInList.TransactionTypeId,
                               TransactionId = stInList.TransactionId,
                               TransactionDetailId = stInList.TransactionDetailId
                           };
            return dataForm.ToList();
        }

        public List<PoDetailInvoice> GetPoDetailForEditInvoice(int purchaseOrderId, int requestId, string userId)
        {

            #region  GetPendingRequests

            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 8 && x.Status == 12 && x.UserId == userId && (x.RequestDefId == 5 || x.RequestDefId == 6) && x.RequestId != requestId).ToList();
            var invoiceHeaders = new List<SupplierInvoiceHeader>();
            var invoiceDetails = new List<SupplierInvoiceDetail>();
            foreach (var item in req)
            {
                if (item.RequestDefId == 5)
                {
                    var inHeader = JsonConvert.DeserializeObject<SupplierInvoiceHeader>(item.RequestContent);
                    inHeader.BaseId = item.RequestId;
                    invoiceHeaders.Add(inHeader);
                }
                if (item.RequestDefId == 6)
                {

                    var inDetail = JsonConvert.DeserializeObject<SupplierInvoiceDetail>(item.RequestContent);
                    inDetail.InvoiceHeaderId = item.RequestId;
                    invoiceDetails.Add(inDetail);
                }
            }


            var models = from head in invoiceHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                         join detail in invoiceDetails on head.BaseId equals detail.InvoiceHeaderId
                         group new { head, detail } by new { detail.ItemId } into g
                         select new
                         {
                             ItemId = g.Key.ItemId,
                             Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault())
                         };

            #endregion


            var requestDetails = _requestService.Request_GetRequest(requestId, 6).ToCollection<SupplierInvoiceDetailVm>().AsEnumerable();
            var reqD = from rq in requestDetails
                       group new { rq } by new { rq.ItemId }
                into g
                       select new
                       {
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.rq.Quantity.GetValueOrDefault())
                       };


            var branchClassificationId = (from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == purchaseOrderId)
                                          join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                                          select branch.BranchClassificationId).FirstOrDefault();

            // get current purchase order with items and packages data
            var pod = from ph in _purchaseOrderHeaderService.GetAll().AsQueryable()
                      join pd in _purchaseOrderDetailsService.GetAll().AsQueryable() on ph.BaseId equals pd.PurchaseOrderId
                      join itm in _itemService.GetAll().AsQueryable() on pd.ItemId equals itm.BaseId
                      join itemPackage in _itemPackageService.GetAll().AsQueryable() on pd.ItemPackageId equals itemPackage.BaseId
                      join pack in _packageService.GetAll() on itemPackage.PackageId equals pack.BaseId //----------------->>> fuck area
                     where ph.BaseId == purchaseOrderId
                      select new
                      {
                          PurachaseOrderId = ph.BaseId,
                          ItemId = itm.BaseId,
                          ItemName = itm.NameArab,
                          ItemNameEng = itm.NameEng,
                          Quantity = pd.Quantity,
                          BounceQuantity = pd.BonusQuantity,
                          ItemPackageId = itemPackage.BaseId, //----------------->>> fuck area
                          PackageName = pack.NameArab, //----------------->>> fuck area
                          NetValue = pd.NetValue,
                          VatValue = pd.VatValue,
                          TotalValue = pd.TotalValue,
                          Price = pd.Price,
                          AddedDiscountPercent = pd.AddedDiscountPercent,
                          AddedDiscountValue = pd.AddedDiscountValue,
                          MainDiscountValue = pd.MainDiscountValue,
                          MainDiscountPercent = pd.MainDiscountPercent,
                          TotalPrice = pd.TotalPrice,
                          NoVat = branchClassificationId == 2 ? true : itm.NoVat

                      };

            // get previous stokin for the current purchase order
            var stIn = from stockInH in _stockInHeaderService.GetAll().AsQueryable()
                       join stockInD in _stockInDetailService.GetAll().AsQueryable() on stockInH.BaseId equals stockInD.StockInId
                       where stockInH.PurchaseOrderId == purchaseOrderId
                       group new { stockInH, stockInD } by new { stockInD.ItemId, stockInH.BaseId, stockInH.TransactionTypeId, stockInD.ConsumerPrice, stockInD.ExpireDate, stockInD.BatchNumber, stockInH.ReceiptId,TransactionDetailId = stockInD.BaseId }
                into g
                       select new
                       {
                           TransactionId = g.Key.BaseId,
                           ItemId = g.Key.ItemId,
                           Quantity = g.Sum(x => x.stockInD.QuantityReceived),
                           BounceQuantity = g.Sum(x => x.stockInD.BonusReceived),
                           TransactionTypeId = g.Key.TransactionTypeId,
                           ConsumerPrice = g.Key.ConsumerPrice,
                           ExpireDate = g.Key.ExpireDate,
                           BatchNumber = g.Key.BatchNumber,
                           ReceiptId = g.Key.ReceiptId,
                           TransactionDetailId = g.Key.TransactionDetailId
                       };

            var poRet = from poRetH in _purchaseOrderReturnHeaderService.GetAll().AsQueryable()
                        join poRetD in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on poRetH.BaseId equals poRetD.PoReturnId
                        where poRetH.PurchaseOrderId == purchaseOrderId
                        group new { poRetH, poRetD } by new { poRetD.ItemId }
                into g
                        select new
                        {
                            ItemId = g.Key.ItemId,
                            Quantity = g.Sum(x => x.poRetD.Quantity)
                        };


            // get the purchase order invoices of the current purchase order
            var inv = from invH in _invoiceHeaderService.GetAll().AsQueryable()
                      join invD in _repository.GetAll().AsQueryable() on invH.BaseId equals invD.InvoiceHeaderId
                      where invH.PurchaseOrderId == purchaseOrderId
                      group new { invH, invD } by new { invD.ItemId }
                into g
                      select new
                      {
                          ItemId = g.Key.ItemId,
                          Quantity = g.Sum(x => x.invD.Quantity)
                      };


            var dataForm = from poList in pod.AsEnumerable()
                           from stInList in stIn.AsEnumerable().Where(st => st.ItemId == poList.ItemId).DefaultIfEmpty()
                           from poRetList in poRet.AsEnumerable().Where(poR => poR.ItemId == poList.ItemId).DefaultIfEmpty()
                           from r in reqD.AsEnumerable().Where(rD => rD.ItemId == poList.ItemId).DefaultIfEmpty()
                           from prevReq in models.AsEnumerable().Where(pr => pr.ItemId == poList.ItemId).DefaultIfEmpty()
                           from invList in inv.AsEnumerable().Where(invoice => invoice.ItemId == poList.ItemId).DefaultIfEmpty()
                           where (((stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                  + (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity)))
                                 - ((prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity))
                                    + (invList == null ? 0 : Convert.ToInt32(invList.Quantity))) > 0 || (poList.BounceQuantity > 0))
                           select new PoDetailInvoice()
                           {
                               ItemId = poList.ItemId,
                               PurchaseOrderQuantity = poList.Quantity,
                               ItemName = poList.ItemName,
                               ItemNameEng = poList.ItemNameEng,
                               PurchaseOrderId = purchaseOrderId,
                               PreviousQuantity = invList == null ? 0 : invList.Quantity,
                               ReturnQuantity = poRetList == null ? 0 : poRetList.Quantity,
                               StockInQuantity = stInList == null ? 0 : stInList.Quantity,
                               ItemPackageId = poList.ItemPackageId, //----------------->>> fuck area
                               PackageName = poList.PackageName, //----------------->>> fuck area
                               InvoiceQuantity = r == null ? ((stInList == null ? 0 : Convert.ToInt32(stInList.Quantity.GetValueOrDefault()))
                                                           + (poRetList == null ? 0 : Convert.ToInt32(poRetList.Quantity)))
                                                          - ((prevReq == null ? 0 : Convert.ToInt32(prevReq.Quantity))
                                                             + (invList == null ? 0 : Convert.ToInt32(invList.Quantity))
                                                             + (r == null ? 0 : Convert.ToInt32(r.Quantity))) : Convert.ToInt32(r.Quantity),
                               RequestPendingQuantity = prevReq == null ? 0 : prevReq.Quantity,
                               //InvoicePrice = Math.Round(poList.NetValue.GetValueOrDefault() / poList.Quantity, 2),
                               InvoicePrice = Math.Round(poList.Price, 2),
                               VatValue = Math.Round(poList.VatValue.GetValueOrDefault() / poList.Quantity, 2),
                               Quantity = (r == null ? 0 : Convert.ToInt32(r.Quantity)),
                               //  ConsumerPrice = poList.Price,
                               TotalValue = poList.TotalValue,
                               NetValue = poList.NetValue.GetValueOrDefault(),
                               AddedDiscountPercent = poList.AddedDiscountPercent.GetValueOrDefault(),
                               AddedDiscountValue = poList.AddedDiscountValue.GetValueOrDefault(),
                               DiscountValue = poList.MainDiscountValue.GetValueOrDefault(),
                               DiscountPercent = poList.MainDiscountPercent.GetValueOrDefault(),
                               TotalPrice = poList.TotalPrice,
                               NoVat = poList.NoVat.GetValueOrDefault(),
                               TransactionTypeName = stInList.TransactionTypeId == 1 ? "اذن استلام" : "طلب شراء",
                               ConsumerPrice = stInList.ConsumerPrice,
                               ExpireDate = stInList.ExpireDate,
                               BatchNumber = stInList.BatchNumber,
                               StockInBonusQuantity = stInList.BounceQuantity,
                               TransactionReceiptId = stInList.ReceiptId,
                               TransactionTypeId = stInList.TransactionTypeId == 1 ? 2 : stInList.TransactionTypeId,
                               TransactionId =  stInList.TransactionId,
                               TransactionDetailId = stInList.TransactionDetailId
                           };

            return dataForm.ToList();
        }

        public List<SupplierInvoiceDetailDto> GetRequestDetails(int id, string userId, int? purchaseOrderId)
        {
            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 8 && x.Status == 12 && x.UserId == userId && (x.RequestDefId == 5 || x.RequestDefId == 6 && x.RequestId != id)).ToList();
            var invoiceHeaders = new List<SupplierInvoiceHeader>();
            var invoiceDetails = new List<SupplierInvoiceDetail>();
            foreach (var item in req)
            {
                if (item.RequestDefId == 5)
                {
                    var inHeader = JsonConvert.DeserializeObject<SupplierInvoiceHeader>(item.RequestContent);
                    inHeader.BaseId = item.RequestId;
                    invoiceHeaders.Add(inHeader);
                }
                if (item.RequestDefId == 6)
                {
                    var inDetail = JsonConvert.DeserializeObject<SupplierInvoiceDetail>(item.RequestContent);
                    inDetail.InvoiceHeaderId = item.RequestId;
                    invoiceDetails.Add(inDetail);
                }
            }

            var pendingRequests =
                (from head in invoiceHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                 join detail in invoiceDetails on head.BaseId equals detail.InvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.TransactionTypeId, detail.TransactionId, detail.TransactionDetailId } into g
                 select new StockInPoReturnRequest
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     TransactionTypeId = g.Key.TransactionTypeId,
                     TransactionId = g.Key.TransactionId,
                     TransactionDetailId = g.Key.TransactionDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();



            var previousInvoices =
                (from head in _invoiceHeaderService.GetAll().AsQueryable().Where(x => x.PurchaseOrderId == purchaseOrderId)
                 join detail in _repository.GetAll().AsQueryable() on head.BaseId equals detail.InvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.TransactionTypeId, detail.TransactionId, detail.TransactionDetailId } into g
                 select new StockInPoReturnRequest
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     TransactionTypeId = g.Key.TransactionTypeId,
                     TransactionId = g.Key.TransactionId,
                     TransactionDetailId = g.Key.TransactionDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();



            var detailList = _requestService.Request_GetRequest(id, 6).ToCollection<SupplierInvoiceDetailDto>().ToList();
            var itemsIds = detailList.Select(x => x.ItemId).ToList();
            //var packagesId = detailList.Select(x => x.PackageId).ToList();
            var itemsList = _itemService.GetAll().AsQueryable().Where(x => itemsIds.Contains(x.BaseId))
                .ToList();
            //var packagesList = _packageService.GetAll().AsQueryable().Where(x => packagesId.Contains(x.BaseId))
            //    .ToList();


            var stockInDetails = (
                from detail in detailList
                from pending in pendingRequests.Where(x => x.TransactionTypeId == TransactionTypeData.StockIn && x.TransactionId == detail.TransactionId && x.TransactionDetailId == detail.TransactionDetailId).DefaultIfEmpty()
                from previous in previousInvoices.Where(y => y.TransactionDetailId == detail.TransactionDetailId).DefaultIfEmpty()
                from item in itemsList.Where(x => x.BaseId == detail.ItemId).DefaultIfEmpty()
                from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == detail.ItemPackageId).DefaultIfEmpty()
                from pack in _packageService.GetAll().AsQueryable().Where(n => n.BaseId == itemPackage.PackageId).DefaultIfEmpty()
                    //from package in packagesList.Where(x => x.BaseId == detail.PackageId).DefaultIfEmpty()
                from stockIn in _stockInHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == detail.TransactionId)
                select new SupplierInvoiceDetailDto
                {
                    TransactionReceiptId = stockIn.ReceiptId,
                    ItemId = detail.ItemId,
                    ItemPackageId = detail.ItemPackageId,
                    ItemName = item.NameArab,
                    ItemNameEng = item.NameEng,
                    Value = detail.TotalValue,
                    TotalValue = detail.TotalValue,
                    AddedDiscountPercent = detail.AddedDiscountPercent,
                    TotalPrice = detail.TotalPrice,
                    BatchNumber = detail.BatchNumber,
                    NetValue = detail.NetValue,
                    AddedDiscountValue = detail.AddedDiscountValue,
                    Price = detail.Price,
                    Serial = detail.Serial,
                    Quantity = detail.Quantity,
                    VatValue = detail.VatValue,
                    ConsumerPrice = detail.ConsumerPrice,
                    ExpireDate = detail.ExpireDate,
                    PackageName = pack.NameArab,
                    DiscountValue = detail.DiscountValue,
                    DiscountPercent = detail.DiscountPercent,
                    TransactionTypeId = detail.TransactionTypeId == 1 ? 2 : detail.TransactionTypeId,
                    TransactionDetailId = detail.TransactionDetailId,
                    TransactionId = detail.TransactionId ,
                    TransactionTypeName = detail.TransactionTypeId == 2 ? "اذن استلام" : "",
                    PendingQuantity = pending != null ? pending.Quantity : 0,
                    PreviousQuantity = previous != null ? previous.Quantity : 0,
                    PendingBonusQuantity = pending != null ? pending.BonusQuantity : 0,
                    PreviousBonusQuantity = previous != null ? previous.BonusQuantity : 0,
                    TransactionQuantity = detail.Quantity,
                    BonusQuantity = detail.BonusQuantity,
                    TransactionBonusQuantity = detail.BonusQuantity
                }).ToList();
            return stockInDetails;
        }


        public bool IsSupplierInvoiceCompleted(int purchaseOrderId)
        {
            var purchaseOrderQuantity = _purchaseOrderDetailsService.GetAll().AsQueryable()
                .Where(x => x.PurchaseOrderId == purchaseOrderId).Select(s => s.Quantity).Sum();

            var purchaseOrderBonusQuantity = _purchaseOrderDetailsService.GetAll().AsQueryable()
               .Where(x => x.PurchaseOrderId == purchaseOrderId).Select(s => s.BonusQuantity).Sum();


            var data = from poHeader in _purchaseOrderHeaderService.GetAll().AsQueryable()
                       join invoiceHeader in _invoiceHeaderService.GetAll().AsQueryable() on poHeader.BaseId equals invoiceHeader.PurchaseOrderId into invoiceHeaderList
                       from invoiceHeader in invoiceHeaderList.DefaultIfEmpty()
                       join invoiceDetail in _repository.GetAll().AsQueryable() on invoiceHeader.BaseId equals invoiceDetail.InvoiceHeaderId into invoiceDetailList
                       from invoiceDetail in invoiceDetailList.DefaultIfEmpty()
                       where poHeader.BaseId == purchaseOrderId
                       group new { poHeader, invoiceHeader, invoiceDetail } by new { poHeader.BaseId } into myGroup
                       select new
                       {
                           PurchaseOrderId = myGroup.Key.BaseId,
                           Quantity = myGroup.Sum(x => x.invoiceDetail.Quantity.GetValueOrDefault()) + myGroup.Sum(x => x.invoiceDetail.BonusQuantity),
                       };

            var invoiceQuantity = data.Select(x => x.Quantity).FirstOrDefault(); // 20

            if ((purchaseOrderQuantity + purchaseOrderBonusQuantity) == invoiceQuantity)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public List<SupplierInvoiceDetailDto> ReadInvoiceDetail(int id)
        {
            var Data = from supDetail in _repository.GetAll().AsQueryable().Where(x => x.InvoiceHeaderId == id)
                       join item in _itemService.GetAll().AsQueryable() on supDetail.ItemId equals item.BaseId
                       join itemPackage in _itemPackageService.GetAll().AsQueryable() on supDetail.ItemPackageId equals itemPackage.BaseId
                       join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                       select new SupplierInvoiceDetailDto
                       {
                           InvoiceHeaderId = supDetail.InvoiceHeaderId,
                           ItemId = supDetail.ItemId,
                           ItemName = item.NameArab,
                           ItemNameEng = item.NameEng,
                           ItemPackageId = supDetail.ItemPackageId,
                           PackageName = package.NameArab,
                           Price = supDetail.Price ?? 0,
                           Quantity = supDetail.Quantity ?? 0,
                           Remarks = supDetail.Remarks,
                           Serial = supDetail.Serial,
                           Value = supDetail.Value ?? 0,
                           AddedDiscountPercent = supDetail.AddedDiscountPercent,
                           AddedDiscountValue = supDetail.AddedDiscountValue,
                           ConsumerPrice = supDetail.ConsumerPrice,
                           DiscountPercent = supDetail.DiscountPercent,
                           DiscountValue = supDetail.DiscountValue,
                           NetValue = supDetail.NetValue,
                           TotalValue = supDetail.TotalValue,
                           VatValue = supDetail.VatValue
                       };
            return Data.ToList();
        }


        public List<StockInPoReturn> GetStockInPoReturn(int purchaseOrderId)
        {
            var stockIn = from stockInHeader in _stockInHeaderService.GetAll().AsQueryable().Where(x => x.PurchaseOrderId == purchaseOrderId)
                          join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on stockInHeader.PurchaseOrderId equals po.BaseId into result
                          from res in result.DefaultIfEmpty()
                          select new StockInPoReturn
                          {
                              POReceiptId = res == null ? 0 : res.ReceiptId,
                              TransactionTypeId = TransactionTypeData.StockIn,
                              TransactionTypeName = "اذن استلام",
                              TransactionId = stockInHeader.BaseId,
                              TotalValue = stockInHeader.TotalValue,
                              PurchaseOrderId = purchaseOrderId,
                              TransactionReceiptId = stockInHeader.ReceiptId
                          };

            var poReturn = _purchaseOrderReturnHeaderService.GetAll().AsQueryable()
                .Where(x => x.PurchaseOrderId == purchaseOrderId).Select(x => new StockInPoReturn
                {
                    POReceiptId = 0,
                    TransactionTypeId = TransactionTypeData.PurchaseOrderReturn,
                    TransactionTypeName = "مرتجع أ/ش",
                    TransactionId = x.BaseId,
                    TotalValue = x.TotalValue,
                    PurchaseOrderId = purchaseOrderId,
                    TransactionReceiptId = 0
                }).ToList();
            var data = stockIn.ToList().Union(poReturn).ToList();
            return data;
        }

        public List<SupplierInvoiceDetailDto> GetStockInPoReturnDetail(int transactionTypeId, int transactionId, string userId, int purchaseOrderId)
        {

            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 8 && x.Status == 12 && x.UserId == userId && (x.RequestDefId == 5 || x.RequestDefId == 6)).ToList();
            var invoiceHeaders = new List<SupplierInvoiceHeader>();
            var invoiceDetails = new List<SupplierInvoiceDetail>();
            foreach (var item in req)
            {
                if (item.RequestDefId == 5)
                {
                    var inHeader = JsonConvert.DeserializeObject<SupplierInvoiceHeader>(item.RequestContent);
                    inHeader.BaseId = item.RequestId;
                    invoiceHeaders.Add(inHeader);
                }
                if (item.RequestDefId == 6)
                {
                    var inDetail = JsonConvert.DeserializeObject<SupplierInvoiceDetail>(item.RequestContent);
                    inDetail.InvoiceHeaderId = item.RequestId;
                    invoiceDetails.Add(inDetail);
                }
            }

            var pendingRequests =
                (from head in invoiceHeaders.Where(x => x.PurchaseOrderId == purchaseOrderId)
                 join detail in invoiceDetails on head.BaseId equals detail.InvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.TransactionTypeId, detail.TransactionId, detail.TransactionDetailId, head.ReceiptId } into g
                 select new StockInPoReturnRequest
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     TransactionTypeId = g.Key.TransactionTypeId,
                     TransactionId = g.Key.TransactionId,
                     TransactionDetailId = g.Key.TransactionDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity),
                     TransactionReceiptId = g.Key.ReceiptId
                 }).ToList();



            var previousInvoices =
                (from head in _invoiceHeaderService.GetAll().AsQueryable().Where(x => x.PurchaseOrderId == purchaseOrderId)
                 join detail in _repository.GetAll().AsQueryable() on head.BaseId equals detail.InvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.TransactionTypeId, detail.TransactionId, detail.TransactionDetailId } into g
                 select new StockInPoReturnRequest
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     TransactionTypeId = g.Key.TransactionTypeId,
                     TransactionId = g.Key.TransactionId,
                     TransactionDetailId = g.Key.TransactionDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();


            if (transactionTypeId == TransactionTypeData.StockIn)
            {
                var stockIn = _stockInDetailService.GetAll().AsQueryable().Where(x => x.StockInId == transactionId)
                    .ToList();
                var stockInItemsId = stockIn.Select(x => x.ItemId).ToList();
                //var packagesId = stockIn.Select(x => x.PackageId).ToList(); --------->> fuck area
                var stockInItems = _itemService.GetAll().AsQueryable().Where(x => stockInItemsId.Contains(x.BaseId))
                    .ToList();
                //var stockInPackages = _packageService.GetAll().AsQueryable().Where(x => packagesId.Contains(x.BaseId)) --------->> fuck area
                //    .ToList();


                var branchClassificationId = (from po in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == purchaseOrderId)
                                              join branch in _branchService.GetAll().AsQueryable() on po.BranchId equals branch.BaseId
                                              select branch.BranchClassificationId).FirstOrDefault();

                var stockInDetails = (
                    from purchaseOrderHeader in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == purchaseOrderId).ToList()
                    from purchaseOrderDetail in _purchaseOrderDetailsService.GetAll().AsQueryable().Where(x=>x.PurchaseOrderId == purchaseOrderHeader.BaseId).DefaultIfEmpty().ToList()
                    from stockInHeader in _stockInHeaderService.GetAll().AsQueryable().Where(x=>x.PurchaseOrderId == purchaseOrderId).DefaultIfEmpty().ToList()
                    from stockInDetail in stockIn.Where(x => x.StockInId == (stockInHeader == null ? 0 : stockInHeader.BaseId) && x.ItemId == purchaseOrderDetail.ItemId)
                    from pending in pendingRequests.Where(x => x.TransactionTypeId == TransactionTypeData.StockIn && x.TransactionId == transactionId && x.TransactionDetailId == stockInDetail.BaseId).DefaultIfEmpty()
                    from previous in previousInvoices.Where(y => y.TransactionDetailId == stockInDetail.BaseId).DefaultIfEmpty()
                    from item in stockInItems.Where(x => x.BaseId == stockInDetail.ItemId).DefaultIfEmpty()
                    from ItemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == stockInDetail.ItemPackageId).DefaultIfEmpty()
                    from Pack in _packageService.GetAll().AsQueryable().Where(n => n.BaseId == ItemPackage.PackageId).DefaultIfEmpty()
                        //from package in stockInPackages.Where(x => x.BaseId == stockInDetail.PackageId).DefaultIfEmpty() --------->> fuck area
                    select new SupplierInvoiceDetailDto
                    {
                        TransactionReceiptId = stockInHeader.ReceiptId,
                        ItemId = stockInDetail.ItemId,
                        ItemPackageId = stockInDetail.ItemPackageId, //--------->> fuck area
                        ItemName = item.NameArab,
                        ItemNameEng = item.NameEng,
                        Value = stockInDetail.TotalValue,
                        TotalValue = stockInDetail.TotalValue,
                        AddedDiscountPercent = stockInDetail.AddedDiscountPercent,
                        TotalPrice = stockInDetail.TotalPrice,
                        BatchNumber = stockInDetail.BatchNumber,
                        NetValue = stockInDetail.NetValue,
                        AddedDiscountValue = stockInDetail.AddedDiscountValue,
                        Price = stockInDetail.Price,
                        Serial = stockInDetail.Serial,
                        NoVat = branchClassificationId == 2 ? true : item.NoVat,
                        Quantity = stockInDetail.QuantityReceived.GetValueOrDefault(0) - (pending != null ? pending.Quantity : 0) - (previous != null ? previous.Quantity : 0),
                        VatValue = stockInDetail.VatValue,
                        ConsumerPrice = stockInDetail.ConsumerPrice,
                        ExpireDate = stockInDetail.ExpireDate,
                        PackageName = Pack.NameArab, //--------->> fuck area
                        DiscountValue = stockInDetail.DiscountValue,
                        DiscountPercent = stockInDetail.DiscountPercent,
                        TransactionTypeId = transactionTypeId,
                        TransactionDetailId = stockInDetail.BaseId,
                        TransactionId = stockInDetail.StockInId,
                        TransactionTypeName = "اذن استلام",
                        PendingQuantity = pending != null ? pending.Quantity : 0,
                        PreviousQuantity = previous != null ? previous.Quantity : 0,
                        PendingBonusQuantity = pending != null ? pending.BonusQuantity : 0,
                        PreviousBonusQuantity = previous != null ? previous.BonusQuantity : 0,
                        TransactionQuantity = stockInDetail.QuantityReceived ?? 0,
                        BonusQuantity = stockInDetail.BonusReceived.GetValueOrDefault(0) - (pending != null ? pending.BonusQuantity : 0) - (previous != null ? previous.BonusQuantity : 0),
                        TransactionBonusQuantity = stockInDetail.BonusReceived.GetValueOrDefault(0),
                        PoAddedDiscountPercent = purchaseOrderDetail.AddedDiscountPercent.GetValueOrDefault(),
                        PoAddedDiscountValue = purchaseOrderDetail.AddedDiscountValue.GetValueOrDefault(),
                        PoDiscountPercent = purchaseOrderDetail.MainDiscountPercent.GetValueOrDefault(),
                        PoDiscountValue = purchaseOrderDetail.MainDiscountValue.GetValueOrDefault(),
                        PoNetValue = purchaseOrderDetail.NetValue.GetValueOrDefault(),
                        PoTotalPrice = purchaseOrderDetail.TotalPrice,
                        PoTotalValue = purchaseOrderDetail.TotalValue,
                        PoVatValue = purchaseOrderDetail.VatValue.GetValueOrDefault(),
                        PoQuantity = purchaseOrderDetail.Quantity,
                        PoBonusQuantity = purchaseOrderDetail.BonusQuantity.GetValueOrDefault()
                    }).ToList();
                return stockInDetails.Where(x => x.Quantity > 0 || x.BonusQuantity > 0).ToList();
            }
            else
            {
                var poReturnList = _purchaseOrderReturnDetailService.GetAll().AsQueryable()
                    .Where(x => x.PoReturnId == transactionId).ToList();
                var stockInItemsId = poReturnList.Select(x => x.ItemId).ToList();
                var packagesId = poReturnList.Select(x => x.PackageId).ToList();
                var poReturnItems = _itemService.GetAll().AsQueryable().Where(x => stockInItemsId.Contains(x.BaseId))
                    .ToList();
                var poReturnPackages = _packageService.GetAll().AsQueryable().Where(x => packagesId.Contains(x.BaseId))
                    .ToList();


                var poReturnDetails =
                    from poReturn in poReturnList
                    from pending in pendingRequests.Where(x => x.TransactionTypeId == TransactionTypeData.PurchaseOrderReturn && x.TransactionId == transactionId && x.TransactionDetailId == poReturn.BaseId).DefaultIfEmpty()
                    from previous in previousInvoices.Where(y => y.TransactionDetailId == poReturn.BaseId).DefaultIfEmpty()
                    from item in poReturnItems.Where(x => x.BaseId == poReturn.ItemId).DefaultIfEmpty()
                    from package in poReturnPackages.Where(x => x.BaseId == poReturn.PackageId).DefaultIfEmpty()
                    select new SupplierInvoiceDetailDto()
                    {
                        ItemId = poReturn.ItemId,
                        ItemPackageId = poReturn.PackageId,
                        ItemName = item.NameArab,
                        ItemNameEng = item.NameEng,
                        Value = poReturn.TotalValue,
                        TotalValue = poReturn.TotalValue,
                        AddedDiscountPercent = poReturn.AddedDiscountPercent,
                        TotalPrice = poReturn.Price.GetValueOrDefault(),
                        NetValue = poReturn.NetValue,
                        AddedDiscountValue = poReturn.AddedDiscountValue,
                        Price = poReturn.Price ?? 0,
                        Serial = poReturn.Serial,
                        NoVat = item.NoVat,
                        Quantity = poReturn.Quantity.GetValueOrDefault(0) - (pending != null ? pending.Quantity : 0) - (previous != null ? previous.Quantity : 0),
                        VatValue = poReturn.VatValue,
                        ConsumerPrice = poReturn.ConsumerPrice,
                        PackageName = package.NameArab,
                        DiscountValue = poReturn.DiscountValue,
                        DiscountPercent = poReturn.DiscountPercent,
                        TransactionTypeId = transactionTypeId,
                        TransactionDetailId = poReturn.BaseId,
                        TransactionId = poReturn.PoReturnId,
                        TransactionTypeName = "مرتجع أ/ش",
                        PendingQuantity = pending != null ? pending.Quantity : 0,
                        PreviousQuantity = previous != null ? previous.Quantity : 0,
                        PendingBonusQuantity = pending != null ? pending.BonusQuantity : 0,
                        PreviousBonusQuantity = previous != null ? previous.BonusQuantity : 0,
                        TransactionQuantity = poReturn.Quantity.GetValueOrDefault(),
                        BonusQuantity = poReturn.BonusQuantity.GetValueOrDefault(0) - (pending != null ? pending.BonusQuantity : 0) - (previous != null ? previous.BonusQuantity : 0),
                        TransactionBonusQuantity = poReturn.BonusQuantity.GetValueOrDefault(0)
                    };
                return poReturnDetails.Where(x => x.Quantity > 0 || x.BonusQuantity > 0).ToList();
            }
        }

        public IQueryable<SupplierInvoiceDetailDto> GetSupplierInvoiceDetails(int SupplierInvoiceId)
        {
            var Data = from supInv in _repository.GetAll().AsQueryable().Where(x => x.InvoiceHeaderId == SupplierInvoiceId)
                       join supInvHeader in _invoiceHeaderService.GetAll().AsQueryable() on supInv.InvoiceHeaderId equals supInvHeader.BaseId
                       join item in _itemService.GetAll().AsQueryable() on supInv.ItemId equals item.BaseId
                       join itemPackage in _itemPackageService.GetAll().AsQueryable() on supInv.ItemPackageId equals itemPackage.BaseId
                       join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId
                       join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on supInvHeader.PurchaseOrderId equals po.BaseId
                       select new SupplierInvoiceDetailDto
                       {
                           ReceiptId = po.ReceiptId,
                           BaseId = supInv.BaseId,
                           BatchNumber = supInv.BatchNumber,
                           AddedDiscountPercent = supInv.AddedDiscountPercent,
                           AddedDiscountValue = supInv.AddedDiscountValue,
                           ConsumerPrice = supInv.ConsumerPrice,
                           BonusQuantity = supInv.BonusQuantity,
                           DiscountPercent = supInv.DiscountPercent,
                           DiscountValue = supInv.DiscountValue,
                           ExpireDate = supInv.ExpireDate,
                           InvoiceHeaderId = supInv.InvoiceHeaderId,
                           ItemId = supInv.ItemId,
                           ItemName = item.NameArab,
                           ItemNameEng = item.NameEng,
                           NetValue = supInv.NetValue,
                           NoVat = item.NoVat,
                           ItemPackageId = supInv.ItemPackageId,
                           PackageName = package.NameArab,
                           Quantity = supInv.Quantity.GetValueOrDefault(),
                           Remarks = supInv.Remarks,
                           TotalValue = supInv.TotalValue,
                           TotalPrice = supInv.TotalPrice,
                           VatValue = supInv.VatValue,
                           Serial = supInv.Serial
                       };
            return Data;
        }

        public IQueryable<PurchasesInvoicedReportDto> GetPurchasesInvoiced(DateTime fromDate, DateTime toDate, int? branchId)
        {
            var data =
                from invoiceHeader in _invoiceHeaderService.GetAll().AsQueryable().Where(x=>x.DocDate >= fromDate && x.DocDate <= toDate && (x.BranchId == branchId || branchId == null))
                join invoiceDetail in _repository.GetAll().AsQueryable() on invoiceHeader.BaseId equals invoiceDetail.InvoiceHeaderId
                join branch in _branchService.GetAll().AsQueryable() on invoiceHeader.BranchId equals branch.BaseId
                join supplier in _supplierService.GetAll().AsQueryable() on invoiceHeader.SupplierId equals supplier.BaseId
                join item in _itemService.GetAll().AsQueryable() on invoiceDetail.ItemId equals item.BaseId
                join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
                join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
                join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
                select new PurchasesInvoicedReportDto
                {
                    DocDate = invoiceHeader.DocDate,
                    BranchId = invoiceHeader.BranchId,
                    BranchName = branch.Name_Arab,
                    InvoiceId = invoiceHeader.ReceiptId,
                    TotalValue = invoiceHeader.TotalValue,
                    NetValue = invoiceHeader.NetValue,
                    MainItemId = item.MainItemId,
                    SectionId = item.SectionId,
                    SectionName = section.SectionName,
                    SubItemName = subItem.SubItemName,
                    MainItemName = mainItem.MainItemName,
                    SubItemId = item.SubItemId,
                    IsDeficient = item.IsDeficient,
                    //IsExpired = item.IsExpired,
                    IsFridge = item.IsFridge,
                    IsGifts = item.IsGifts,
                    IsNoStock = item.IsNoStock,
                    IsOnline = item.IsOnline,
                    IsPoints = item.IsPoints,
                    IsPos = item.IsPos,
                    IsPromoted = item.IsPromoted,
                    IsUnTradable = item.IsUnTradable,
                    IsUnderSelling = item.IsUnderSelling,
                    ItemId = invoiceDetail.ItemId,
                    ItemName = item.NameArab,
                    ItemNameEng = item.NameEng,
                    Claimed = invoiceHeader.Claimed,
                    SupplierId = invoiceHeader.SupplierId,
                    SupplierName = supplier.Name_Arab,
                    TotalAddedDiscount = invoiceHeader.TotalAddedDiscount,
                    TotalDiscount = invoiceHeader.TotalDiscount,
                    TotalPrice = invoiceHeader.TotalPrice,
                    VatValue = invoiceHeader.VatValue
                };

            return data.AsQueryable().Distinct(x => x.InvoiceId).AsQueryable();
        }

    }
}













//#region InvoiceQuery




//var stIn = from StockInDetails in _stockInDetailService.GetAll().AsEnumerable()
//    join StockInHeaders in _stockInHeaderService.GetAll().AsQueryable() on StockInDetails.StockInId equals
//        StockInHeaders.BaseId
//    where
//        StockInHeaders.PurchaseOrderId == purchaseOrderId
//    group StockInDetails by new
//    {
//        StockInDetails.ItemId
//    }
//    into g
//    select new
//    {
//        ItemId = g.Key.ItemId,
//        TotalReceived = (int?) g.Sum(p => p.QuantityReceived)
//    };

// var supInv = from SuppInvoiceDetails in _repository.GetAll().AsQueryable()
//     join SuppInvoiceHeader in _invoiceHeaderService.GetAll().AsQueryable() on SuppInvoiceDetails.InvoiceHeaderId equals
//         SuppInvoiceHeader.BaseId
//     where
//         SuppInvoiceHeader.PurchaseOrderId == purchaseOrderId
//     group SuppInvoiceDetails by new
//     {
//         SuppInvoiceDetails.ItemId
//     }
//     into g
//     select new
//     {
//         ItemId = g.Key.ItemId,
//         TotalInvoice = (int?)g.Sum(p => p.Quantity)
//     };

// var poReturn = from ReturnDetails in _purchaseOrderReturnDetailService.GetAll().AsQueryable()
//     join ReturnHeader in _purchaseOrderReturnHeaderService.GetAll().AsQueryable() on ReturnDetails.PoReturnId equals
//         ReturnHeader.BaseId
//     where
//         ReturnHeader.PurchaseOrderId == purchaseOrderId
//     group ReturnDetails by new
//     {
//         ReturnDetails.ItemId
//     }
//     into g
//     select new
//     {
//         ItemId = g.Key.ItemId,
//         TotalReturn = (int?)g.Sum(p => p.Quantity)
//     };

// var poPo = from PODetails in _purchaseOrderDetailsService.GetAll().AsQueryable()
//     join POHeader in _purchaseOrderHeaderService.GetAll().AsQueryable() on PODetails.PurchaseOrderId
//         equals
//         POHeader.BaseId
//     where
//         POHeader.BaseId == purchaseOrderId
//     select new
//     {
//         POHeader,
//         PODetails
//     };

// var result = from poD in poPo
//     join stInD in stIn on poD.PODetails.ItemId equals stInD.ItemId into stInLeft
//     from stInList in stInLeft.DefaultIfEmpty()
//     join suppInvoiceD in supInv on poD.PODetails.ItemId equals suppInvoiceD.ItemId into suppInvoiceLeft
//     from suppInvoiceList in suppInvoiceLeft.DefaultIfEmpty()
//     join returnD in poReturn on poD.PODetails.ItemId equals returnD.ItemId into returnLeft
//     from returnList in returnLeft.DefaultIfEmpty()
//     select new
//     {
//         POId = poD.POHeader.BaseId,
//         ItemId = poD.PODetails.ItemId ,
//         POQty = poD.PODetails.Quantity,
//         ReceivedQty = stInList == null ? 0 : stInList.TotalReceived.GetValueOrDefault(),
//         ReturnQty = returnList == null? 0 :  returnList.TotalReturn.GetValueOrDefault(),
//         InvoiceQty = suppInvoiceList == null ? 0 : suppInvoiceList.TotalInvoice.GetValueOrDefault(),
//     };

// var res1 = result.ToList();
// #endregion
