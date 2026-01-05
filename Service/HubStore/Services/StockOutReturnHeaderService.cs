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
    public class StockOutReturnHeaderService : BaseService<StockOutReturnHeader> , IStockOutReturnHeaderService
    {
        private readonly IRequestService _requestService;
        private readonly IClientService _clientService;
        private readonly IBranchService _branchService;
        private readonly ITransactionTypeService _transactionTypeService;

        public StockOutReturnHeaderService(IRepository<StockOutReturnHeader> repository , IRequestService requestService , IClientService clientService , IBranchService branchService , ITransactionTypeService transactionTypeService) : base(repository)
        {
            _requestService = requestService;
            _clientService = clientService;
            _branchService = branchService;
            _transactionTypeService = transactionTypeService;
        }

        public IQueryable<StockOutReturnIndexList> GetStockOutReturnRequestList(string userId)
        {
            var dataTable = _requestService.Request_GetRequestList(8, userId);
            var result = (from stockOutReturn in dataTable.ToCollection<StockOutReturnIndexList>().AsQueryable()
                          join client in _clientService.GetAll().AsQueryable() on stockOutReturn.ClientId equals client.BaseId
                          join branch in _branchService.GetAll().AsQueryable() on stockOutReturn.BranchId equals branch.BaseId
                          join transactionType in _transactionTypeService.GetAll().AsQueryable() on stockOutReturn.TransactionTypeId equals transactionType.BaseId
                          select new StockOutReturnIndexList
                          {
                              BranchId = stockOutReturn.BranchId,
                              BranchStockId = stockOutReturn.BranchStockId,
                              DocDate = stockOutReturn.DocDate,
                              EntryDate = stockOutReturn.EntryDate,
                              IsDeleted = stockOutReturn.IsDeleted,
                              LastStatus = stockOutReturn.LastStatus,
                              LastStep = stockOutReturn.LastStep,
                              OrderId = stockOutReturn.OrderId,
                              Reference = stockOutReturn.Reference,
                              Remarks = stockOutReturn.Remarks,
                              RequestDefId = stockOutReturn.RequestDefId,
                              RequestId = stockOutReturn.RequestId,
                              Status = stockOutReturn.Status,
                              StatusName = stockOutReturn.StatusName,
                              Step = stockOutReturn.Step,
                              StepName = stockOutReturn.StepName,
                              ClientId = stockOutReturn.ClientId,
                              UserId = stockOutReturn.UserId,
                              BranchName = branch.Name_Arab,
                              ClientName = client.NameArab,
                              TransactionTypeId = stockOutReturn.TransactionTypeId,
                              TransactionTypeName = transactionType.NameArab,
                              TotalValue = stockOutReturn.TotalValue,
                              BranchStockName = stockOutReturn.BranchStockName,

                          }).AsQueryable();
            return result;
        }

        public StockOutReturnHeaderRequest GetRequestHeader(int id)
        {
            var header = (from so in _requestService.Request_GetRequest(id, 13).ToCollection<StockOutReturnHeaderRequest>().ToList()
                join client in _clientService.GetAll().AsQueryable() on so.ClientId equals client.BaseId
                join branch in _branchService.GetAll().AsQueryable() on so.BranchId equals branch.BaseId
                select new StockOutReturnHeaderRequest
                {
                    BranchId = so.BranchId,
                    BranchStockId = so.BranchStockId,
                    DocDate = so.DocDate,
                    EntryDate = so.EntryDate,
                    IsDeleted = so.IsDeleted,
                    OrderId = so.OrderId,
                    Reference = so.Reference,
                    Remarks = so.Remarks,
                    ClientId = so.ClientId,
                    BranchName = branch.Name_Arab,
                    ClientName = client.NameArab,
                    TransactionTypeId = so.TransactionTypeId,
                    TransactionTypeName = so.TransactionTypeName,
                    TotalValue = so.TotalValue,
                    UserDesc = so.UserDesc,
                    Notes = so.Notes,
                }).FirstOrDefault();
            return header;
        }

        public IQueryable<StockOutReturnHeaderRequest> GetReturnHeaderInDetail()
        {
            throw new NotImplementedException();
        }


        IQueryable<SoReturnHeaderDto> IStockOutReturnHeaderService.GetSoReturnHeaderInDetail()
        {
            var data = _repository.GetAll().AsQueryable().Select(x => new SoReturnHeaderDto()
            {
                BaseId = x.BaseId,
                ReceiptId = x.ReceiptId,
                ReceiptTypeId = x.ReceiptTypeId,
                ClientId = x.ClientId,
                ClientName = x.Client.NameArab,
                Remarks = x.Remarks,
             //   SellOrderId = x.PurchaseOrderId,
                DocDate = x.DocDate,
                IsDeleted = x.IsDeleted,
                BranchId = x.BranchId,
                BranchName = x.Branch.Name_Arab,
                Reference = x.Reference,
                TotalAddedDiscount = x.TotalAddedDiscount,
                TotalPrice = x.TotalPrice,
                TotalDiscount = x.TotalDiscount,
                TotalValue = x.TotalValue,
                VatValue = x.VatValue,
                NetValue = x.NetValue
            }).AsQueryable();
            return data;
        }
    }
}
