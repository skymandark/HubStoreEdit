using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISupplierInvoiceDetailService : IBaseService<SupplierInvoiceDetail>
    {
        List<PoDetailInvoice> GetPoDetailForInvoice(int purchaseOrderId, string userId);
        List<PoDetailInvoice> GetPoDetailForEditInvoice(int purchaseOrderId, int requestId, string userId);
        List<SupplierInvoiceDetailDto> GetRequestDetails(int id, string userId, int? purchaseOrderId);
        List<SupplierInvoiceDetailDto> ReadInvoiceDetail(int id);
        bool IsSupplierInvoiceCompleted(int purchaseOrderId);

        List<StockInPoReturn> GetStockInPoReturn(int purchaseOrderId);
        List<SupplierInvoiceDetailDto> GetStockInPoReturnDetail(int transactionTypeId, int transactionId, string userId, int purchaseOrderId);

        IQueryable<SupplierInvoiceDetailDto> GetSupplierInvoiceDetails(int SupplierInvoiceId);

        IQueryable<PurchasesInvoicedReportDto> GetPurchasesInvoiced(DateTime fromDate, DateTime toDate, int? branchId);

    }
}
