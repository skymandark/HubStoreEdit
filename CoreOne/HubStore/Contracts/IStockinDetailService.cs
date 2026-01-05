using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using System.Linq;

namespace CoreOne.HubStore.Contracts
{
    public interface IStockInDetailService : IBaseService<StockInDetail>
    {
        // تم عمل كومت بسبب عدم استخدامها في اي مكان

        //SuccessMessageDto AddNewStock(List<PoDetailForStockIn> poDetailForStock, string userName, string ipAddress);
        List<PoDetailForStockIn> ReadPurchaseOrder(int purchaseOrderId, int stockInId);
        List<PoDetailForStockIn> ReadPurchaseOrder(int stockInId);
        List<PoDetailIStockIn> GetPoDetailForStockIns(int purchaseOrderId, string userId);
        List<PoDetailIStockIn> GetPoDetailForEditStockIn(int purchaseOrderId, int requestId, string userId);


        List<PurchaseOrderReturnDetailRequest> GetRequestDetails(int id);
        List<PoDetailInvoice> GetPoDetailForReturn(int purchaseOrderId, string userId);
        List<PoDetailInvoice> GetPoDetailForEditReturn(int purchaseOrderId, int requestId, string userId);

        bool IsPoReceivedCompleted(int purchaseOrderId);
        bool IsStockInReceivedCompleted(int? purchaseOrderId, List<StockInDetailsRequestVm> modelList, string UserId);

        List<StockInDetailsRequestDto> GetStockInRequestDetails(int id);
        List<StockInDetailsRequestDto> GetDirectStockInRequestDetails(int id);

        List<ItemBarCode> GetBarCodes(int stockInId);
        List<ItemBarCode> GenerateBarCodes(int quantity, int itemId, string expireDateMonth, string expireDateYear, int purchaseOrderId);

        IQueryable<DailyImportsReportDto> GetDailyImports();
    }
}
