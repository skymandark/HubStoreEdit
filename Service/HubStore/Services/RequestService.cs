using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace Service.HubStore.Services
{
    public class RequestService : BaseService<Request>, IRequestService
    {
        private readonly IMapper _mapper;
        private readonly IRequestDefService _requestDefService;
        private readonly IConfiguration _configuration;
        private string connectionString;

        public RequestService(IRepository<Request> repository, IMapper mapper, IRequestDefService requestDefService , IConfiguration configuration) : base(repository)
        {
            _repository = repository;
            _mapper = mapper;
            _requestDefService = requestDefService;
            _configuration = configuration;
            connectionString = _configuration.GetConnectionString("HubStore");

        }
        public RequestResultVm Request_AddRequest(int ApproveDefnetionId, string UserName, string UserId, string IPAddress, DataTable PurchaseOrderHeader, DataTable PurchaseOrderDetails)  
        {
            var PurchaseOrderHeaderTypedt = new SqlParameter("@PurchaseOrderHeaderTypeTable", PurchaseOrderHeader);
            PurchaseOrderHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            PurchaseOrderHeaderTypedt.TypeName = "dbo.PurchaseOrderHeaderType";
            var PurchaseOrderDetailTypedt = new SqlParameter("@PurchaseOrderDetailTypeTable", PurchaseOrderDetails);
            PurchaseOrderDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            PurchaseOrderDetailTypedt.TypeName = "dbo.PurchaseOrderDetailType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddRequest", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),
                PurchaseOrderHeaderTypedt,
                PurchaseOrderDetailTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }
        public RequestResultVm Request_EditRequest(int ApproveDefnetionId, int EditedRequestId, string UserName, string UserId, string IPAddress, DataTable PurchaseOrderHeader, DataTable PurchaseOrderDetails)
        {
            var PurchaseOrderHeaderTypedt = new SqlParameter("@PurchaseOrderHeaderTypeTable", PurchaseOrderHeader);
            PurchaseOrderHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            PurchaseOrderHeaderTypedt.TypeName = "dbo.PurchaseOrderHeaderType";
            var PurchaseOrderDetailTypedt = new SqlParameter("@PurchaseOrderDetailTypeTable", PurchaseOrderDetails);
            PurchaseOrderDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            PurchaseOrderDetailTypedt.TypeName = "dbo.PurchaseOrderDetailType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_EditRequest", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@EditedRequestId", EditedRequestId),
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),
                PurchaseOrderHeaderTypedt,
                PurchaseOrderDetailTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }
        public RequestResultVm Request_AddRequestStockIn(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable StockInHeader, DataTable StockInDetails)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var StockInHeaderTypedt = new SqlParameter("@StockInHeaderTypeTable", StockInHeader);
            StockInHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            StockInHeaderTypedt.TypeName = "dbo.StockInHeaderType";

            var StockInDetailTypedt = new SqlParameter("@StockInDetailsTypeTable", StockInDetails);
            StockInDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            StockInDetailTypedt.TypeName = "dbo.StockInDetailsType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditStockInRequest", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                editedRequestId,
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),

                StockInHeaderTypedt,
                StockInDetailTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }


        public RequestResultVm Request_AddRequestDirectStockIn(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable StockInHeader, DataTable StockInDetails)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var StockInHeaderTypedt = new SqlParameter("@StockInHeaderTypeTable", StockInHeader);
            StockInHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            StockInHeaderTypedt.TypeName = "dbo.StockInHeaderType";

            var StockInDetailTypedt = new SqlParameter("@StockInDetailsTypeTable", StockInDetails);
            StockInDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            StockInDetailTypedt.TypeName = "dbo.StockInDetailsType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditDirectStockInRequest", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                editedRequestId,
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),

                StockInHeaderTypedt,
                StockInDetailTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }
        public RequestResultVm Request_AddRequestSupplierClaim(int ApproveDefnetionId, int? EditedRequestId, string UserName,
            string UserId, string IPAddress, DataTable SupplierClaimHeaders, DataTable SupplierClaimDetails)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var SupplierClaimTypedt = new SqlParameter("@SupplierClaimHeadersType", SupplierClaimHeaders);
            SupplierClaimTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            SupplierClaimTypedt.TypeName = "dbo.SupplierClaimHeadersType";

            var SupplierClaimDetailTypedt = new SqlParameter("@SupplierClaimDetailsType", SupplierClaimDetails);
            SupplierClaimDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            SupplierClaimDetailTypedt.TypeName = "dbo.SupplierClaimDetailsType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditRequestSupplierClaim", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                editedRequestId,
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),

                SupplierClaimTypedt,
                SupplierClaimDetailTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }


        public RequestResultVm Request_DeleteRequest(int RequestId)
        {
            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_DeleteRequest", connectionString,
                new SqlParameter("@RequestId", RequestId));
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }

        public DataTable Request_GetRequest(int RequestId, int RequestDefId)
        {
            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_GetRequest", connectionString,
                new SqlParameter("@RequestId", RequestId),
                new SqlParameter("@RequestDefId", RequestDefId));
            return rtnTable;
        }

        public DataTable Request_GetRequestList(int ApproveDefnetionId, string UserId)
        {
            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_GetRequestList", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@UserId", UserId));
            return rtnTable;
        }

        public List<RequestUserApproveStepsResultVm> Approve_GetUserApproveSteps(DataTable ApproveDefIDs, string UserId)
        {
            var IdsTypedt = new SqlParameter("@IdsList", ApproveDefIDs);
            IdsTypedt.SqlDbType = SqlDbType.Structured;
            IdsTypedt.TypeName = "dbo.IdsListType";
            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Approve_GetUserApproveSteps", connectionString,
                IdsTypedt,
                new SqlParameter("@UserId", UserId));
            return rtnTable.ToCollection<RequestUserApproveStepsResultVm>().ToList();
        }

        public List<RequestUserStepStatusesResultVm> Approve_GetUserStepStatuses(int ApproveStepId)
        {
            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Approve_GetUserStepStatuses", connectionString,
                new SqlParameter("@ApproveStepfId", ApproveStepId));
            return rtnTable.ToCollection<RequestUserStepStatusesResultVm>().ToList();
        }
        public DataTable Approve_GetStepData(int ApproveStepId)
        {
            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Approve_GetStepData", connectionString,
                new SqlParameter("@ApproveStepId", ApproveStepId));
            return rtnTable;
        }
        public List<RequestResultVm> Approve_RequestApprove(DataTable Requests, string UserName, string UserId, string IPAddress)
        {
            var RequestTypeTypedt = new SqlParameter("@Requests", Requests);
            RequestTypeTypedt.SqlDbType = SqlDbType.Structured;
            RequestTypeTypedt.TypeName = "dbo.RequestType";
            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Approve_RequestApprove", connectionString,
                RequestTypeTypedt,
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress));
            return rtnTable.ToCollection<RequestResultVm>().ToList();
        }
        public string User_GetUserId(string UserName)
        {
            var rtnTable = _repository.SqlQueryStoreProcedure("usp_User_GetUserId", connectionString,
                new SqlParameter("@UserName", UserName));
            return rtnTable.ToCollection<UserResultVm>().FirstOrDefault().Id;
        }
        // Supplier Invoice
        public RequestResultVm Request_AddRequestSupplierInvoice(int ApproveDefnetionId, string UserName, string UserId,
            string IPAddress, int? EditedRequestId, DataTable SupplierInvoiceHeader, DataTable SupplierInvoiceDetail)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var SupplierInvoiceHeaderTypedt = new SqlParameter("@SupplierInvoiceHeadersTypeTable", SupplierInvoiceHeader);
            SupplierInvoiceHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            SupplierInvoiceHeaderTypedt.TypeName = "dbo.SupplierInvoiceHeadersType";

            var SupplierInvoiceDetailTypedt = new SqlParameter("@SupplierInvoiceDetailsTypeTable", SupplierInvoiceDetail);
            SupplierInvoiceDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            SupplierInvoiceDetailTypedt.TypeName = "dbo.SupplierInvoiceDetailsType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditRequestSupplierInvoice", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),
                editedRequestId,
                SupplierInvoiceHeaderTypedt,
                SupplierInvoiceDetailTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }
        // Return PO
        public RequestResultVm Request_AddRequestReturn(int ApproveDefnetionId, string UserName, string UserId,
            string IPAddress, int? EditedRequestId, DataTable ReturnHeader, DataTable ReturnDetail)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var returnHeaderTypedt = new SqlParameter("@PurchaseOrderReturnHeaderType", ReturnHeader);
            returnHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            returnHeaderTypedt.TypeName = "dbo.PurchaseOrderReturnHeaderType";

            var returnDetailTypedt = new SqlParameter("@PurchaseOrderReturnDetailType", ReturnDetail);
            returnDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            returnDetailTypedt.TypeName = "dbo.PurchaseOrderReturnDetailType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditRequestPurchaseOrderReturn", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),
                editedRequestId,
                returnHeaderTypedt,
                returnDetailTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }



        public RequestResultVm Request_AddRequestSellOrder(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable SellOrderHeader, DataTable SellOrderDetails)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var sellorderHeaderTypedt = new SqlParameter("@SellOrderHeaderType", SellOrderHeader);
            sellorderHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            sellorderHeaderTypedt.TypeName = "dbo.SellOrderHeaderType";

            var SellOrderDetailTypedt = new SqlParameter("@SellOrderDetailsType", SellOrderDetails);
            SellOrderDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            SellOrderDetailTypedt.TypeName = "dbo.SellOrderDetailsType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditRequestSellOrder", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),
                editedRequestId,
                sellorderHeaderTypedt,
                SellOrderDetailTypedt);

            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }

        public RequestResultVm Request_AddRequestStockOutReturn(int ApproveDefnetionId, int? EditedRequestId, string UserName,
            string UserId, string IPAddress, DataTable StockOutReturnHeader, DataTable StockOutReturnDetails)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var stockOutReturnHeaderTypedt = new SqlParameter("@StockOutReturnHeadersType", StockOutReturnHeader);
            stockOutReturnHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            stockOutReturnHeaderTypedt.TypeName = "dbo.StockOutReturnHeadersType";

            var stockOutReturnTypedt = new SqlParameter("@StockOutReturnDetailsType", StockOutReturnDetails);
            stockOutReturnTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            stockOutReturnTypedt.TypeName = "dbo.StockOutReturnDetailsType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditStockOutReturn", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),
                editedRequestId,
                stockOutReturnHeaderTypedt,
                stockOutReturnTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }

        public RequestResultVm Request_AddRequestStockOut(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId,
            string IPAddress, DataTable StockOutHeader, DataTable StockOutDetails)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var stockOutHeaderTypedt = new SqlParameter("@StockOutHeadersType", StockOutHeader);
            stockOutHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            stockOutHeaderTypedt.TypeName = "dbo.StockOutHeadersType";

            var stockOutTypedt = new SqlParameter("@StockOutDetailsType", StockOutDetails);
            stockOutTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            stockOutTypedt.TypeName = "dbo.StockOutDetailsType";
            try
            {
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditStockOut", connectionString,
                    new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                    new SqlParameter("@UserName", UserName),
                    new SqlParameter("@UserId", UserId),
                    new SqlParameter("@IPAddress", IPAddress),
                    editedRequestId,
                    stockOutHeaderTypedt,
                    stockOutTypedt);
                return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
            }
            catch (Exception ex)
            {
                var req = new RequestResultVm();
                req.MESSAGE = ex.Message;
                return req;
            }
            }

        public RequestResultVm Request_AddRequestClientInvoice(int ApproveDefnetionId, int? EditedRequestId, string UserName,
            string UserId, string IPAddress, DataTable clientInvoiceHeader, DataTable clientInvoiceDetails)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var clientInvoiceHeaderTypedt = new SqlParameter("@ClientInvoiceHeadersType", clientInvoiceHeader);
            clientInvoiceHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            clientInvoiceHeaderTypedt.TypeName = "dbo.ClientInvoiceHeadersType";

            var clientInvoiceTypedt = new SqlParameter("@ClientInvoiceDetailsType", clientInvoiceDetails);
            clientInvoiceTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            clientInvoiceTypedt.TypeName = "dbo.ClientInvoiceDetailsType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditRequestClientInvoice", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),
                editedRequestId,
                clientInvoiceHeaderTypedt,
                clientInvoiceTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }

        public RequestResultVm Request_AddRequestClientClaimClaim(int ApproveDefnetionId, int? EditedRequestId, string UserName,
            string UserId, string IPAddress, DataTable clientClaimHeaders, DataTable clientClaimDetails)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var clientClaimTypedt = new SqlParameter("@ClientClaimHeadersType", clientClaimHeaders);
            clientClaimTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            clientClaimTypedt.TypeName = "dbo.ClientClaimHeadersType";

            var clientClaimDetailTypedt = new SqlParameter("@ClientClaimDetailsType", clientClaimDetails);
            clientClaimDetailTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            clientClaimDetailTypedt.TypeName = "dbo.ClientClaimDetailsType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditRequestClientClaim", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                editedRequestId,
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),

                clientClaimTypedt,
                clientClaimDetailTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }

        public RequestResultVm Request_AddRequestStockInReturn(int ApproveDefnetionId, int? EditedRequestId, string UserName,
            string UserId, string IPAddress, DataTable stockOutReturnHeader, DataTable stockOutReturnDetail)
        {
            var editedRequestId = new SqlParameter();
            if (EditedRequestId == null)
            {
                editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
            }
            else
            {
                editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
            }
            var stockInReturnHeaderTypedt = new SqlParameter("@StockInReturnHeaderType", stockOutReturnHeader);
            stockInReturnHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            stockInReturnHeaderTypedt.TypeName = "dbo.StockInReturnHeaderType";

            var stockInReturnTypedt = new SqlParameter("@StockInReturnDetailType", stockOutReturnDetail);
            stockInReturnTypedt.SqlDbType = System.Data.SqlDbType.Structured;
            stockInReturnTypedt.TypeName = "dbo.StockInReturnDetailType";

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditStockInReturn", connectionString,
                new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
                new SqlParameter("@UserName", UserName),
                new SqlParameter("@UserId", UserId),
                new SqlParameter("@IPAddress", IPAddress),
                editedRequestId,
                stockInReturnHeaderTypedt,
                stockInReturnTypedt);
            return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        }


        public BalanceTransferRequest Request_BalanceTransfer(int ApproveDefnetionId, int headerId)
        {
            connectionString = _configuration.GetConnectionString("Gl");
            var model = new BalanceTransferRequest();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("usp_Fin_Create_Transaction", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ApproveDefnetionId", ApproveDefnetionId);
                    cmd.Parameters.AddWithValue("@ID", headerId);

                    cmd.Parameters.Add("@TICKETIDOUT", SqlDbType.Int, 500);
                    cmd.Parameters["@TICKETIDOUT"].Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("@TICKETDATEOUT", SqlDbType.DateTime, 500);
                    cmd.Parameters["@TICKETDATEOUT"].Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("@JOURNALIDOUT", SqlDbType.Int, 500);
                    cmd.Parameters["@JOURNALIDOUT"].Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("@errormsg", SqlDbType.VarChar, 1000);
                    cmd.Parameters["@errormsg"].Direction = ParameterDirection.Output;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    model.JOURNALIDOUT = cmd.Parameters["@JOURNALIDOUT"].Value != System.DBNull.Value ? (int)cmd.Parameters["@JOURNALIDOUT"].Value : 0;
                    model.HeaderId = headerId;
                    model.ApproveDefnetionId = ApproveDefnetionId;
                    model.ErrorMsg = cmd.Parameters["@errormsg"].Value == System.DBNull.Value ? null : (string)cmd.Parameters["@errormsg"].Value;
                    conn.Close();
                }



            }
            catch (Exception e)
            {
                model.ErrorMsg = e.InnerException.ToString();
            }

            return model;
        }
        public RequestResultVm Request_AddRequestTransferOrder(
    int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId,
    string IPAddress, DataTable TransferOrderHeader, DataTable TransferOrderDetails)
        {
            // Define the result DataTable
            DataTable resultTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Create the command and set up for stored procedure
                using (SqlCommand command = new SqlCommand("usp_Request_AddEditRequestTransferOrder", connection))
                {
                    try
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        command.Parameters.AddWithValue("@ApproveDefnetionId", ApproveDefnetionId);
                        command.Parameters.AddWithValue("@UserName", UserName);
                        command.Parameters.AddWithValue("@UserId", UserId);
                        command.Parameters.AddWithValue("@IPAddress", IPAddress);

                        // Handle nullable EditedRequestId
                        if (EditedRequestId.HasValue)
                        {
                            command.Parameters.AddWithValue("@EditedRequestId", EditedRequestId.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@EditedRequestId", DBNull.Value);
                        }

                        // Add structured data parameters
                        var transferHeaderParam = command.Parameters.AddWithValue("@TransferOrderHeaderType", TransferOrderHeader);
                        transferHeaderParam.SqlDbType = SqlDbType.Structured;
                        transferHeaderParam.TypeName = "dbo.TransferOrderHeadersType";

                        var transferOrderParam = command.Parameters.AddWithValue("@TransferOrderDetailsType", TransferOrderDetails);
                        transferOrderParam.SqlDbType = SqlDbType.Structured;
                        transferOrderParam.TypeName = "dbo.TransferOrderDetailsType";


                        connection.Open();


                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {

                            adapter.Fill(resultTable);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message.ToString());
                    }
                }
            }

            // Convert DataTable to List<RequestResultVm> and get the first result
            var resultList = resultTable.ToCollection<RequestResultVm>();
            return resultList.FirstOrDefault();
        }

        //public RequestResultVm Request_AddRequestTransferOrder(int ApproveDefnetionId, int? EditedRequestId, string UserName, string UserId, string IPAddress, DataTable TransferOrderHeader, DataTable TransferOrderDetails)
        //{
        //    var editedRequestId = new SqlParameter();
        //    if (EditedRequestId == null)
        //    {
        //        editedRequestId = new SqlParameter("@EditedRequestId", DBNull.Value);
        //    }
        //    else
        //    {
        //        editedRequestId = new SqlParameter("@EditedRequestId", EditedRequestId);
        //    }
        //    var transferHeaderTypedt = new SqlParameter("@TransferOrderHeaderType", TransferOrderHeader);
        //    transferHeaderTypedt.SqlDbType = System.Data.SqlDbType.Structured;
        //    transferHeaderTypedt.TypeName = "dbo.TransferOrderHeadersType";

        //    var transferOrderdt = new SqlParameter("@TransferOrderDetailsType", TransferOrderDetails);
        //    transferOrderdt.SqlDbType = System.Data.SqlDbType.Structured;
        //    transferOrderdt.TypeName = "dbo.TransferOrderDetailsType";

        //    var rtnTable = _repository.SqlQueryStoreProcedure("usp_Request_AddEditRequestTransferOrder", connectionString,
        //        new SqlParameter("@ApproveDefnetionId", ApproveDefnetionId),
        //        new SqlParameter("@UserName", UserName),
        //        new SqlParameter("@UserId", UserId),
        //        new SqlParameter("@IPAddress", IPAddress),
        //        editedRequestId,
        //        transferHeaderTypedt,
        //        transferOrderdt);
        //    int h = 0;
        //    h++;
        //    return rtnTable.ToCollection<RequestResultVm>().FirstOrDefault();
        //}
        public int GetRequestStatus(int requestId)
        {
            var id = _repository.GetAll().AsQueryable().Where(x => x.RequestId == requestId).Select(s => s.Status)
                .FirstOrDefault();
            return id;
        }
    }
}
