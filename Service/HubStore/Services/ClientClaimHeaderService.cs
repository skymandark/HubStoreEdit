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
    public class ClientClaimHeaderService : BaseService<ClientClaimHeader> , IClientClaimHeaderService
    {
        private readonly IRequestService _requestService;
        private readonly IClientService _clientService;

        public ClientClaimHeaderService(IRepository<ClientClaimHeader> repository , IRequestService requestService , IClientService clientService) : base(repository)
        {
            _requestService = requestService;
            _clientService = clientService;
        }

        public IQueryable<ClientClaimIndexList> GetClientClaimForHeader(string userId)
        {
            var dataTable = _requestService.Request_GetRequestList(10, userId);
            var stockIn = (from claim in dataTable.ToCollection<ClientClaimIndexList>().AsQueryable()
                join client in _clientService.GetAll().AsQueryable() on claim.ClientId equals client.BaseId
                select new ClientClaimIndexList()
                {
                    ClientId = client.BaseId,
                    ClientName = client.NameArab,
                    DocDate = claim.DocDate,
                    EntryDate = claim.EntryDate,
                    IsClosed = claim.IsClosed,
                    RequestDefId = claim.RequestDefId,
                    RequestId = claim.RequestId,
                    Status = claim.Status,
                    Step = claim.Step,
                    StepName = claim.StepName,
                    StatusName = claim.StatusName,
                    InvoiceTotal = claim.InvoiceTotal,
                    ReturnTotal = claim.ReturnTotal,
                    DeductionTotal = claim.DeductionTotal,
                    TotalAfterDeduction = claim.TotalAfterDeduction
                }).AsQueryable();
            return stockIn;
        }

        public IQueryable<ClientClaimHeaderDto> GetClientClaimHeaderInDetail()
        {
                var data = _repository.GetAll().AsQueryable().Select(x => new ClientClaimHeaderDto()
                {
                    BaseId = x.BaseId,
                    ClientId = x.ClientId,
                    ClientName = x.Client.NameArab,
                    Remarks = x.Remarks,
                    DocDate = x.DocDate,
                    ReturnTotal = x.ReturnTotal,
                    DeductionTotal = x.DeductionTotal,
                    TotalAfterDeduction = x.TotalAfterDeduction,
                    InvoiceTotal = x.InvoiceTotal,
                    IsClosed = x.IsClosed
                }).AsQueryable();
                return data;

        }

        public ClientClaimHeaderVm GetRequestHeader(int id)
        {
            var header = (from claim in _requestService.Request_GetRequest(id, 19).ToCollection<ClientClaimHeaderVm>().ToList()
                join client in _clientService.GetAll().AsQueryable() on claim.ClientId equals client.BaseId
                select new ClientClaimHeaderVm
                {
                    DocDate = claim.DocDate,
                    EntryDate = claim.EntryDate,
                    ClientId = claim.ClientId,
                    ClientName = client.NameArab,
                    Remarks = claim.Remarks,
                    ReturnTotal = claim.ReturnTotal,
                    DeductionTotal = claim.DeductionTotal,
                    InvoiceTotal = claim.InvoiceTotal,
                    TotalAfterDeduction = claim.TotalAfterDeduction,
                    IsClosed = claim.IsClosed,
                    CashValue = claim.CashValue,
                    ChequeValue = claim.ChequeValue
                }).FirstOrDefault();
            return header;
        }
    }
}
