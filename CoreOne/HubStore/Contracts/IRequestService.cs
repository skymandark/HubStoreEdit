using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface IRequestService : IBaseService<Request>
    {
        RequestResultVm Request_AddRequest(int ApproveDefnetionId, string UserName, string UserId, string IPAddress, DataTable PurchaseOrderHeader, DataTable PurchaseOrderDetails);


        RequestResultVm Request_EditRequest(int ApproveDefnetionId, int EditedRequestId, string UserName, string UserId, string IPAddress, DataTable PurchaseOrderHeader, DataTable PurchaseOrderDetails);




        RequestResultVm Request_DeleteRequest(int RequestId);
        DataTable Request_GetRequest(int RequestId, int RequestDefId);
        DataTable Request_GetRequestList(int ApproveDefnetionId, string UserId);
        List<RequestUserApproveStepsResultVm> Approve_GetUserApproveSteps(DataTable ApproveDefIDs, string UserId);
        List<RequestUserStepStatusesResultVm> Approve_GetUserStepStatuses(int ApproveStepId);
        DataTable Approve_GetStepData(int ApproveStepId);
        List<RequestResultVm> Approve_RequestApprove(DataTable Requests, string UserName, string UserId, string IPAddress);
        string User_GetUserId(string UserName);


        RequestResultVm Request_AddRequestSupplierInvoice(int ApproveDefnetionId, string UserName, string UserId, string IPAddress, int? EditedRequestId, DataTable SupplierInvoiceHeader, DataTable SupplierInvoiceDetail);

        RequestResultVm Request_AddRequestReturn(int ApproveDefnetionId, string UserName, string UserId, string IPAddress, int? EditedRequestId, DataTable ReturnHeader, DataTable ReturnDetail);

        RequestResultVm Request_AddRequestStockIn(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable StockInHeader, DataTable StockInDetails);

        RequestResultVm Request_AddRequestDirectStockIn(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable StockInHeader, DataTable StockInDetails);

        RequestResultVm Request_AddRequestSupplierClaim(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable SupplierClaimHeaders, DataTable SupplierClaimDetails);

        RequestResultVm Request_AddRequestSellOrder(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable SellOrderHeader, DataTable SellOrderDetails);


        RequestResultVm Request_AddRequestStockOutReturn(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable SellOrderHeader, DataTable SellOrderDetails);

        RequestResultVm Request_AddRequestStockOut(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable StockOutHeader, DataTable StockOutDetails);

        RequestResultVm Request_AddRequestClientInvoice(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable clientInvoiceHeader, DataTable clientInvoiceDetails);

        RequestResultVm Request_AddRequestClientClaimClaim(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable SupplierClaimHeaders, DataTable SupplierClaimDetails);


        RequestResultVm Request_AddRequestStockInReturn(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable stockOutReturnHeader, DataTable stockOutReturnDetail);

        BalanceTransferRequest Request_BalanceTransfer(int ApproveDefnetionId, int headerId);



        RequestResultVm Request_AddRequestTransferOrder(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable TransferOrderHeader, DataTable TransferOrderDetails);

        int GetRequestStatus(int requestId);
        

    }
}
