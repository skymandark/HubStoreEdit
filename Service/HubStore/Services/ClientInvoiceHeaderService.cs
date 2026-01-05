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
    public class ClientInvoiceHeaderService : BaseService<ClientInvoiceHeader>, IClientInvoiceHeaderService
    {
        private readonly IRequestService _requestService;
        private readonly IClientService _clientService;
        private readonly ITransactionTypeService _transactionTypeService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IBranchService _branchService;

        public ClientInvoiceHeaderService(IRepository<ClientInvoiceHeader> repository, IRequestService requestService, IClientService clientService, ITransactionTypeService transactionTypeService, ISellOrderHeaderService sellOrderHeaderService , IBranchService branchService) : base(repository)
        {
            _sellOrderHeaderService = sellOrderHeaderService;
            _branchService = branchService;
            _requestService = requestService;
            _clientService = clientService;
            _transactionTypeService = transactionTypeService;
        }


        public IQueryable<ClientInvoiceListIndex> GetInvoiceForHeader(string userId)
        {
            var dataTable = _requestService.Request_GetRequestList(9, userId);
            var data = (from invoice in dataTable.ToCollection<ClientInvoiceListIndex>().AsQueryable()
                        join client in _clientService.GetAll().AsQueryable() on invoice.ClientId equals client.BaseId
                        join sellorder in _sellOrderHeaderService.GetAll().AsQueryable() on invoice.SellOrderId equals sellorder.BaseId
                        select new ClientInvoiceListIndex()
                        {
                            RequestId = invoice.RequestId,
                            ClientId = client.BaseId,
                            ClientName = client.NameArab,
                            DocDate = invoice.DocDate,
                            EntryDate = invoice.EntryDate,
                            SellOrderId = invoice.SellOrderId,
                            IsDeleted = invoice.IsDeleted,
                            Remarks = invoice.Remarks,
                            RequestDefId = invoice.RequestDefId,
                            Status = invoice.Status,
                            Step = invoice.Step,
                            StepName = invoice.StepName,
                            StatusName = invoice.StatusName,
                            Reference = invoice.Reference,
                            TotalValue = invoice.TotalValue,
                            NetValue = invoice.NetValue,
                            VatValue = invoice.VatValue,
                            SellOrderReceiptId = sellorder.ReceiptId


                        }).AsQueryable();
            return data;
        }

        public ClientInvoiceHeaderVm GetRequestHeader(int id)
        {
            var header = (from invoice in _requestService.Request_GetRequest(id, 17).ToCollection<ClientInvoiceHeaderVm>().ToList()
                          join client in _clientService.GetAll().AsQueryable() on invoice.ClientId equals client.BaseId
                          select new ClientInvoiceHeaderVm
                          {
                              DocDate = invoice.DocDate,
                              ClientId = invoice.ClientId,
                              ClientName = client.NameArab,
                              Remarks = invoice.Remarks,
                              Reference = invoice.Reference,
                              SellOrderId = invoice.SellOrderId,
                              NetValue = invoice.NetValue,
                              TotalValue = invoice.TotalValue,
                              VatValue = invoice.VatValue,
                              IsDeleted = invoice.IsDeleted,
                              EntryDate = invoice.EntryDate,
                              BranchId = invoice.BranchId
                          }).FirstOrDefault();
            return header;
        }


        public IQueryable<ClientInvoiceHeaderDto> GetClientInvoiceHeaderInDetail()
        {
            var data = from invoice in _repository.GetAll().AsQueryable()
                from branch in _branchService.GetAll().AsQueryable().Where(x=>x.BaseId == invoice.BranchId).DefaultIfEmpty()
                select new ClientInvoiceHeaderDto
            {
                BaseId = invoice.BaseId,
                ClientId = invoice.ClientId,
                ClientName = invoice.Client.NameArab,
                Reference = invoice.Reference,
                Remarks = invoice.Remarks,
                SellOrderId = invoice.SellOrderId,
                DocDate = invoice.DocDate,
                IsDeleted = invoice.IsDeleted,
                ReceiptId = invoice.ReceiptId,
                ReceiptTypeId = invoice.ReceiptTypeId,
                BranchId = invoice.BranchId,
                BranchName = branch.Name_Arab,
                TotalAddedDiscount = invoice.TotalAddedDiscount,
                TotalPrice = invoice.TotalPrice,
                TotalDiscount = invoice.TotalDiscount,
                TotalValue = invoice.TotalValue,
                VatValue = invoice.VatValue,
                NetValue = invoice.NetValue
                };
            return data;
        }
    }
}
