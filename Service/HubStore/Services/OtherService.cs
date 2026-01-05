using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;  
using Newtonsoft.Json;
using PowerfulExtensions.Linq;

namespace Service.HubStore.Services
{
    public class OtherService : IOtherService
    {
        private readonly ISupplierService _supplierService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly ISupplierInvoiceHeaderService _supplierInvoiceHeaderService;
        private readonly ISupplierClaimHeaderService _supplierClaimHeaderService;
        private readonly ISupplierClaimDetailService _supplierClaimDetailService;
        private readonly IRequestService _requestService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;

        public OtherService(ISupplierService supplierService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IStockInHeaderService stockInHeaderService, IStockInDetailService stockInDetailService, ISupplierInvoiceHeaderService supplierInvoiceHeaderService, ISupplierClaimHeaderService supplierClaimHeaderService, ISupplierClaimDetailService supplierClaimDetailService, IRequestService requestService, IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService)
        {
            _supplierService = supplierService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _stockInHeaderService = stockInHeaderService;
            _stockInDetailService = stockInDetailService;
            _supplierInvoiceHeaderService = supplierInvoiceHeaderService;
            _supplierClaimHeaderService = supplierClaimHeaderService;
            _supplierClaimDetailService = supplierClaimDetailService;
            _requestService = requestService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
        }
        public decimal? GetSupplierTarget(int supplierId)
        {
            var data = from PurchaseOrderHeaders in
                     (from PurchaseOrderHeaders in _purchaseOrderHeaderService.GetAll().AsQueryable()
                      join stockInData in (
                         (from stockinheaders in _stockInHeaderService.GetAll().AsQueryable()
                          join stockindetails in _stockInDetailService.GetAll().AsQueryable() on new
                          { StockInId = stockinheaders.BaseId } equals new
                          { StockInId = stockindetails.StockInId }
                          select new
                          {
                              stockindetails,
                              stockinheaders.PurchaseOrderId,
                              stockinheaders.DocDate
                          })) on new { BaseId = PurchaseOrderHeaders.BaseId } equals new
                          { BaseId = (int)stockInData.PurchaseOrderId }
                      join SupplierInvoiceHeaders in _supplierInvoiceHeaderService.GetAll().AsQueryable() on new
                      { PurchaseOrderId = (int?) PurchaseOrderHeaders.BaseId } equals new
                      { PurchaseOrderId = SupplierInvoiceHeaders.PurchaseOrderId }
                      where
                         stockInData.DocDate > (
                             (from SupplierClaimHeaders in _supplierClaimHeaderService.GetAll().AsQueryable()
                              join SupplierClaimDetails in _supplierClaimDetailService.GetAll().AsQueryable() on
                                  new { BaseId = SupplierClaimHeaders.BaseId } equals new
                                  { BaseId = SupplierClaimDetails.SupplierClaimId }
                              where
                                  SupplierClaimHeaders.SupplierId == supplierId
                              select new
                              {
                                  SupplierClaimHeaders.DocDate
                              }).Max(p => p.DocDate)) || !

                             (from SupplierClaimHeaders in _supplierClaimHeaderService.GetAll().AsQueryable()
                              join SupplierClaimDetails in _supplierClaimDetailService.GetAll().AsQueryable() on
                                 SupplierClaimHeaders.BaseId equals SupplierClaimDetails.SupplierClaimId

                              where
                                     SupplierClaimHeaders.SupplierId == supplierId
                              select new
                              {
                                  SupplierClaimDetails.PurchaseOrderId
                              }).Any(x => x.PurchaseOrderId == stockInData.PurchaseOrderId)

                         &&
                         PurchaseOrderHeaders.SupplierId == supplierId
                      select new
                      {
                          Column1 = (stockInData.stockindetails.QuantityReceived * stockInData.stockindetails.Price),
                          Dummy = "x"
                      })
                       group PurchaseOrderHeaders by new { PurchaseOrderHeaders.Dummy }
                 into g
                       select new
                       {
                           Column1 = g.Sum(p => p.Column1)
                       };

            return data.Select(x => x.Column1).FirstOrDefault();
        }



        public IQueryable<PurchaseOrderHeaderDto> GetPurchaseOrderDetailWithoutAnyCommit()
        {
            var stockInRequests = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 6 && x.Status == 8 && x.RequestDefId == 3).Select(x => x.RequestContent).ToList();

            var stockInRequestLis = new List<StockInHeader>();

            foreach (var request in stockInRequests)
            {
                var sockInRequest = JsonConvert.DeserializeObject<StockInHeader>(request);
                stockInRequestLis.Add(sockInRequest);
            }



            var poReturnRequests = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 10 && x.Status == 10 && x.RequestDefId == 7).Select(x => x.RequestContent).ToList();

            var poReturnRequestLis = new List<PurchaseOrderReturnHeader>();

            foreach (var request in poReturnRequests)
            {
                var poReturnRequest = JsonConvert.DeserializeObject<PurchaseOrderReturnHeader>(request);
                poReturnRequestLis.Add(poReturnRequest);
            }

            var poIdFromStockInReq = stockInRequestLis.Where(x => x.PurchaseOrderId > 0).Select(x => x.PurchaseOrderId.GetValueOrDefault()).Distinct().ToList();
            var poIdFromPoReturnReq = poReturnRequestLis.Select(x => x.PurchaseOrderId).Distinct().ToList();

            var poIdFromStockIn = _stockInHeaderService.GetAll().AsQueryable().Where(x => x.PurchaseOrderId > 0).Select(x => x.PurchaseOrderId.GetValueOrDefault()).Distinct().ToList();
            var poIdFromPoReturn = _purchaseOrderReturnHeaderService.GetAll().AsQueryable().Select(x => x.PurchaseOrderId).Distinct().ToList();

            var poIdList = poIdFromStockInReq.Union(poIdFromPoReturnReq).Union(poIdFromStockIn).Union(poIdFromPoReturn).Distinct().ToList();


            var data = _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => poIdList.All(s => x.BaseId != s)).Select(x => new PurchaseOrderHeaderDto()
            {
                BaseId = x.BaseId,
                BranchId = x.BranchId,
                BranchName = x.Branch.Name_Arab,
                BranchStockId = x.BranchStockId,
                DocDate = x.DocDate,
                SupplierId = x.SupplierId,
                EntryDate = x.EntryDate,
                VatValue = x.VatValue,
                SupplierName = x.Supplier.Name_Arab,
                InvoiceId = x.InvoiceId,
                TotalValue = x.TotalValue,
                RemarksEng = x.RemarksEng,
                VatPercent = x.VatPercent,
                RemarksArab = x.RemarksArab,
                StatusId = x.StatusId,
                NetValue = x.NetValue,
                ShipmentTypeId = x.ShipmentTypeId,
                StatusName = x.Status.NameArab,
                BranchStockName = x.BranchStock.NameArab,
                Closed = x.Closed,
                CreditPayment = x.CreditPayment,
                DeliveryDate = x.DeliveryDate,
                DueDate = x.DueDate,
                Reference = x.Reference,
                PaymentPeriodDays = x.PaymentPeriodDays,
                ShipmentTypeName = x.ShipmentType.NameArab,
                ReceiptId = x.ReceiptId,
                ReceiptTypeId = x.ReceiptTypeId,
                TotalAddedDiscount = x.TotalAddedDiscount,
                TotalDiscount = x.TotalDiscount,
                TotalPrice = x.TotalPrice
            }).AsQueryable();

            return data;
        }
    }
}
