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
    public class SupplierClaimDetailService : BaseService<SupplierClaimDetail>, ISupplierClaimDetailService
    {
        private readonly ISupplierInvoiceHeaderService _supplierInvoiceHeaderService;
        private readonly ISupplierInvoiceDetailService _supplierInvoiceDetailService;
        private readonly IPurchaseOrderReturnHeaderService _purchaseOrderReturnHeaderService;
        private readonly IPurchaseOrderReturnDetailService _purchaseOrderReturnDetailService;
        private readonly IPurchaseOrderHeaderService _purchaseOrderHeaderService;
        private readonly IRequestService _requestService;
        private readonly IStockInReturnHeaderService _stockInReturnHeaderService;
        private readonly IStockInReturnDetailService _stockInReturnDetailService;
        private readonly IBranchService _branchService;


        public SupplierClaimDetailService(IRepository<SupplierClaimDetail> repository, ISupplierInvoiceHeaderService supplierInvoiceHeaderService, ISupplierInvoiceDetailService supplierInvoiceDetailService, IPurchaseOrderReturnHeaderService purchaseOrderReturnHeaderService, IPurchaseOrderReturnDetailService purchaseOrderReturnDetailService, IPurchaseOrderHeaderService purchaseOrderHeaderService, IRequestService requestService, IStockInReturnHeaderService stockInReturnHeaderService, IStockInReturnDetailService stockInReturnDetailService , IBranchService branchService) : base(repository)
        {

            _supplierInvoiceHeaderService = supplierInvoiceHeaderService;
            _supplierInvoiceDetailService = supplierInvoiceDetailService;
            _purchaseOrderReturnHeaderService = purchaseOrderReturnHeaderService;
            _purchaseOrderReturnDetailService = purchaseOrderReturnDetailService;
            _purchaseOrderHeaderService = purchaseOrderHeaderService;
            _requestService = requestService;


            _stockInReturnHeaderService = stockInReturnHeaderService;
            _stockInReturnDetailService = stockInReturnDetailService;
            _branchService = branchService;
        }

        public List<ClaimReturnInvoiceVm> GetReturnAndInvoiceForClaim(int purchaseOrderId, int supplierId)
        {
            if (purchaseOrderId == 0)
            {
                var invoiceJoin = from purchaseOrder in _purchaseOrderHeaderService.GetAll().AsQueryable()
                                  join invoiceHeader in _supplierInvoiceHeaderService.GetAll().AsQueryable() on purchaseOrder.BaseId equals invoiceHeader.PurchaseOrderId
                                  join invoiceDetail in _supplierInvoiceDetailService.GetAll().AsQueryable() on invoiceHeader.BaseId equals invoiceDetail.InvoiceHeaderId
                                  join branch in _branchService.GetAll().AsQueryable() on invoiceHeader.BranchId equals branch.BaseId
                                  where purchaseOrder.SupplierId == supplierId && invoiceHeader.Claimed == false && branch.BranchClassificationId != 2
                                  group new { purchaseOrder, invoiceHeader, invoiceDetail } by new { PurchaseOrderId = purchaseOrder.BaseId, invoiceHeader.Remarks, invoiceHeader.Reference, DocId = invoiceHeader.BaseId, PoReceiptId = purchaseOrder.ReceiptId, DocReceiptId =  invoiceHeader.ReceiptId } into myGroup
                                  select new ClaimReturnInvoiceVm
                                  {
                                      DocReceiptId = myGroup.Key.DocReceiptId,
                                      Remarks = myGroup.Key.Remarks,
                                      Reference = myGroup.Key.Reference,
                                      PurchaseOrderId = myGroup.Key.PurchaseOrderId,
                                      DocId = myGroup.Key.DocId,
                                      DocName = "فاتورة مورد",
                                      DocType = 1,
                                      TotalValue = ((Decimal?)myGroup.Sum(x => x.invoiceDetail.NetValue) ?? (Decimal?)0.0),
                                      ItemCount = myGroup.Count(),
                                      PoReceiptId = myGroup.Key.PoReceiptId
                                  };


                //var myInvoiceJoin = invoiceJoin.ToList().Where(x => invoiceIds.All(s => s.DocId != x.DocId)).ToList();

                var returnJoin = from purchaseOrder in _purchaseOrderHeaderService.GetAll().AsQueryable()
                                 join returnHeader in _purchaseOrderReturnHeaderService.GetAll().AsQueryable() on purchaseOrder.BaseId equals returnHeader.PurchaseOrderId
                                 join returnDetail in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on returnHeader.BaseId equals returnDetail.PoReturnId
                                 join branch in _branchService.GetAll().AsQueryable() on returnHeader.BranchId equals branch.BaseId
                                 where purchaseOrder.SupplierId == supplierId && returnHeader.Claimed == false && branch.BranchClassificationId != 2
                                 group new { purchaseOrder, returnHeader, returnDetail } by new { PurchaseOrderId = purchaseOrder.BaseId, returnHeader.Remarks, returnHeader.Reference, DocId = returnHeader.BaseId, PoReceiptId = purchaseOrder.ReceiptId } into myGroup
                                 select new ClaimReturnInvoiceVm
                                 {
                                     DocReceiptId = 0,
                                     Remarks = myGroup.Key.Remarks,
                                     Reference = myGroup.Key.Reference,
                                     PurchaseOrderId = myGroup.Key.PurchaseOrderId,
                                     DocId = myGroup.Key.DocId,
                                     DocName = "كمية لم يتم استلامها",
                                     DocType = 2,
                                     TotalValue = ((Decimal?)myGroup.Sum(x => x.returnDetail.NetValue) ?? (Decimal?)0.0),
                                     ItemCount = myGroup.Count(),
                                     PoReceiptId = myGroup.Key.PoReceiptId
                                 };

                var returnStockInJoin =
                    from stockInReturnHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                    join stockInReturnDetail in _stockInReturnDetailService.GetAll().AsQueryable() on stockInReturnHeader.BaseId equals stockInReturnDetail.StockInReturnHeaderId
                    join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on stockInReturnDetail.PurchaseOrderHeaderId equals po.BaseId
                    join branch in _branchService.GetAll().AsQueryable() on stockInReturnHeader.BranchId equals branch.BaseId
                    where stockInReturnHeader.SupplierId == supplierId && stockInReturnHeader.Claimed == false && branch.BranchClassificationId != 2
                    //where stockInReturnDetail.StockInHeaderId == stockInReturnHeader.BaseId
                    group new { stockInReturnHeader, stockInReturnDetail } by new { PurchaseOrderId = stockInReturnDetail.PurchaseOrderHeaderId, stockInReturnHeader.Remarks, stockInReturnHeader.Reference, DocId = stockInReturnHeader.BaseId, PoReceiptId = po.ReceiptId, DocReceiptId = stockInReturnHeader.ReceiptId } into myGroup
                    select new ClaimReturnInvoiceVm
                    {
                        DocReceiptId = myGroup.Key.DocReceiptId,
                        Remarks = myGroup.Key.Remarks,
                        Reference = myGroup.Key.Reference,
                        PurchaseOrderId = myGroup.Key.PurchaseOrderId.GetValueOrDefault(),
                        DocId = myGroup.Key.DocId,
                        DocName = "مرتجع",
                        DocType = 3,
                        TotalValue = ((Decimal?)myGroup.Sum(x => x.stockInReturnDetail.NetValue) ?? (Decimal?)0.0),
                        ItemCount = myGroup.Count(),
                        PoReceiptId = myGroup.Key.PoReceiptId
                    };
                //var myReturnJoin = returnJoin.ToList().Where(x => returnIds.All(s => s.DocId != x.DocId)).ToList();


                var myUnion = invoiceJoin.ToList().Union(returnJoin.ToList()).Union(returnStockInJoin.ToList()).ToList();

                return myUnion;
            }
            else
            {
                var invoiceJoin = from purchaseOrder in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == purchaseOrderId)
                                  join invoiceHeader in _supplierInvoiceHeaderService.GetAll().AsQueryable() on purchaseOrder.BaseId equals invoiceHeader.PurchaseOrderId
                                  join invoiceDetail in _supplierInvoiceDetailService.GetAll().AsQueryable() on invoiceHeader.BaseId equals invoiceDetail.InvoiceHeaderId
                                  join branch in _branchService.GetAll().AsQueryable() on invoiceHeader.BranchId equals branch.BaseId
                                  where invoiceHeader.Claimed == false && branch.BranchClassificationId != 2
                                  group new { purchaseOrder, invoiceHeader, invoiceDetail } by new { PurchaseOrderId = purchaseOrder.BaseId, invoiceHeader.Remarks, invoiceHeader.Reference, DocId = invoiceHeader.BaseId, PoReceiptId = purchaseOrder.ReceiptId, DocReceiptId = invoiceHeader.ReceiptId } into myGroup
                                  select new ClaimReturnInvoiceVm
                                  {
                                      DocReceiptId = myGroup.Key.DocReceiptId,
                                      Remarks = myGroup.Key.Remarks,
                                      Reference = myGroup.Key.Reference,
                                      PurchaseOrderId = myGroup.Key.PurchaseOrderId,
                                      DocId = myGroup.Key.DocId,
                                      DocName = "فاتورة مورد",
                                      DocType = 1,
                                      TotalValue = ((Decimal?)myGroup.Sum(x => x.invoiceDetail.NetValue) ?? (Decimal?)0.0),
                                      ItemCount = myGroup.Count(),
                                      PoReceiptId = myGroup.Key.PoReceiptId
                                  };

                //var myInvoiceJoin = invoiceJoin.ToList().Where(x => invoiceIds.All(s => s.DocId != x.DocId)).ToList();


                var returnJoin = from purchaseOrder in _purchaseOrderHeaderService.GetAll().AsQueryable().Where(x => x.BaseId == purchaseOrderId)
                                 join returnHeader in _purchaseOrderReturnHeaderService.GetAll().AsQueryable() on new { BaseId = purchaseOrder.BaseId }
                                        equals new { BaseId = returnHeader.PurchaseOrderId }
                                 join returnDetail in _purchaseOrderReturnDetailService.GetAll().AsQueryable() on new { BaseId = returnHeader.BaseId }
                                        equals new { BaseId = returnDetail.PoReturnId }
                                 join branch in _branchService.GetAll().AsQueryable() on returnHeader.BranchId equals branch.BaseId
                                 where purchaseOrder.SupplierId == supplierId && returnHeader.Claimed == false && branch.BranchClassificationId != 2
                                 group new { purchaseOrder, returnHeader, returnDetail } by new { PurchaseOrderId = purchaseOrder.BaseId, returnHeader.Remarks, returnHeader.Reference, DocId = returnHeader.BaseId, PoReceiptId = purchaseOrder.ReceiptId } into myGroup
                                 select new ClaimReturnInvoiceVm
                                 {
                                     DocReceiptId = 0,
                                     Remarks = myGroup.Key.Remarks,
                                     Reference = myGroup.Key.Reference,
                                     PurchaseOrderId = myGroup.Key.PurchaseOrderId,
                                     DocId = myGroup.Key.DocId,
                                     DocName = "كمية لم يتم استلامها",
                                     DocType = 2,
                                     TotalValue = ((Decimal?)myGroup.Sum(x => x.returnDetail.NetValue) ?? (Decimal?)0.0),
                                     ItemCount = myGroup.Count(),
                                     PoReceiptId = myGroup.Key.PoReceiptId
                                 };

                //var myReturnJoin = returnJoin.ToList().Where(x => returnIds.All(s => s.DocId != x.DocId)).ToList();


                var returnStockInJoin = from stockInReturnHeader in _stockInReturnHeaderService.GetAll().AsQueryable()
                                        join stockInReturnDetail in _stockInReturnDetailService.GetAll().AsQueryable() on stockInReturnHeader.BaseId equals stockInReturnDetail.StockInReturnHeaderId
                                        join branch in _branchService.GetAll().AsQueryable() on stockInReturnHeader.BranchId equals branch.BaseId
                                        where stockInReturnDetail.PurchaseOrderHeaderId == purchaseOrderId && stockInReturnHeader.SupplierId == supplierId && stockInReturnHeader.Claimed == false && branch.BranchClassificationId != 2
                                        join po in _purchaseOrderHeaderService.GetAll().AsQueryable() on stockInReturnDetail.PurchaseOrderHeaderId equals po.BaseId
                                        group new { stockInReturnHeader, stockInReturnDetail } by new { PurchaseOrderId = stockInReturnDetail.PurchaseOrderHeaderId, stockInReturnHeader.Remarks, stockInReturnHeader.Reference, DocId = stockInReturnHeader.BaseId, PoReceiptId = po.ReceiptId, DocReceiptId = stockInReturnHeader.ReceiptId } into myGroup
                                        select new ClaimReturnInvoiceVm
                                        {
                                            DocReceiptId = myGroup.Key.DocReceiptId,
                                            Remarks = myGroup.Key.Remarks,
                                            Reference = myGroup.Key.Reference,
                                            PurchaseOrderId = myGroup.Key.PurchaseOrderId.GetValueOrDefault(),
                                            DocId = myGroup.Key.DocId,
                                            DocName = "مرتجع",
                                            DocType = 3,
                                            TotalValue = ((Decimal?)myGroup.Sum(x => x.stockInReturnDetail.NetValue) ?? (Decimal?)0.0),
                                            ItemCount = myGroup.Count(),
                                            PoReceiptId = myGroup.Key.PoReceiptId
                                        };
                var myUnion = invoiceJoin.ToList().Union(returnJoin.ToList()).Union(returnStockInJoin.ToList()).ToList();
                return myUnion;
            }
        }

        public List<SupplierClaimDetail> GetRequestDetail(int id)
        {
            var data = _requestService.Request_GetRequest(id, 10).ToCollection<SupplierClaimDetail>().ToList();
            var detail = data.Select(x => new SupplierClaimDetail()
            {
                ContentTypeId = x.ContentTypeId,
                DocId = x.DocId,
                PurchaseOrderId = x.PurchaseOrderId,
                SupplierClaimDocType = x.SupplierClaimDocType,
                SupplierClaimId = x.SupplierClaimId,
                SupplierClaimDocTypeId = x.SupplierClaimDocTypeId,
                Serial = x.Serial,
                ContentValue = x.ContentValue,
                ItemsCount = x.ItemsCount,
                ItemsValue = x.ItemsValue,
            }).ToList();
            return detail;
        }



    }
}
