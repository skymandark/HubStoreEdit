using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using CoreOne.HubStore.Contracts;
using Newtonsoft.Json;
using PowerfulExtensions.Linq;
using Service.HubStore.Helpers;


namespace Service.HubStore.Services
{
    public class ClientInvoiceDetailService : BaseService<ClientInvoiceDetail>, IClientInvoiceDetailService
    {
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly ISellOrderDetailsService _sellOrderDetailsService;
        private readonly IClientService _clientService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;
        private readonly IStockOutReturnDetailService _stockOutReturnDetailService;
        private readonly IRequestService _requestService;
        private readonly ISystemUtilityService _systemUtilityService;
        private readonly IMessagePortalService _messagePortalService;
        private readonly IBranchService _branchService;
        private readonly IVendorService _vendorService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly IDistrictService _districtService;
        private readonly IDealerService _dealerService;
        private readonly IBranchClassificationService _branchClassificationService;
        private readonly IItemPackageService _itemPackageService;

        public ClientInvoiceDetailService(IRepository<ClientInvoiceDetail> repository, ISellOrderHeaderService sellOrderHeaderService, ISellOrderDetailsService sellOrderDetailsService, IClientService clientService, IItemService itemService, IPackageService packageService, IClientInvoiceHeaderService clientInvoiceHeaderService, IStockOutHeaderService stockOutHeaderService, IStockOutDetailService stockOutDetailService, IStockOutReturnHeaderService stockOutReturnHeaderService, IStockOutReturnDetailService stockOutReturnDetailService, IRequestService requestService, ISystemUtilityService systemUtilityService, IMessagePortalService messagePortalService, IBranchService branchService, IVendorService vendorService, ISectionService sectionService, IMainItemService mainItemService, IDealerService dealerService, ISubItemService subItemService, IDistrictService districtService, IBranchClassificationService branchClassificationService , IItemPackageService itemPackageService) : base(repository)
        {
            _itemPackageService = itemPackageService;
            _branchClassificationService = branchClassificationService;
            _dealerService = dealerService;
            _mainItemService = mainItemService;
            _subItemService = subItemService;
            _districtService = districtService;
            _sectionService = sectionService;
            _sellOrderHeaderService = sellOrderHeaderService;
            _sellOrderDetailsService = sellOrderDetailsService;
            _clientService = clientService;
            _itemService = itemService;
            _packageService = packageService;
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _stockOutHeaderService = stockOutHeaderService;
            _stockOutDetailService = stockOutDetailService;
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
            _stockOutReturnDetailService = stockOutReturnDetailService;
            _requestService = requestService;
            _systemUtilityService = systemUtilityService;
            _messagePortalService = messagePortalService;
            _branchService = branchService;
            _vendorService = vendorService;
        }

        public List<SoDetailInvoice> GetSoDetailForInvoice(int sellOrderId, string userId)
        {
            var requestHeaders = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 23 && x.Status == 39 && x.UserId == userId && x.RequestDefId == 17)
                .Select(s => new { RequestId = s.RequestId }).Distinct().ToList();

            var requestDetailList = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 23 && x.Status == 39 && x.UserId == userId && x.RequestDefId == 18).ToList();

            var myRequestDetails = requestDetailList.Where(w => requestHeaders.Any(x => x.RequestId == w.RequestId)).Select(s => s.RequestContent).ToList();

            var models = new List<ClientInvoiceDetailType>();
            if (myRequestDetails.Any())
            {
                string delimiter = ",";
                var myRequests = myRequestDetails.Aggregate((i, j) => i + delimiter + j);

                models = JsonConvert.DeserializeObject<IEnumerable<ClientInvoiceDetailType>>("[" + myRequests + "]").ToList();
            }


            var itemIdList = _sellOrderDetailsService.GetAll().AsQueryable()
            .Where(x => x.SellOrderId == sellOrderId).Select(x => x.ItemId).ToList();

            //var packageIdList = _sellOrderDetailsService.GetAll().AsQueryable()
            //    .Where(x => x.SellOrderId == sellOrderId).Select(x => x.PackageId).ToList(); ----------->>> fuck area

            var itemList = _itemService.GetAll().AsQueryable().Where(x => itemIdList.Contains(x.BaseId)).AsEnumerable();
            //var packageList = _packageService.GetAll().AsQueryable().Where(x => packageIdList.Contains(x.BaseId)).AsEnumerable(); ----------->>> fuck area

            var dateFromDb = from so in _sellOrderDetailsService.GetAll().AsEnumerable()
                             join prevRequest in models on so.ItemId equals prevRequest.ItemId into prevRequestList
                             from prevRequest in prevRequestList.DefaultIfEmpty()
                             join myItem in itemList on so.ItemId equals myItem.BaseId
                             join itemPackage in _itemPackageService.GetAll().AsQueryable() on so.ItemPackageId equals itemPackage.BaseId
                             join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId //----------->>> fuck area
                             join stockOut in _stockOutDetailService.GetAll().AsEnumerable() on so.ItemId
                                 equals stockOut.ItemId into stockOutDetail
                             from stockOut in stockOutDetail.DefaultIfEmpty()
                             join returnSo in _stockOutReturnDetailService.GetAll().AsEnumerable() on
                                 so.ItemId equals returnSo.ItemId into returnSoDetail
                             from returnSo in returnSoDetail.DefaultIfEmpty()
                             join invoice in _repository.GetAll().AsEnumerable() on so.ItemId equals
                                 invoice.ItemId into invoiceDetail
                             from invoice in invoiceDetail.DefaultIfEmpty()
                             where so.SellOrderId == sellOrderId
                             group new { so, stockOut, invoice, returnSo, myItem, package, prevRequest } //----------->>> fuck area
                             by new
                             {
                                 so.ItemId,
                                 so.SellOrderId,
                                 so.ItemPackageId, //----------->>> fuck area
                                 so.Quantity,
                                 so.NetValue,
                                 so.VatValue
                             }
                into soGroup
                             select soGroup;


            var stockInHeader = _stockOutHeaderService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == sellOrderId).Select(x => new { BaseId = x.BaseId }).ToList();

            var returnInHeader = _stockOutReturnHeaderService.GetAll().AsQueryable()
                .Where(x => x.OrderId == sellOrderId).Select(x => new { BaseId = x.BaseId }).ToList();

            var invoiceHeader = _clientInvoiceHeaderService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == sellOrderId).Select(x => new { BaseId = x.BaseId }).ToList();

            var modelList = new List<SoDetailInvoice>();

            foreach (var item in dateFromDb)
            {
                var model = new SoDetailInvoice();
                model.ItemId = item.Key.ItemId;
                model.SellOrderQuantity = item.Key.Quantity;
                model.ItemName = item.Select(x => x.myItem.NameArab).FirstOrDefault();
                model.ItemNameEng = item.Select(x => x.myItem.NameEng).FirstOrDefault();
                model.SellOrderId = item.Key.SellOrderId;

                var prevRequestQty = item.Select(x => x.prevRequest).FirstOrDefault() != null ? item.Where(x => x.prevRequest.ItemId == model.ItemId).Select(s => s.prevRequest.Quantity).Distinct().Sum() : 0;


                var stockOutQuantitySum = item.Select(x => x.stockOut).FirstOrDefault() == null ? 0 : item.Select(x => x.stockOut).Distinct(x => x.StockOutHeaderId).Where(a => stockInHeader.Any(a2 => a2.BaseId == a.StockOutHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.StockOutQuantity = stockOutQuantitySum;

                var returnQuantitySum = item.Select(x => x.returnSo).FirstOrDefault() == null ? 0 : item.Select(x => x.returnSo).Distinct(x => x.StockOutReturnHeaderId).Where(a => returnInHeader.Any(a2 => a2.BaseId == a.StockOutReturnHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.ReturnQuantity = returnQuantitySum;

                var previousQuantitySum = item.Select(x => x.invoice).FirstOrDefault() == null ? 0 : item.Select(x => x.invoice).Distinct(x => x.ClientInvoiceHeaderId).Where(a => invoiceHeader.Any(a2 => a2.BaseId == a.ClientInvoiceHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.PreviousQuantity = previousQuantitySum;

                model.InvoicePrice = item.Key.NetValue / item.Key.Quantity;

                model.VatValue = item.Key.VatValue / item.Key.Quantity;

                model.InvoiceQuantity = stockOutQuantitySum + returnQuantitySum - previousQuantitySum - prevRequestQty;

                model.PackageId = item.Key.ItemPackageId; //----------->>> fuck area
                model.PackageName = item.Select(x => x.package.NameArab).FirstOrDefault(); //----------->>> fuck area
                model.RequestPendingQuantity = prevRequestQty;
                if (model.InvoiceQuantity > 0)
                {
                    modelList.Add(model);
                }
            }

            return modelList.ToList();
        }

        public List<SoDetailInvoice> GetSoDetailForEditInvoice(int sellOrderId, int requestId, string userId)
        {
            var requestHeaders = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 23 && x.Status == 39 && x.UserId == userId && x.RequestDefId == 17)
                .Select(s => new { RequestId = s.RequestId }).Distinct().ToList();

            var requestDetailList = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 23 && x.Status == 39 && x.UserId == userId && x.RequestDefId == 18).ToList();

            var myRequestDetails = requestDetailList.Where(w => requestHeaders.Any(x => x.RequestId == w.RequestId)).Select(s => s.RequestContent).ToList();

            var models = new List<ClientInvoiceDetailType>();
            if (myRequestDetails.Any())
            {
                string delimiter = ",";
                var myRequests = myRequestDetails.Aggregate((i, j) => i + delimiter + j);

                models = JsonConvert.DeserializeObject<IEnumerable<ClientInvoiceDetailType>>("[" + myRequests + "]").ToList();
            }


            var requestDetails = _requestService.Request_GetRequest(requestId, 18).ToCollection<ClientInvoiceDetailVm>().AsEnumerable();

            var itemIdList = _sellOrderDetailsService.GetAll().AsQueryable()
           .Where(x => x.SellOrderId == sellOrderId).Select(x => x.ItemId).ToList();

            //var packageIdList = _sellOrderDetailsService.GetAll().AsQueryable()
            //    .Where(x => x.SellOrderId == sellOrderId).Select(x => x.PackageId).ToList(); ----------->>> fuck area

            var itemList = _itemService.GetAll().AsQueryable().Where(x => itemIdList.Contains(x.BaseId)).AsEnumerable();
            //var packageList = _packageService.GetAll().AsQueryable().Where(x => packageIdList.Contains(x.BaseId)).AsEnumerable(); ----------->>> fuck area

            var dateFromDb = from so in _sellOrderDetailsService.GetAll().AsEnumerable()
                             join prevRequest in models on so.ItemId equals prevRequest.ItemId into prevRequestList
                             from prevRequest in prevRequestList.DefaultIfEmpty()
                             join request in requestDetails on so.ItemId equals request.ItemId into myRequest
                             from request in myRequest.DefaultIfEmpty()
                             join myItem in itemList on so.ItemId equals myItem.BaseId
                             join itemPackage in _itemPackageService.GetAll().AsEnumerable() on so.ItemPackageId equals itemPackage.BaseId
                             join package in _packageService.GetAll().AsEnumerable() on itemPackage.PackageId equals package.BaseId //----------->>> fuck area
                             join stockOut in _stockOutDetailService.GetAll().AsEnumerable() on so.ItemId
                                 equals stockOut.ItemId into stockOutDetail
                             from stockOut in stockOutDetail.DefaultIfEmpty()
                             join returnSo in _stockOutReturnDetailService.GetAll().AsEnumerable() on
                                 so.ItemId equals returnSo.ItemId into returnSoDetail
                             from returnSo in returnSoDetail.DefaultIfEmpty()
                             join invoice in _repository.GetAll().AsEnumerable() on so.ItemId equals
                                 invoice.ItemId into invoiceDetail
                             from invoice in invoiceDetail.DefaultIfEmpty()
                             where so.SellOrderId == sellOrderId
                             group new { so, stockOut, invoice, returnSo, myItem, package, request, prevRequest } //----------->>> fuck area
                             by new
                             {
                                 so.ItemId,
                                 so.SellOrderId,
                                 so.ItemPackageId, //----------->>> fuck area
                                 so.Quantity,
                                 so.NetValue,
                                 so.VatValue
                             }
                into soGroup
                             select soGroup;


            var stockInHeader = _stockOutHeaderService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == sellOrderId).Select(x => new { BaseId = x.BaseId }).ToList();

            var returnInHeader = _stockOutReturnHeaderService.GetAll().AsQueryable()
                .Where(x => x.OrderId == sellOrderId).Select(x => new { BaseId = x.BaseId }).ToList();

            var invoiceHeader = _clientInvoiceHeaderService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == sellOrderId).Select(x => new { BaseId = x.BaseId }).ToList();

            var modelList = new List<SoDetailInvoice>();

            foreach (var item in dateFromDb)
            {
                var model = new SoDetailInvoice();
                model.ItemId = item.Key.ItemId;
                model.SellOrderQuantity = item.Key.Quantity;
                model.ItemName = item.Select(x => x.myItem.NameArab).FirstOrDefault();
                model.ItemNameEng = item.Select(x => x.myItem.NameEng).FirstOrDefault();
                model.SellOrderId = item.Key.SellOrderId;

                var prevRequestQty = item.Select(x => x.prevRequest).FirstOrDefault() != null ? item.Where(x => x.prevRequest.ItemId == model.ItemId).Select(s => s.prevRequest.Quantity).Distinct().Sum() : 0;


                var stockOutQuantitySum = item.Select(x => x.stockOut).FirstOrDefault() == null ? 0 : item.Select(x => x.stockOut).Distinct(x => x.StockOutHeaderId).Where(a => stockInHeader.Any(a2 => a2.BaseId == a.StockOutHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.StockOutQuantity = stockOutQuantitySum;

                var returnQuantitySum = item.Select(x => x.returnSo).FirstOrDefault() == null ? 0 : item.Select(x => x.returnSo).Distinct(x => x.StockOutReturnHeaderId).Where(a => returnInHeader.Any(a2 => a2.BaseId == a.StockOutReturnHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.ReturnQuantity = returnQuantitySum;

                var previousQuantitySum = item.Select(x => x.invoice).FirstOrDefault() == null ? 0 : item.Select(x => x.invoice).Distinct(x => x.ClientInvoiceHeaderId).Where(a => invoiceHeader.Any(a2 => a2.BaseId == a.ClientInvoiceHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.PreviousQuantity = previousQuantitySum;

                model.InvoicePrice = item.Key.NetValue / item.Key.Quantity;

                model.VatValue = item.Key.VatValue / item.Key.Quantity;

                model.InvoiceQuantity = item.Select(x => x.request).FirstOrDefault() == null ? stockOutQuantitySum + returnQuantitySum - previousQuantitySum - prevRequestQty : item.Select(s => s.request.Quantity).FirstOrDefault();

                model.PackageId = item.Key.ItemPackageId; //----------->>> fuck area
                model.PackageName = item.Select(x => x.package.NameArab).FirstOrDefault(); //----------->>> fuck area
                model.RequestPendingQuantity = prevRequestQty;
                if (model.InvoiceQuantity > 0)
                {
                    modelList.Add(model);
                }
            }

            return modelList.ToList();
        }

        public List<ClientInvoiceDetailVm> GetRequestDetails(int id, string userId, int sellOrderId)
        {
            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 23 && x.Status == 39 && x.UserId == userId && (x.RequestDefId == 17 || x.RequestDefId == 18 && x.RequestId != id)).ToList();
            var invoiceHeaders = new List<ClientInvoiceHeader>();
            var invoiceDetails = new List<ClientInvoiceDetail>();
            foreach (var item in req)
            {
                if (item.RequestDefId == 17)
                {
                    var inHeader = JsonConvert.DeserializeObject<ClientInvoiceHeader>(item.RequestContent);
                    inHeader.BaseId = item.RequestId;
                    invoiceHeaders.Add(inHeader);
                }
                if (item.RequestDefId == 18)
                {
                    var inDetail = JsonConvert.DeserializeObject<ClientInvoiceDetail>(item.RequestContent);
                    inDetail.ClientInvoiceHeaderId = item.RequestId;
                    invoiceDetails.Add(inDetail);
                }
            }

            var pendingRequests =
                (from head in invoiceHeaders.Where(x => x.SellOrderId == sellOrderId)
                 join detail in invoiceDetails on head.BaseId equals detail.ClientInvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.StockOutHeaderId, detail.StockOutDetailId } into g
                 select new StockOutForInvoice
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     StockOutHeaderId = g.Key.StockOutHeaderId,
                     StockOutDetailId = g.Key.StockOutDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();



            var previousInvoices =
                (from head in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.SellOrderId == sellOrderId)
                 join detail in _repository.GetAll().AsQueryable() on head.BaseId equals detail.ClientInvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.StockOutHeaderId, detail.StockOutDetailId } into g
                 select new StockOutForInvoice
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     StockOutHeaderId = g.Key.StockOutHeaderId,
                     StockOutDetailId = g.Key.StockOutDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();


            var stockOut = _requestService.Request_GetRequest(id, 18).ToCollection<ClientInvoiceDetailVm>().ToList();
            var stockOutItemsId = stockOut.Select(x => x.ItemId).ToList();
            //var packagesId = stockOut.Select(x => x.PackageId).ToList();
            var stockOutItems = _itemService.GetAll().AsQueryable().Where(x => stockOutItemsId.Contains(x.BaseId))
                .ToList();
            //var stockOutPackages = _packageService.GetAll().AsQueryable().Where(x => packagesId.Contains(x.BaseId))
            //    .ToList();


            var stockInDetails = (

             from stockOutDetail in stockOut
             from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutDetail.StockOutHeaderId)
             from pending in pendingRequests.Where(x => x.StockOutHeaderId == stockOutDetail.StockOutHeaderId && x.StockOutDetailId == stockOutDetail.StockOutDetailId).DefaultIfEmpty()
             from previous in previousInvoices.Where(y => y.StockOutDetailId == stockOutDetail.StockOutDetailId).DefaultIfEmpty()
             from item in stockOutItems.Where(x => x.BaseId == stockOutDetail.ItemId).DefaultIfEmpty()
             from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutDetail.ItemPackageId).DefaultIfEmpty()
             from package in _packageService.GetAll().AsQueryable().Where(x => x.BaseId == itemPackage.PackageId).DefaultIfEmpty()
             select new ClientInvoiceDetailVm()
             {
                 StockOutReceiptId = stockOutHeader.ReceiptId,
                 ItemId = stockOutDetail.ItemId,
                 ItemPackageId = stockOutDetail.ItemPackageId,
                 ItemName = item.NameArab,
                 ItemNameEng = item.NameEng,
                 Value = stockOutDetail.TotalValue,
                 TotalValue = stockOutDetail.TotalValue,
                 AddedDiscountPercent = stockOutDetail.AddedDiscountPercent,
                 TotalPrice = stockOutDetail.TotalPrice,
                 NetValue = stockOutDetail.NetValue,
                 AddedDiscountValue = stockOutDetail.AddedDiscountValue,
                 Serial = stockOutDetail.Serial,
                 Quantity = stockOutDetail.Quantity - (pending != null ? pending.Quantity : 0) - (previous != null ? previous.Quantity : 0),
                 BonusQuantity = stockOutDetail.BonusQuantity - (pending != null ? pending.BonusQuantity : 0) - (previous != null ? previous.BonusQuantity : 0),
                 VatValue = stockOutDetail.VatValue,
                 ConsumerPrice = stockOutDetail.ConsumerPrice,
                 ExpireDate = stockOutDetail.ExpireDate,
                 PackageName = package.NameArab,
                 DiscountValue = stockOutDetail.DiscountValue,
                 DiscountPercent = stockOutDetail.DiscountPercent,
                 StockOutDetailId = stockOutDetail.StockOutDetailId,
                 StockOutHeaderId = stockOutDetail.StockOutHeaderId,
                 PendingQuantity = pending != null ? pending.Quantity : 0,
                 PreviousQuantity = previous != null ? previous.Quantity : 0,
                 PendingBonusQuantity = pending != null ? pending.BonusQuantity : 0,
                 PreviousBonusQuantity = previous != null ? previous.BonusQuantity : 0,
                 StockOutQuantity = stockOutDetail.Quantity,
                 BatchNumber = stockOutDetail.BatchNumber,
                 SellOrderId = sellOrderId,
                 NoVat = item.NoVat
             }).ToList();
            return stockInDetails.Where(x => x.Quantity > 0 || x.BonusQuantity > 0).ToList();
        }

        public bool IsClientInvoiceCompleted(int sellOrderId)
        {
            var sellOrderQuantity = _sellOrderDetailsService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == sellOrderId).Select(s => s.Quantity).Sum();


            var data = from soHeader in _sellOrderHeaderService.GetAll().AsQueryable()
                       join invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable() on soHeader.BaseId equals invoiceHeader.SellOrderId into invoiceHeaderList
                       from invoiceHeader in invoiceHeaderList.DefaultIfEmpty()
                       join invoiceDetail in _repository.GetAll().AsQueryable() on invoiceHeader.BaseId equals invoiceDetail.ClientInvoiceHeaderId into invoiceDetailList
                       from invoiceDetail in invoiceDetailList.DefaultIfEmpty()
                       where soHeader.BaseId == sellOrderId
                       group new { soHeader, invoiceHeader, invoiceDetail } by new { soHeader.BaseId } into myGroup
                       select new
                       {
                           SellOrderId = myGroup.Key.BaseId,
                           Quantity = myGroup.Sum(x => x.invoiceDetail.Quantity.GetValueOrDefault())
                       };

            var invoiceQuantity = data.Select(x => x.Quantity).FirstOrDefault();


            //var invoiceHeaderId = _clientInvoiceHeaderService.GetAll().AsQueryable()
            //    .Where(x => x.SellOrderId == sellOrderId).Select(s => s.BaseId).FirstOrDefault();

            //var invoiceQuantity = _repository.GetAll().AsQueryable().Where(x => x.ClientInvoiceHeaderId == invoiceHeaderId)
            //    .Select(s => s.Quantity).Sum();

            if (sellOrderQuantity == invoiceQuantity)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public List<ClientInvoiceDetailVm> GetStockOutDetail(int stockOutHeaderId, string userId, int sellOrderId)
        {
            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 23 && x.Status == 39 && x.UserId == userId && (x.RequestDefId == 17 || x.RequestDefId == 18)).ToList();
            var invoiceHeaders = new List<ClientInvoiceHeader>();
            var invoiceDetails = new List<ClientInvoiceDetail>();
            foreach (var item in req)
            {
                if (item.RequestDefId == 17)
                {
                    var inHeader = JsonConvert.DeserializeObject<ClientInvoiceHeader>(item.RequestContent);
                    inHeader.BaseId = item.RequestId;
                    invoiceHeaders.Add(inHeader);
                }
                if (item.RequestDefId == 18)
                {
                    var inDetail = JsonConvert.DeserializeObject<ClientInvoiceDetail>(item.RequestContent);
                    inDetail.ClientInvoiceHeaderId = item.RequestId;
                    invoiceDetails.Add(inDetail);
                }
            }

            var pendingRequests =
                (from head in invoiceHeaders.Where(x => x.SellOrderId == sellOrderId)
                 join detail in invoiceDetails on head.BaseId equals detail.ClientInvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.StockOutHeaderId, detail.StockOutDetailId } into g
                 select new StockOutForInvoice
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     StockOutHeaderId = g.Key.StockOutHeaderId,
                     StockOutDetailId = g.Key.StockOutDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();


            var previousInvoices =
                (from head in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.SellOrderId == sellOrderId)
                 join detail in _repository.GetAll().AsQueryable() on head.BaseId equals detail.ClientInvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.StockOutHeaderId, detail.StockOutDetailId } into g
                 select new StockOutForInvoice
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     StockOutHeaderId = g.Key.StockOutHeaderId,
                     StockOutDetailId = g.Key.StockOutDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();


            var stockOut = _stockOutDetailService.GetAll().AsQueryable().Where(x => x.StockOutHeaderId == stockOutHeaderId)
                .ToList();
            var stockOutItemsId = stockOut.Select(x => x.ItemId).ToList();
            //var packagesId = stockOut.Select(x => x.PackageId).ToList(); ----------->>> fuck area
            var stockOutItems = _itemService.GetAll().AsQueryable().Where(x => stockOutItemsId.Contains(x.BaseId))
                .ToList();
            //var stockOutPackages = _packageService.GetAll().AsQueryable().Where(x => packagesId.Contains(x.BaseId)) ----------->>> fuck area
            //    .ToList();

            var stockOutBranchId = _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutHeaderId).Select(x => x.BranchId).FirstOrDefault();

            var IsBurnedBranch = _branchService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutBranchId).Select(x => x.BranchClassificationId).FirstOrDefault() == 2 ? true : false;

            var stockInDetails = (
             from stockOutDetail in stockOut
             from stockOutheader in _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutDetail.StockOutHeaderId).ToList()
             from sellOrderHeader in _sellOrderHeaderService.GetAll().AsQueryable().Where(x=>x.BaseId == stockOutheader.SellOrderId).DefaultIfEmpty().ToList()
             from sellOrderDetail in _sellOrderDetailsService.GetAll().AsQueryable().Where(x=>x.SellOrderId == sellOrderHeader.BaseId && x.ItemId == stockOutDetail.ItemId).ToList()
             from pending in pendingRequests.Where(x => x.StockOutHeaderId == stockOutHeaderId && x.StockOutDetailId == stockOutDetail.BaseId).DefaultIfEmpty()
             from previous in previousInvoices.Where(y => y.StockOutDetailId == stockOutDetail.BaseId).DefaultIfEmpty()
             from item in stockOutItems.Where(x => x.BaseId == stockOutDetail.ItemId).DefaultIfEmpty()
             from itempackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == stockOutDetail.ItemPackageId)
             from pack in _packageService.GetAll().AsQueryable().Where(n => n.BaseId == itempackage.PackageId)
                 //from package in stockOutPackages.Where(x => x.BaseId == stockOutDetail.PackageId).DefaultIfEmpty() ----------->>> fuck area
             select new ClientInvoiceDetailVm()
             {
                 StockOutReceiptId = stockOutheader.ReceiptId,
                 ItemId = stockOutDetail.ItemId,
                 ItemPackageId = stockOutDetail.ItemPackageId, //----------->>> fuck area
                 ItemName = item.NameArab,
                 ItemNameEng = item.NameEng,
                 Value = stockOutDetail.TotalValue,
                 TotalValue = stockOutDetail.TotalValue,
                 AddedDiscountPercent = stockOutDetail.AddedDiscountPercent,
                 TotalPrice = stockOutDetail.TotalPrice,
                 NetValue = stockOutDetail.NetValue,
                 AddedDiscountValue = stockOutDetail.AddedDiscountValue,
                 Serial = stockOutDetail.Serial,
                 Quantity = stockOutDetail.Quantity - (pending != null ? pending.Quantity : 0) - (previous != null ? previous.BonusQuantity : 0),
                 BonusQuantity = stockOutDetail.BonusQuantity.GetValueOrDefault(0) - (pending != null ? pending.BonusQuantity : 0) - (previous != null ? previous.Quantity : 0),
                 StockOutBonusQuantity = stockOutDetail.BonusQuantity.GetValueOrDefault(0),
                 VatValue = stockOutDetail.VatValue,
                 ConsumerPrice = stockOutDetail.ConsumerPrice,
                 ExpireDate = stockOutDetail.ExpireDate,
                 PackageName = pack.NameArab, //----------->>> fuck area
                 DiscountValue = stockOutDetail.MainDiscountValue,
                 DiscountPercent = stockOutDetail.MainDiscountPercent,
                 StockOutDetailId = stockOutDetail.BaseId,
                 StockOutHeaderId = stockOutDetail.StockOutHeaderId,
                 PendingQuantity = pending != null ? pending.Quantity : 0,
                 PreviousQuantity = previous != null ? previous.BonusQuantity : 0,
                 PendingBonusQuantity = pending != null ? pending.BonusQuantity : 0,
                 PreviousBonusQuantity = previous != null ? previous.Quantity : 0,
                 StockOutQuantity = stockOutDetail.Quantity,
                 BatchNumber = stockOutDetail.BatchNumber,
                 SellOrderId = sellOrderId,
                 NoVat = IsBurnedBranch == false ? item.NoVat : true,
                 IsReviewed = stockOutheader.IsReviewed,
                 SoAddedDiscountPercent = sellOrderDetail.AddedDiscountPercent.GetValueOrDefault(),
                 SoAddedDiscountValue = sellOrderDetail.AddedDiscountValue.GetValueOrDefault(),
                 SoDiscountPercent = sellOrderDetail.MainDiscountPercent.GetValueOrDefault(),
                 SoDiscountValue = sellOrderDetail.MainDiscountValue.GetValueOrDefault(),
                 SoNetValue = sellOrderDetail.NetValue.GetValueOrDefault(),
                 SoTotalPrice = sellOrderDetail.TotalPrice,
                 SoTotalValue = sellOrderDetail.TotalValue,
                 SoVatValue = sellOrderDetail.VatValue.GetValueOrDefault(),
                 SoQuantity = sellOrderDetail.Quantity
             }).ToList();
            return stockInDetails.Where(x => x.Quantity > 0).ToList();
        }

        public List<ClientInvoiceDetailVm> GetAllStockOutDetail(string userId, int sellOrderId)
        {
            var req = _requestService.GetAll().AsQueryable().Where(x => x.Step == 23 && x.Status == 39 && x.UserId == userId && (x.RequestDefId == 17 || x.RequestDefId == 18)).ToList();
            var invoiceHeaders = new List<ClientInvoiceHeader>();
            var invoiceDetails = new List<ClientInvoiceDetail>();
            foreach (var item in req)
            {
                if (item.RequestDefId == 17)
                {
                    var inHeader = JsonConvert.DeserializeObject<ClientInvoiceHeader>(item.RequestContent);
                    inHeader.BaseId = item.RequestId;
                    invoiceHeaders.Add(inHeader);
                }
                if (item.RequestDefId == 18)
                {
                    var inDetail = JsonConvert.DeserializeObject<ClientInvoiceDetail>(item.RequestContent);
                    inDetail.ClientInvoiceHeaderId = item.RequestId;
                    invoiceDetails.Add(inDetail);
                }
            }

            var pendingRequests =
                (from head in invoiceHeaders.Where(x => x.SellOrderId == sellOrderId)
                 join detail in invoiceDetails on head.BaseId equals detail.ClientInvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.StockOutHeaderId, detail.StockOutDetailId } into g
                 select new StockOutForInvoice
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     StockOutHeaderId = g.Key.StockOutHeaderId,
                     StockOutDetailId = g.Key.StockOutDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();


            var previousInvoices =
                (from head in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.SellOrderId == sellOrderId)
                 join detail in _repository.GetAll().AsQueryable() on head.BaseId equals detail.ClientInvoiceHeaderId
                 group new { head, detail } by new { detail.ItemId, detail.StockOutHeaderId, detail.StockOutDetailId } into g
                 select new StockOutForInvoice
                 {
                     ItemId = g.Key.ItemId,
                     Quantity = g.Sum(x => x.detail.Quantity.GetValueOrDefault()),
                     StockOutHeaderId = g.Key.StockOutHeaderId,
                     StockOutDetailId = g.Key.StockOutDetailId,
                     BonusQuantity = g.Sum(x => x.detail.BonusQuantity)
                 }).ToList();

            var stockOutHeaderIds = _stockOutHeaderService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == sellOrderId).Select(s => s.BaseId).ToList();
            var stockOut = _stockOutDetailService.GetAll().AsQueryable().Where(x => stockOutHeaderIds.Any(s => x.StockOutHeaderId == s)).ToList()
                .ToList();
            var stockOutItemsId = stockOut.Select(x => x.ItemId).ToList();
            //var packagesId = stockOut.Select(x => x.PackageId).ToList(); ----------->>> fuck area
            var stockOutItems = _itemService.GetAll().AsQueryable().Where(x => stockOutItemsId.Contains(x.BaseId))
                .ToList();
            //var stockOutPackages = _packageService.GetAll().AsQueryable().Where(x => packagesId.Contains(x.BaseId)) ----------->>> fuck area
            //    .ToList();


            var stockInDetails = (
             from stockOutDetail in stockOut
             from stockOutheader in _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutDetail.StockOutHeaderId).ToList()
             from sellOrderHeader in _sellOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutheader.SellOrderId).DefaultIfEmpty().ToList()
             from sellOrderDetail in _sellOrderDetailsService.GetAll().AsQueryable().Where(x => x.SellOrderId == sellOrderHeader.BaseId && x.ItemId == stockOutDetail.ItemId).ToList()
             from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == stockOutheader.BranchId)
             from pending in pendingRequests.Where(x => x.StockOutDetailId == stockOutDetail.BaseId).DefaultIfEmpty()
             from previous in previousInvoices.Where(y => y.StockOutDetailId == stockOutDetail.BaseId).DefaultIfEmpty()
             from item in stockOutItems.Where(x => x.BaseId == stockOutDetail.ItemId).DefaultIfEmpty()
             from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(n => n.BaseId == stockOutDetail.ItemPackageId).DefaultIfEmpty()
             from pack in _packageService.GetAll().AsQueryable().Where(n => n.BaseId == itemPackage.PackageId).DefaultIfEmpty()
                 //from package in stockOutPackages.Where(x => x.BaseId == stockOutDetail.PackageId).DefaultIfEmpty() ----------->>> fuck area
             select new ClientInvoiceDetailVm()
             {
                 StockOutReceiptId = stockOutheader.ReceiptId,
                 ItemId = stockOutDetail.ItemId,
                 ItemPackageId = stockOutDetail.ItemPackageId, //----------->>> fuck area
                 ItemName = item.NameArab,
                 ItemNameEng = item.NameEng,
                 Value = stockOutDetail.TotalValue,
                 TotalValue = stockOutDetail.TotalValue,
                 AddedDiscountPercent = stockOutDetail.AddedDiscountPercent,
                 TotalPrice = stockOutDetail.TotalPrice,
                 NetValue = stockOutDetail.NetValue,
                 AddedDiscountValue = stockOutDetail.AddedDiscountValue,
                 Serial = stockOutDetail.Serial,
                 Quantity = stockOutDetail.Quantity - (pending != null ? pending.Quantity : 0) - (previous != null ? previous.BonusQuantity : 0),
                 BonusQuantity = stockOutDetail.BonusQuantity.GetValueOrDefault(0) - (pending != null ? pending.BonusQuantity : 0) - (previous != null ? previous.Quantity : 0),
                 StockOutBonusQuantity = stockOutDetail.BonusQuantity.GetValueOrDefault(0),
                 VatValue = stockOutDetail.VatValue,
                 ConsumerPrice = stockOutDetail.ConsumerPrice,
                 ExpireDate = stockOutDetail.ExpireDate,
                 PackageName = pack.NameArab, //----------->>> fuck area
                 DiscountValue = stockOutDetail.MainDiscountValue,
                 DiscountPercent = stockOutDetail.MainDiscountPercent,
                 StockOutDetailId = stockOutDetail.BaseId,
                 StockOutHeaderId = stockOutDetail.StockOutHeaderId,
                 PendingQuantity = pending != null ? pending.Quantity : 0,
                 PreviousQuantity = previous != null ? previous.BonusQuantity : 0,
                 PendingBonusQuantity = pending != null ? pending.BonusQuantity : 0,
                 PreviousBonusQuantity = previous != null ? previous.Quantity : 0,
                 StockOutQuantity = stockOutDetail.Quantity,
                 BatchNumber = stockOutDetail.BatchNumber,
                 SellOrderId = sellOrderId,
                 NoVat = branch.BranchClassificationId == 2 ? true : item.NoVat,
                 SoAddedDiscountPercent = sellOrderDetail.AddedDiscountPercent.GetValueOrDefault(),
                 SoAddedDiscountValue = sellOrderDetail.AddedDiscountValue.GetValueOrDefault(),
                 SoDiscountPercent = sellOrderDetail.MainDiscountPercent.GetValueOrDefault(),
                 SoDiscountValue = sellOrderDetail.MainDiscountValue.GetValueOrDefault(),
                 SoNetValue = sellOrderDetail.NetValue.GetValueOrDefault(),
                 SoTotalPrice = sellOrderDetail.TotalPrice,
                 SoTotalValue = sellOrderDetail.TotalValue,
                 SoVatValue = sellOrderDetail.VatValue.GetValueOrDefault(),
                 SoQuantity = sellOrderDetail.Quantity
             }).ToList().Where(x => x.Quantity > 0).ToList();
            return stockInDetails;
        }

        public ClientInvoicesReportVm GetClientInvoiceReport(int invoiceId)
        {
            var sellOrderReceiptId = 0;
            var model = new ClientInvoicesReportVm(); // Base Model

            var header = _clientInvoiceHeaderService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == invoiceId); //InvoiceHeader

            if (header != null)
                sellOrderReceiptId = _sellOrderHeaderService.GetID(header.SellOrderId.GetValueOrDefault()).ReceiptId;

            var systemUtility = _systemUtilityService.GetAll().AsQueryable().ToList();  // بيانات أساسية للنظام

            var messages = _messagePortalService.GetAll().AsQueryable().Where(x => x.MessagePortalTypeId == 1).Select(s => s.TextArab).ToList();  // الرسائل الموجهة للعملاء

            var branchId = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == header.BaseId)
                .Select(s => s.BranchId).FirstOrDefault();
            var branch = _branchService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == branchId);

            var client = _clientService.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == header.ClientId);
            var delegateCode = client?.EmployeeId;  //كود المندوب


            var detailList = // InvoiceDetailWithItems
                (from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable()
                 join invoiceDetail in _repository.GetAll().AsQueryable() on invoiceHeader.BaseId equals
                     invoiceDetail.ClientInvoiceHeaderId
                 join item in _itemService.GetAll().AsQueryable() on invoiceDetail.ItemId equals item.BaseId
                 join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId into
                     vendorList
                 from vendor in vendorList.DefaultIfEmpty()
                 where invoiceHeader.BaseId == invoiceId
                 select new ClientInvoiceDetailDto
                 {
                     BatchNumber = invoiceDetail.BatchNumber,
                     ExpireDate = invoiceDetail.ExpireDate,
                     BonusQuantity = invoiceDetail.BonusQuantity,
                     ConsumerPrice = invoiceDetail.ConsumerPrice,  //سعر جمهور
                     PharmacyPrice = Math.Round(invoiceDetail.TotalPrice / invoiceDetail.Quantity.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero),   //سعر صيدلي
                     Vat = invoiceDetail.VatValue.GetValueOrDefault(),  //ضريبة ق.م
                     TotalPrice = invoiceDetail.TotalPrice + invoiceDetail.VatValue.GetValueOrDefault(),  //إجمالي السعر -- السعر بعد الضريبة
                     ItemName = item.NameArab,
                     ItemId = item.BaseId,
                     Quantity = invoiceDetail.Quantity.GetValueOrDefault(),
                     VendorName = vendor.NameArab  //مصنع
                 }).ToList();

         //   var tafqet = new tafqet();
            if (header != null)
            {
                var userName = header.UserDesc.Split(';')[0].Split('=')[1];
                model = new ClientInvoicesReportVm
                {
                    InvoiceId = header.ReceiptId,
                    Remarks = header.Remarks,
                    SellOrderId = sellOrderReceiptId,
                    Reference = header.Reference,
                    ClientId = header.ClientId,
                    BranchName = branch?.Name_Arab,
                    ClientName = client?.NameArab,
                    ItemCount = detailList.Count, //عدد الأصناف
                    DocDate = header.DocDate,
                    SellEmployee = userName,
                    CompanyNameArab = systemUtility.Where(s => s.BaseId == 2).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyNameEng = systemUtility.Where(s => s.BaseId == 3).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescAr = systemUtility.Where(s => s.BaseId == 4).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyDescEng = systemUtility.Where(s => s.BaseId == 5).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyEmail = systemUtility.Where(s => s.BaseId == 6).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyTelephone = systemUtility.Where(s => s.BaseId == 7).Select(x => x.UtilityValue).FirstOrDefault(),
                    CompanyAddress = systemUtility.Where(s => s.BaseId == 8).Select(x => x.UtilityValue).FirstOrDefault(),
                    ClientInvoiceDetailList = detailList,
                    TotalPrice = detailList.Sum(x => x.TotalPrice),
                    TotalValue = header.TotalValue,//إجمالي سعر الفاتورة
                    TotalQuantity = detailList.Sum(x => x.Quantity) + detailList.Sum(x => x.BonusQuantity),
                    TotalVat = detailList.Sum(x => x.Vat),
                    NetValue = detailList.Sum(x => x.TotalPrice) - detailList.Sum(x => x.Vat),
                    DelegateCode = delegateCode.GetValueOrDefault(),
                    DelegateName = _clientService.GetEmployeeIdAutoComplete(Convert.ToInt64(delegateCode)).Where(w => w.BaseId == delegateCode).Select(x => x.NameArab).FirstOrDefault(),  //المندوب
                    ClaimDate = header.DocDate.ToString("MM/yyyy"),  //تاريخ المطالبة
                    ////Tafqeet = tafqet.NoToTxt(Convert.ToDouble(detailList.Sum(x => x.TotalPrice)), "جنيه", "قرش"),
                    ForInquiry = systemUtility.Where(s => s.BaseId == 11).Select(x => x.UtilityValue).FirstOrDefault(), //للاستعلام
                    ClientAddress = client?.AddressArab,
                    ClientShipmentLine = client?.AddressArab, //خط العميل
                    Message = String.Join(",", messages), //الرسائل
                    InvoiceMessage = systemUtility.Where(s => s.BaseId == 9).Select(x => x.UtilityText).FirstOrDefault() + " " + systemUtility.Where(s => s.BaseId == 9).Select(x => x.UtilityValue).FirstOrDefault() + " " + systemUtility.Where(s => s.BaseId == 10).Select(x => x.UtilityText).FirstOrDefault() + " " + systemUtility.Where(s => s.BaseId == 10).Select(x => x.UtilityValue).FirstOrDefault() + " " + systemUtility.Where(s => s.BaseId == 10).Select(x => x.Notes).FirstOrDefault(), //رسالة الضريبة
                    TaxLicenseMessage = systemUtility.Where(s => s.BaseId == 13).Select(x => x.UtilityValue).FirstOrDefault(), //رخصة
                    BranchAddress = branch.Address,
                    BranchLicense = branch.License, //رخصة الفرع
                    BranchPhone = branch.Phone,
                    ShowCompanyInfo = _branchService.GetID(header.BranchId).BranchClassificationId != 2,
                    DistrictName = _districtService.GetID(_clientService.GetID(Convert.ToInt32(header.ClientId)).DistrictId).Name_Arab
                };
            }
            return model;
        }

        public IQueryable<ExcludeClientInvoicesVm> GetAllItemsSalesExclude()
        {
            var data =
                from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable()
                join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals clientInvoiceDetail.ClientInvoiceHeaderId
                join item in _itemService.GetAll().AsQueryable() on clientInvoiceDetail.ItemId equals item.BaseId
                where clientInvoiceDetail.Exclude == true
                select new ExcludeClientInvoicesVm
                {
                    BaseId = clientInvoiceDetail.BaseId,
                    ReceiptId = clientInvoiceHeader.ReceiptId,
                    ReceiptTypeId = clientInvoiceHeader.ReceiptTypeId,
                    Quantity = clientInvoiceDetail.Quantity,
                    BonusQuantity = clientInvoiceDetail.BonusQuantity,
                    ItemId = clientInvoiceDetail.ItemId,
                    ItemName = item.NameArab,
                    ItemNameEng = item.NameEng,
                    ClientInvoiceHeaderId = clientInvoiceHeader.BaseId,
                    InvoiceDate = clientInvoiceHeader.DocDate,
                    BatchNumber = clientInvoiceDetail.BatchNumber,
                    ExpireDate = clientInvoiceDetail.ExpireDate,
                    Exclude = clientInvoiceDetail.Exclude.GetValueOrDefault()
                };
            return data;
        }

        public IQueryable<ExcludeClientInvoicesVm> GetItemsToSalesExclude(DateTime fromDate, DateTime toDate, int itemId)
        {
            var data =
               from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable()
               join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals clientInvoiceDetail.ClientInvoiceHeaderId
               join item in _itemService.GetAll().AsQueryable() on clientInvoiceDetail.ItemId equals item.BaseId
               where clientInvoiceHeader.DocDate >= fromDate && clientInvoiceHeader.DocDate <= toDate && clientInvoiceDetail.ItemId == itemId && (clientInvoiceDetail.Exclude == false || clientInvoiceDetail.Exclude == null)
               select new ExcludeClientInvoicesVm
               {
                   Quantity = clientInvoiceDetail.Quantity,
                   ReceiptId = clientInvoiceHeader.ReceiptId,
                   ReceiptTypeId = clientInvoiceHeader.ReceiptTypeId,
                   ItemId = clientInvoiceDetail.ItemId,
                   ItemName = item.NameArab,
                   ItemNameEng = item.NameEng,
                   ClientInvoiceHeaderId = clientInvoiceHeader.BaseId,
                   BaseId = clientInvoiceDetail.BaseId,
                   InvoiceDate = clientInvoiceHeader.DocDate,
                   BatchNumber = clientInvoiceDetail.BatchNumber,
                   ExpireDate = clientInvoiceDetail.ExpireDate,
                   Exclude = clientInvoiceDetail.Exclude.GetValueOrDefault(),
               };
            return data;
        }



        //تحديث الأصناف المستبعدة
        public SuccessMessageDto UpdateSalesToBeExcluded(List<ExcludeClientInvoicesVm> invoicesVm)
        {
            SuccessMessageDto result = new SuccessMessageDto();
            try
            {
                foreach (var sale in invoicesVm.Where(x => x.Exclude))
                {
                    var item = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == sale.BaseId);
                    if (item != null)
                    {
                        item.Exclude = true;
                        _repository.Update(item);
                        _repository.SaveChanges();
                        result.Success = true;
                        result.Message = "تم استبعاد الأصناف المحددة بنجاح";
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                result.Success = false;
                result.Message = "عفواً حدث خطأ أثناء استبعاد الأصناف";
            }
            return result;
        }


        public IQueryable<AverageSalesVm> GetAverageSalesWithinPeriod(DateTime fromDate, DateTime toDate)
        {
            var myCount =
               (from group1 in (from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable()
                                join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals
                                    clientInvoiceDetail.StockOutHeaderId
                                where clientInvoiceHeader.DocDate >= fromDate && clientInvoiceHeader.DocDate <= toDate
                                //&& stockOutDetail.Exclude == false
                                group new { clientInvoiceHeader, clientInvoiceDetail } by new
                                { clientInvoiceDetail.ItemId, clientInvoiceHeader.DocDate }
                    into g
                                select new
                                {
                                    ItemId = g.Key.ItemId,
                                    DocDate = g.Key.DocDate
                                })
                group group1 by new
                {
                    ItemId = group1.ItemId
                } into g
                select new
                {
                    ItemId = g.Key.ItemId,
                    DocDateCount = g.Count()
                });

            var data =
               (from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable()
                join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals
                    clientInvoiceDetail.ClientInvoiceHeaderId
                where clientInvoiceHeader.DocDate >= fromDate && clientInvoiceHeader.DocDate <= toDate
                && (clientInvoiceDetail.Exclude == false || clientInvoiceDetail.Exclude == null)
                group new { clientInvoiceHeader, clientInvoiceDetail, } by new
                { clientInvoiceDetail.ItemId }
                   into g
                select new AverageSalesVm
                {
                    ItemId = g.Key.ItemId,
                    Quantity = g.Sum(x => x.clientInvoiceDetail.Quantity),
                    EstimateAverage = 0,
                    ActualAverage = 0,
                });


            var finalData =
                (from myData in data.AsQueryable()
                 join item in _itemService.GetAll().AsQueryable() on myData.ItemId equals item.BaseId
                 join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
                 join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
                 join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
                 join counting in myCount.AsQueryable() on myData.ItemId equals counting.ItemId
                 select new AverageSalesVm
                 {
                     ItemId = myData.ItemId,
                     ItemName = item.NameArab,
                     ItemNameEng = item.NameEng,
                     Quantity = myData.Quantity,
                     EstimateAverage = myData.EstimateAverage,
                     ActualAverage = myData.ActualAverage,
                     SectionId = item.SectionId,
                     SectionName = section.SectionName,
                     MainItemName = mainItem.MainItemName,
                     MainItemId = item.MainItemId,
                     SubItemName = subItem.SubItemName,
                     SubItemId = item.SubItemId,
                     SalesCount = counting.DocDateCount,
                     IsDeficient = item.IsDeficient,
                     IsFridge = item.IsFridge,
                     IsGifts = item.IsGifts,
                     IsNoStock = item.IsNoStock,
                     IsOnline = item.IsOnline,
                     IsPoints = item.IsPoints,
                     IsPos = item.IsPos,
                     IsPromoted = item.IsPromoted,
                     IsUnTradable = item.IsUnTradable,
                     IsUnderSelling = item.IsUnderSelling
                 });

            return finalData;
        }



        // تقرير حجم المبيعات والأرباح
        public IQueryable<SalesPositionVm> GetSalesPosition(SalesPositionVm position)
        {

            if (position.ReportType == 1)
            {
                return GetAllSalesPosition(position);
            }
            else if (position.ReportType == 2)
            {
                return GetAllItemsPosition(position);
            }
            else if (position.ReportType == 3)
            {
                return GetAllSectionsPosition(position);
            }
            else if (position.ReportType == 4)
            {
                return GetAllMainItemsPosition(position);
            }
            else if (position.ReportType == 5)
            {
                return GetAllSubItemsPosition(position);
            }
            else if (position.ReportType == 6)
            {
                return GetSalesClientsPosition(position);
            }
            return null;
        }



        // بتجيب اجماليات البيع للعملاء
        public IQueryable<SalesPositionVm> GetSalesClientsPosition(SalesPositionVm position)
        {

            var totalSales = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate).Sum(x => x.NetValue);
            var data = from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate)
                       join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals clientInvoiceDetail.ClientInvoiceHeaderId
                       join stockOutDetail in _stockOutDetailService.GetAll().AsQueryable() on clientInvoiceDetail.StockOutDetailId equals stockOutDetail.BaseId
                       join client in _clientService.GetAll().AsQueryable() on clientInvoiceHeader.ClientId equals client.BaseId
                       group new { clientInvoiceDetail, clientInvoiceHeader, client, stockOutDetail } by new { clientInvoiceHeader.ClientId, client.NameArab } into g
                       select new SalesPositionVm
                       {
                           ReportTypeName = "عملاء",
                           ReportName = g.Key.NameArab,
                           SalesCount = g.Count(),
                           NetValue = g.Sum(x => x.clientInvoiceDetail.NetValue),
                           Profit = g.Sum(x => x.clientInvoiceDetail.NetValue) - g.Sum(x => x.clientInvoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice),
                           SalesPercent = (100 * (g.Sum(x => x.clientInvoiceDetail.NetValue)) / totalSales)
                       };


            return data.AsQueryable();

        }


        // بتجيب اجماليات البيع للأصناف الفرعية
        public IQueryable<SalesPositionVm> GetAllMainItemsPosition(SalesPositionVm position)
        {

            var totalSales = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate).Sum(x => x.NetValue);
            var data = from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate)
                       join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals clientInvoiceDetail.ClientInvoiceHeaderId
                       join stockOutDetail in _stockOutDetailService.GetAll().AsQueryable() on clientInvoiceDetail.StockOutDetailId equals stockOutDetail.BaseId
                       join item in _itemService.GetAll().AsQueryable() on clientInvoiceDetail.ItemId equals item.BaseId
                       join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
                       group new { clientInvoiceDetail, clientInvoiceHeader, mainItem, stockOutDetail } by new { mainItem.MainItemName } into g
                       select new SalesPositionVm
                       {
                           ReportTypeName = "أصناف فرعية",
                           ReportName = g.Key.MainItemName,
                           SalesCount = g.Count(),
                           NetValue = g.Sum(x => x.clientInvoiceDetail.NetValue),
                           Profit = g.Sum(x => x.clientInvoiceDetail.NetValue) - g.Sum(x => x.clientInvoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice),
                           SalesPercent = (100 * (g.Sum(x => x.clientInvoiceDetail.NetValue)) / totalSales)
                       };


            return data.AsQueryable();

        }

        // بتجيب اجماليات البيع لمجموعات الاصناف
        public IQueryable<SalesPositionVm> GetAllSubItemsPosition(SalesPositionVm position)
        {

            var totalSales = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate).Sum(x => x.NetValue);
            var data = from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate)
                       join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals clientInvoiceDetail.ClientInvoiceHeaderId
                       join stockOutDetail in _stockOutDetailService.GetAll().AsQueryable() on clientInvoiceDetail.StockOutDetailId equals stockOutDetail.BaseId
                       join item in _itemService.GetAll().AsQueryable() on clientInvoiceDetail.ItemId equals item.BaseId
                       join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
                       group new { clientInvoiceDetail, clientInvoiceHeader, subItem, stockOutDetail } by new { subItem.SubItemName } into g
                       select new SalesPositionVm
                       {
                           ReportTypeName = "مجموعات الأصناف",
                           ReportName = g.Key.SubItemName,
                           SalesCount = g.Count(),
                           NetValue = g.Sum(x => x.clientInvoiceDetail.NetValue),
                           Profit = g.Sum(x => x.clientInvoiceDetail.NetValue) - g.Sum(x => x.clientInvoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice),
                           SalesPercent = (100 * (g.Sum(x => x.clientInvoiceDetail.NetValue)) / totalSales)
                       };


            return data.AsQueryable();

        }

        // بتجيب اجماليات البيع للإقسام الرئيسية
        public IQueryable<SalesPositionVm> GetAllSectionsPosition(SalesPositionVm position)
        {

            var totalSales = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate).Sum(x => x.NetValue);
            var data = from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate)
                       join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals clientInvoiceDetail.ClientInvoiceHeaderId
                       join stockOutDetail in _stockOutDetailService.GetAll().AsQueryable() on clientInvoiceDetail.StockOutDetailId equals stockOutDetail.BaseId
                       join item in _itemService.GetAll().AsQueryable() on clientInvoiceDetail.ItemId equals item.BaseId
                       join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
                       group new { clientInvoiceDetail, clientInvoiceHeader, section, stockOutDetail } by new { section.SectionName } into g
                       select new SalesPositionVm
                       {
                           ReportTypeName = "أقسام رئيسية",
                           ReportName = g.Key.SectionName,
                           SalesCount = g.Count(),
                           NetValue = g.Sum(x => x.clientInvoiceDetail.NetValue),
                           Profit = g.Sum(x => x.clientInvoiceDetail.NetValue) - g.Sum(x => x.clientInvoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice),
                           SalesPercent = (100 * (g.Sum(x => x.clientInvoiceDetail.NetValue)) / totalSales)
                       };


            return data.AsQueryable();

        }

        // بتجيب اجماليات البيع للإصناف
        public IQueryable<SalesPositionVm> GetAllItemsPosition(SalesPositionVm position)
        {

            var totalSales = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate).Sum(x => x.NetValue);

            var data = from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate)
                       join clientInvoiceDetail in _repository.GetAll().AsQueryable() on clientInvoiceHeader.BaseId equals clientInvoiceDetail.ClientInvoiceHeaderId
                       join stockOutDetail in _stockOutDetailService.GetAll().AsQueryable() on clientInvoiceDetail.StockOutDetailId equals stockOutDetail.BaseId
                       join item in _itemService.GetAll().AsQueryable() on clientInvoiceDetail.ItemId equals item.BaseId
                       group new { clientInvoiceDetail, clientInvoiceHeader, item, stockOutDetail } by new { clientInvoiceDetail.ItemId, item.NameArab } into g
                       select new SalesPositionVm
                       {
                           ReportTypeName = "أصناف",
                           ReportName = g.Key.NameArab,
                           SalesCount = g.Count(),
                           NetValue = g.Sum(x => x.clientInvoiceDetail.NetValue),
                           Profit = g.Sum(x => x.clientInvoiceDetail.NetValue) - g.Sum(x => x.clientInvoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice),
                           SalesPercent = (100 * (g.Sum(x => x.clientInvoiceDetail.NetValue)) / totalSales)
                       };


            return data.AsQueryable();

        }

        // بتجيب اجماليات البيع
        public IQueryable<SalesPositionVm> GetAllSalesPosition(SalesPositionVm position)
        {

            var list = new List<SalesPositionVm>();
            var totalNetValue = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate).Sum(x => x.NetValue);
            var salesCount = _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate).Select(x => x.BaseId).Count();
            var QtyItmCost = (from clientInvoiceHeader in _clientInvoiceHeaderService.GetAll().ToList().Where(x => x.DocDate >= position.FromDate && x.DocDate <= position.ToDate)
                              join clientInvoiceDetail in _repository.GetAll().ToList() on clientInvoiceHeader.BaseId equals clientInvoiceDetail.ClientInvoiceHeaderId
                              join stockOutDetail in _stockOutDetailService.GetAll().AsQueryable() on clientInvoiceDetail.StockOutDetailId equals stockOutDetail.BaseId
                              where clientInvoiceDetail.ItemId == stockOutDetail.ItemId
                              select new
                              {
                                  ItemCostQty = clientInvoiceDetail.Quantity * stockOutDetail.CostPrice
                              }).Sum(x => x.ItemCostQty).GetValueOrDefault();


            var model = new SalesPositionVm();
            model.ReportTypeName = "إجمالى";
            model.ReportName = "غير متوفر";
            model.SalesCount = salesCount;
            model.NetValue = totalNetValue;
            model.Profit = totalNetValue - QtyItmCost;
            model.SalesPercent = (100 * totalNetValue) / totalNetValue;

            list.Add(model);
            return list.AsQueryable();

        }

        public IQueryable<ClientDealingsDto> GetClientDealings(DateTime fromDate, DateTime toDate, int? clientId, int? clientSubCategoryId,
            int reportType, DateTime? fromDate2, DateTime? toDate2)
        {
            IQueryable<ClientDealingsDto> finalData;
            if (fromDate2 != null && toDate2 != null)
            {
                if (reportType == 1)
                {
                    var firstList =
                        from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
                        from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId && x.ClientCategoryId == 3)
                        where ((clientId == null || client.BaseId == clientId) && (clientSubCategoryId == null || client.ClientSubCategoryId == clientSubCategoryId))
                        group new { invoiceHeader, client } by new { PharmacyName = client.NameArab, invoiceHeader.ClientId, client.ClientSubCategoryId } into g
                        select new ClientDealingsDto
                        {
                            ClientName = g.Key.PharmacyName,
                            InvoiceValue = g.Sum(x => x.invoiceHeader.NetValue),
                            InvoiceCount = g.Count(),
                            ClientId = g.Key.ClientId,
                            ClientSubCategoryId = g.Key.ClientSubCategoryId
                        };

                    var secondList =
                        from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= fromDate2 && x.DocDate <= toDate2)
                        from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId && x.ClientCategoryId == 3)
                        where ((clientId == null || client.BaseId == clientId) && (clientSubCategoryId == null || client.ClientSubCategoryId == clientSubCategoryId))
                        group new { invoiceHeader, client } by new { PharmacyName = client.NameArab, invoiceHeader.ClientId, client.ClientSubCategoryId } into g
                        select new ClientDealingsDto
                        {
                            ClientName = g.Key.PharmacyName,
                            InvoiceValue = g.Sum(x => x.invoiceHeader.NetValue),
                            InvoiceCount = g.Count(),
                            ClientId = g.Key.ClientId,
                            ClientSubCategoryId = g.Key.ClientSubCategoryId
                        };


                    finalData = from first in firstList
                                from second in secondList.Where(x => x.ClientId == first.ClientId && x.ClientSubCategoryId == first.ClientSubCategoryId).DefaultIfEmpty()
                                select new ClientDealingsDto
                                {
                                    ClientName = first != null ? first.ClientName : second != null ? second.ClientName : "",
                                    AllInvoiceCountFirst = first != null ? first.InvoiceCount : 0,
                                    AllInvoiceValueFirst = first != null ? first.InvoiceValue : 0,
                                    AllInvoiceCountSecond = second != null ? second.InvoiceCount : 0,
                                    AllInvoiceValueSecond = second != null ? second.InvoiceValue : 0,
                                    ClientId = first != null ? first.ClientId : second != null ? second.ClientId : 0,
                                    ClientSubCategoryId = first != null ? first.ClientSubCategoryId : second != null ? second.ClientSubCategoryId : 0
                                };

                    //finalData = clientSubCategoryId != null ? finalData.AsQueryable().Where(x => x.ClientSubCategoryId == clientSubCategoryId).AsQueryable() : finalData;
                    //finalData = clientId != null ? finalData.AsQueryable().Where(x => x.ClientId == clientId).AsQueryable() : finalData;
                    return finalData;
                }
                else
                {
                    var firstList =
                    from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
                    from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId && x.ClientCategoryId == 3)
                    where ((clientId == null || client.BaseId == clientId) && (clientSubCategoryId == null || client.ClientSubCategoryId == clientSubCategoryId))
                    group new { invoiceHeader, client } by new { PharmacyName = client.NameArab, invoiceHeader.ClientId, client.ClientSubCategoryId, invoiceHeader.NetValue, InvoiceId = invoiceHeader.BaseId } into g
                    select new ClientDealingsDto
                    {
                        ClientName = g.Key.PharmacyName,
                        InvoiceValue = g.Key.NetValue,
                        InvoiceCount = g.Count(),
                        ClientId = g.Key.ClientId,
                        ClientSubCategoryId = g.Key.ClientSubCategoryId,
                        InvoiceId = g.Key.InvoiceId

                    };

                    var secondList =
                        from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= fromDate2 && x.DocDate <= toDate2)
                        from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId && x.ClientCategoryId == 3)
                        where ((clientId == null || client.BaseId == clientId) && (clientSubCategoryId == null || client.ClientSubCategoryId == clientSubCategoryId))
                        group new { invoiceHeader, client } by new { PharmacyName = client.NameArab, invoiceHeader.ClientId, client.ClientSubCategoryId, invoiceHeader.NetValue, InvoiceId = invoiceHeader.BaseId } into g
                        select new ClientDealingsDto
                        {
                            ClientName = g.Key.PharmacyName,
                            InvoiceValue = g.Key.NetValue,
                            InvoiceCount = g.Count(),
                            ClientId = g.Key.ClientId,
                            ClientSubCategoryId = g.Key.ClientSubCategoryId,
                            InvoiceId = g.Key.InvoiceId
                        };


                    finalData = (from first in firstList
                                 from second in secondList.Where(x => x.ClientId == first.ClientId && x.ClientSubCategoryId == first.ClientSubCategoryId && x.InvoiceId == first.InvoiceId).DefaultIfEmpty()
                                 select new ClientDealingsDto
                                 {
                                     ClientName = first != null ? first.ClientName : second != null ? second.ClientName : "",
                                     AllInvoiceCountFirst = first != null ? first.InvoiceCount : 0,
                                     AllInvoiceValueFirst = first != null ? first.InvoiceValue : 0,
                                     AllInvoiceCountSecond = second != null ? second.InvoiceCount : 0,
                                     AllInvoiceValueSecond = second != null ? second.InvoiceValue : 0,
                                     ClientId = first != null ? first.ClientId : second != null ? second.ClientId : 0,
                                     ClientSubCategoryId = first != null ? first.ClientSubCategoryId : second != null ? second.ClientSubCategoryId : 0
                                 });

                    //finalData = clientSubCategoryId != null ? finalData.AsQueryable().Where(x => x.ClientSubCategoryId == clientSubCategoryId).AsQueryable() : finalData;
                    //finalData = clientId != null ? finalData.AsQueryable().Where(x => x.ClientId == clientId).AsQueryable() : finalData;
                    return finalData;
                }
            }
            else
            {
                if (reportType == 1)
                {
                    finalData =
                        from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
                        from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId && x.ClientCategoryId == 3)
                        group new { invoiceHeader, client } by new { PharmacyName = client.NameArab, invoiceHeader.ClientId, client.ClientSubCategoryId } into g
                        select new ClientDealingsDto
                        {
                            ClientName = g.Key.PharmacyName,
                            InvoiceValue = g.Sum(x => x.invoiceHeader.NetValue),
                            InvoiceCount = g.Count(),
                            ClientId = g.Key.ClientId,
                            ClientSubCategoryId = g.Key.ClientSubCategoryId
                        };
                }
                else
                {
                    finalData =
                        from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= fromDate && x.DocDate <= toDate)
                        from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId && x.ClientCategoryId == 3)
                        select new ClientDealingsDto
                        {
                            ClientName = client.NameArab,
                            InvoiceValue = invoiceHeader.NetValue,
                            DocDate = invoiceHeader.DocDate,
                            ClientId = invoiceHeader.ClientId,
                            ClientSubCategoryId = client.ClientSubCategoryId
                        };
                }
            }


            finalData = clientSubCategoryId != null ? finalData.Where(x => x.ClientSubCategoryId == clientSubCategoryId) : finalData;
            finalData = clientId != null ? finalData.Where(x => x.ClientId == clientId) : finalData;
            return finalData;
        }

        public IQueryable<ProductivityDto> GetProductivity(DateTime fromDate, DateTime toDate, int? clientCategoryId, int reportType, int? clientSubCategoryId, int? districtId)
        {
            IQueryable<ProductivityDto> data;
            var companySum = _clientInvoiceHeaderService.GetAll().AsQueryable().Sum(x => x.NetValue);

            if (reportType == 1) //1= Delegates
            {
                //var pharmacies =
                //    (from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x =>
                //            x.DocDate >= fromDate && x.DocDate <= toDate && x.ClientId != null).ToList()
                //     from client in _clientService.GetAll().AsQueryable()
                //         .Where(x => x.BaseId == invoiceHeader.ClientId && x.EmployeeId != null).ToList()
                //     group new { client } by new { client.EmployeeId, client.BaseId }
                //        into g
                //     select new
                //     {
                //         EmployeeId = g.Key.EmployeeId,
                //         ClientId = g.Key.BaseId
                //     }).ToList().Distinct().ToList();

                var pharmacies =
                    from client in _clientService.GetAll().AsQueryable()
                    group new { client } by new { client.EmployeeId }
                    into g
                    select new
                    {
                        EmployeeId = g.Key.EmployeeId,
                        Count = g.Count()
                    };


                data =
                   (from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x =>
                       x.DocDate >= fromDate && x.DocDate <= toDate && x.ClientId != null).ToList()
                    from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId && x.EmployeeId != null).ToList()
                    from employee in _clientService.GetAllEmployeeIdName().Where(x => x.BaseId == client.EmployeeId).ToList()
                    from pharmacy in pharmacies.AsQueryable().Where(x => x.EmployeeId == client.EmployeeId)
                    where ((clientCategoryId == null || client.ClientCategoryId == clientCategoryId) && (clientSubCategoryId == null || client.ClientSubCategoryId == clientSubCategoryId))
                    group new { invoiceHeader, client, employee, pharmacy } by new { client.EmployeeId, client.ClientCategoryId, employee.NameArab, pharmacy.Count }
                   into g
                    select new ProductivityDto
                    {
                        Id = g.Key.EmployeeId.GetValueOrDefault(),
                        Name = g.Key.NameArab,
                        ClientCategoryId = g.Key.ClientCategoryId,
                        InvoicesCount = g.Count(),
                        SalesValue = g.Sum(x => x.invoiceHeader.NetValue),
                        PharmaciesCount = g.Key.Count,
                        CompanySalesValue = companySum,
                        SalesPercent = (g.Sum(x => x.invoiceHeader.NetValue) / companySum) * 100
                    }).AsQueryable();
            }
            else //2= Districts
            {
                //var pharmacies =
                //   (from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x =>
                //           x.DocDate >= fromDate && x.DocDate <= toDate && x.ClientId != null)
                //    from client in _clientService.GetAll().AsQueryable()
                //         .Where(x => x.BaseId == invoiceHeader.ClientId && x.EmployeeId != null)
                //    group new { client } by new { client.DistrictId, client.BaseId }
                //       into g
                //    select new
                //    {
                //        DistrictId = g.Key.DistrictId,
                //        //ClientId = g.Key.BaseId,
                //        Count = g.Count()
                //    })/*.Distinct()*/;


                var pharmacies =
                    from client in _clientService.GetAll().AsQueryable()
                    group new { client } by new { client.DistrictId }
                    into g
                    select new
                    {
                        DistrictId = g.Key.DistrictId,
                        Count = g.Count()
                    };


                data =
                   (from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x =>
                       x.DocDate >= fromDate && x.DocDate <= toDate && x.ClientId != null)
                    from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId)
                    from district in _districtService.GetAll().AsQueryable().Where(x => x.BaseId == client.DistrictId)
                    from pharmacy in pharmacies.AsQueryable().Where(x => x.DistrictId == district.BaseId)
                    where /*((clientCategoryId == null || client.ClientCategoryId == clientCategoryId) &&*/ (districtId == null || client.DistrictId == districtId)/*)*/
                    group new { invoiceHeader, client, district, pharmacy } by new { client.DistrictId, district.Name_Arab/*, client.ClientCategoryId */ , pharmacy.Count }
                   into g
                    select new ProductivityDto
                    {
                        Id = g.Key.DistrictId,
                        Name = g.Key.Name_Arab,
                        //ClientCategoryId = g.Key.ClientCategoryId,
                        InvoicesCount = g.Count(),
                        SalesValue = g.Sum(x => x.invoiceHeader.NetValue),
                        PharmaciesCount = g.Key.Count,
                        CompanySalesValue = companySum,
                        SalesPercent = (g.Sum(x => x.invoiceHeader.NetValue) / companySum) * 100
                    });

            }

            return data;
        }


        /// <summary>
        /// تقرير الربحية
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public IQueryable<ProfitabilityReportDto> GetProfitabilityData(DateTime fromDate, DateTime toDate)
        {
            var invoicesData = from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable()
                               from invoiceDetail in _repository.GetAll().AsQueryable().Where(x => x.ClientInvoiceHeaderId == invoiceHeader.BaseId)
                               from stockOutDetail in _stockOutDetailService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceDetail.StockOutDetailId && x.ItemId == invoiceDetail.ItemId)
                               from client in _clientService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.ClientId)
                               from branch in _branchService.GetAll().AsQueryable().Where(x => x.BaseId == invoiceHeader.BranchId)
                               from branchClass in _branchClassificationService.GetAll().AsQueryable().Where(x => x.BaseId == branch.BranchClassificationId)
                               from stockOutReturnDetail in _stockOutReturnDetailService.GetAll().AsQueryable().Where(x => x.StockOutHeaderId == stockOutDetail.StockOutHeaderId && x.ItemId == stockOutDetail.ItemId).DefaultIfEmpty()
                               where invoiceHeader.DocDate >= fromDate && invoiceHeader.DocDate <= toDate
                               group new { invoiceHeader, invoiceDetail, stockOutDetail, client, branch, branchClass, stockOutReturnDetail } by new { InvoiceId = invoiceHeader.ReceiptId, AccountId = client.BaseId, AccoutnName = client.NameArab, BranchClassification = branchClass.BaseId, InvoiceDate = invoiceHeader.DocDate.Date, IsInvBonus = invoiceHeader.InvIsBouns, InvoiceWriter = invoiceHeader.UserDesc, BranchId = invoiceHeader.BranchId } into g
                               select new ProfitabilityReportDto
                               {
                                   InvoiceTypeName = g.Key.IsInvBonus == true ? "عروض" : g.Key.BranchClassification == 2 ? "أمانات" : "عادى",
                                   AccountId = g.Key.AccountId,
                                   AccountName = g.Key.AccoutnName,
                                   InvoiceDate = g.Key.InvoiceDate,
                                   InvoiceNumber = g.Key.InvoiceId,
                                   InvoiceTotalValue = g.Sum(x => x.invoiceDetail.TotalPrice),
                                   InvoiceTotalCost = g.Sum(x => x.invoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice),
                                   InvoiceProfit = g.Sum(x => x.invoiceDetail.TotalPrice) - (g.Sum(x => x.invoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice)),
                                   ReturnInvoiceTotalValue = g.Sum(x => x.stockOutReturnDetail.TotalPrice),
                                   ReturnInvoiceTotalCost = g.Sum(x => x.stockOutReturnDetail.Quantity.GetValueOrDefault() * x.stockOutReturnDetail.CostPrice),
                                   ReturnInvoiceTotalProfit = g.Sum(x => x.stockOutReturnDetail.TotalPrice) - (g.Sum(x => x.stockOutReturnDetail.Quantity.GetValueOrDefault() * x.stockOutReturnDetail.CostPrice)),
                                   NetProfit = g.Sum(x => x.stockOutReturnDetail.TotalPrice) - (g.Sum(x => x.stockOutReturnDetail.Quantity * x.stockOutReturnDetail.CostPrice)) == null ? g.Sum(x => x.invoiceDetail.TotalPrice) - (g.Sum(x => x.invoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice))
                                   : ((g.Sum(x => x.invoiceDetail.TotalPrice) - (g.Sum(x => x.invoiceDetail.Quantity.GetValueOrDefault() * x.stockOutDetail.CostPrice))) - (g.Sum(x => x.stockOutReturnDetail.TotalPrice) - (g.Sum(x => x.stockOutReturnDetail.Quantity.GetValueOrDefault() * x.stockOutReturnDetail.CostPrice)))),
                                   BranchClassficationId = g.Key.BranchClassification,
                                   InvoiceWriter = g.Key.InvoiceWriter,
                                   BranchId = g.Key.BranchId,
                                   InvoiceTypeId = g.Key.IsInvBonus == true ? 3 : g.Key.BranchClassification == 2 ? 2 : 1

                               };

            return invoicesData;

        }

        public IQueryable<StagnantItemsReportVm> GetStagnantItems(DateTime FromDate, DateTime ToDate)
        {
            // Active Items in this Current Range of Date
            var activeItems = (from invoiceDetail in _repository.GetAll().AsQueryable()
                              join invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate >= FromDate && x.DocDate <= ToDate) on invoiceDetail.ClientInvoiceHeaderId equals invoiceHeader.BaseId
                               join branch in _branchService.GetAll().AsQueryable() on invoiceHeader.BranchId equals branch.BaseId
                               select invoiceDetail.ItemId).Distinct();

            // Items Last Trans
            var lastActiveItems = (from invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable().Where(x => x.DocDate < FromDate)
                                   join invoiceDetail in _repository.GetAll().AsQueryable().Where(x => !activeItems.Contains(x.ItemId)) on invoiceHeader.BaseId equals invoiceDetail.ClientInvoiceHeaderId
                                   join branch in _branchService.GetAll().AsQueryable() on invoiceHeader.BranchId equals branch.BaseId where invoiceDetail.ActionDate == (from invDetail in _repository.GetAll().AsQueryable()
                                                                                                                                                                          where invDetail.ItemId == invoiceDetail.ItemId
                                                                                                                                                                          select new
                                                                                                                                                                          { invDetail.ActionDate }).Max(p => p.ActionDate)
                                   select new StagnanetItemVm
                                   {
                                       ItemId = invoiceDetail.ItemId,
                                       LastTransDate = invoiceHeader.DocDate,
                                       LastBranchId = branch.BaseId,
                                       LastBranchName = branch.Name_Arab,
                                       TransActionDate = invoiceHeader.ActionDate
                                   });


            var data = from item in _itemService.GetAll().AsQueryable().Where(x => !activeItems.Contains(x.BaseId))
                        join mainItem in _mainItemService.GetAll().AsQueryable() on item.MainItemId equals mainItem.BaseId
                        join section in _sectionService.GetAll().AsQueryable() on item.SectionId equals section.BaseId
                        join subItem in _subItemService.GetAll().AsQueryable() on item.SubItemId equals subItem.BaseId
                        join vendor in _vendorService.GetAll().AsQueryable() on item.VendorId equals vendor.BaseId
                        join invoice in lastActiveItems on item.BaseId equals invoice.ItemId into result
                        from res in result.DefaultIfEmpty()
                        select new StagnantItemsReportVm
                        {
                            ItemId = item.BaseId,
                            ItemName = item.NameArab,
                            ItemNameEng = item.NameEng,
                            MainItemId = item.MainItemId,
                            MainItemName = mainItem.MainItemName,
                            SubItemId = subItem.BaseId,
                            SubItemName = subItem.SubItemName,
                            SectionId = section.BaseId,
                            SectionName = section.SectionName,
                            VendorId = vendor.BaseId,
                            VendorName = vendor.NameArab,
                            LastItemTransactionDate = res == null ? (DateTime?)null : res.LastTransDate,
                            BranchId = res == null ? (int?)null : res.LastBranchId,
                            BranchName = res == null ? null : res.LastBranchName
                        };
            return data;
        }
    }
}
