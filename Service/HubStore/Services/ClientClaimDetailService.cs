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
    public class ClientClaimDetailService : BaseService<ClientClaimDetail>, IClientClaimDetailService
    {
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly IClientInvoiceHeaderService _clientInvoiceHeaderService;
        private readonly IClientInvoiceDetailService _clientInvoiceDetailService;
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;
        private readonly IStockOutReturnDetailService _stockOutReturnDetailService;
        private readonly IRequestService _requestService;
        private readonly IClientClaimHeaderService _clientClaimHeaderService;
        private readonly IBranchService _branchService;


        public ClientClaimDetailService(IRepository<ClientClaimDetail> repository, ISellOrderHeaderService sellOrderHeaderService, IClientInvoiceHeaderService clientInvoiceHeaderService, IClientInvoiceDetailService clientInvoiceDetailService, IStockOutReturnHeaderService stockOutReturnHeaderService, IStockOutReturnDetailService stockOutReturnDetailService, IRequestService requestService, IClientClaimHeaderService clientClaimHeaderService , IBranchService branchService ) : base(repository)
        {
            _sellOrderHeaderService = sellOrderHeaderService;
            _clientInvoiceHeaderService = clientInvoiceHeaderService;
            _clientInvoiceDetailService = clientInvoiceDetailService;
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
            _stockOutReturnDetailService = stockOutReturnDetailService;
            _requestService = requestService;
            _clientClaimHeaderService = clientClaimHeaderService;
            _branchService = branchService;
        }

        public List<ClaimReturnInvoiceDto> GetReturnAndInvoiceForClaim(int sellOrderId, int clientId)
        {
            var clientClaim = _clientClaimHeaderService.GetAll().AsQueryable()
                .Where(x => x.ClientId == clientId).Select(s => new { BaseId = s.BaseId }).ToList();

            var clientClaimDetail = _repository.GetAll().AsEnumerable()
                .Where(x => clientClaim.Any(s => s.BaseId == x.ClientClaimId)).ToList();

            var invoiceIds = clientClaimDetail.Where(x => x.TransactionTypeId == 8) // فاتورة عميل
                .Select(x => new { DocId = x.DocId }).ToList();

            var returnIds = clientClaimDetail.Where(x => x.TransactionTypeId == 9) // أمر ارتجاع لا يؤثر في الرصيد
                .Select(x => new { DocId = x.DocId }).ToList();

            if (sellOrderId == 0)
            {
                var invoiceJoin = from sellOrder in _sellOrderHeaderService.GetAll().AsQueryable()
                                  join invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable() on sellOrder.BaseId equals invoiceHeader.SellOrderId
                                  join invoiceDetail in _clientInvoiceDetailService.GetAll().AsQueryable() on invoiceHeader.BaseId equals invoiceDetail.ClientInvoiceHeaderId
                                  join branch in _branchService.GetAll().AsQueryable() on invoiceHeader.BranchId equals branch.BaseId
                                  where sellOrder.ClientId == clientId && branch.BranchClassificationId != 2
                                  group new { sellOrder, invoiceHeader, invoiceDetail } by new { SellOrderId = sellOrder.BaseId, invoiceHeader.Remarks, invoiceHeader.Reference, DocId = invoiceHeader.BaseId, SellOrderReceiptId = sellOrder.ReceiptId,DocReceiptId = invoiceHeader.ReceiptId } into myGroup
                                  select new ClaimReturnInvoiceDto
                                  {
                                      SellOrderReceiptId = myGroup.Key.SellOrderReceiptId,
                                      Remarks = myGroup.Key.Remarks,
                                      Reference = myGroup.Key.Reference,
                                      SellOrderId = myGroup.Key.SellOrderId,
                                      DocId = myGroup.Key.DocId,
                                      DocReceiptId = myGroup.Key.DocReceiptId,
                                      DocName = "فاتورة عميل",
                                      DocType = 8,
                                      TotalValue = ((Decimal?)myGroup.Sum(x => x.invoiceDetail.NetValue) ?? (Decimal?)0.0),
                                      ItemCount = myGroup.Count()
                                  };

                var myInvoiceJoin = invoiceJoin.ToList().Where(x => invoiceIds.All(s => s.DocId != x.DocId)).ToList();

                var returnJoin = from sellOrder in _sellOrderHeaderService.GetAll().AsQueryable()
                                 join returnHeader in _stockOutReturnHeaderService.GetAll().AsQueryable().Where(x => x.ClientId == clientId) on sellOrder.BaseId equals returnHeader.OrderId
                                 join returnDetail in _stockOutReturnDetailService.GetAll().AsQueryable() on returnHeader.BaseId equals returnDetail.StockOutReturnHeaderId
                                 join branch in _branchService.GetAll().AsQueryable() on returnHeader.BranchId equals branch.BaseId
                                 where branch.BranchClassificationId != 2
                                 group new { sellOrder, returnHeader, returnDetail } by new { SellOrderId = sellOrder.BaseId, returnHeader.Remarks, returnHeader.Reference, DocId = returnHeader.BaseId, SellOrderReceiptId = sellOrder.ReceiptId, DocReceiptId = returnHeader.ReceiptId } into myGroup
                                 select new ClaimReturnInvoiceDto
                                 {
                                     DocReceiptId = myGroup.Key.DocReceiptId,
                                     SellOrderReceiptId = myGroup.Key.SellOrderReceiptId,
                                     Remarks = myGroup.Key.Remarks,
                                     Reference = myGroup.Key.Reference,
                                     SellOrderId = myGroup.Key.SellOrderId,
                                     DocId = myGroup.Key.DocId,
                                     DocName = "مرتجع",
                                     DocType = 9,
                                     TotalValue = ((Decimal?)myGroup.Sum(x => x.returnDetail.NetValue) ?? (Decimal?)0.0),
                                     ItemCount = myGroup.Count()
                                 };

                var myReturnJoin = returnJoin.ToList().Where(x => returnIds.All(s => s.DocId != x.DocId)).ToList();


                var myUnion = myInvoiceJoin.Union(myReturnJoin).ToList();

                return myUnion;
            }
            else
            {
                var invoiceJoin = from sellOrder in _sellOrderHeaderService.GetAll().AsQueryable()
                                  join invoiceHeader in _clientInvoiceHeaderService.GetAll().AsQueryable() on sellOrder.BaseId equals invoiceHeader.SellOrderId
                                  join invoiceDetail in _clientInvoiceDetailService.GetAll().AsQueryable() on invoiceHeader.BaseId equals invoiceDetail.ClientInvoiceHeaderId
                                  join branch in _branchService.GetAll().AsQueryable() on invoiceHeader.BranchId equals branch.BaseId
                                  where sellOrder.BaseId == sellOrderId && branch.BranchClassificationId != 2
                                  group new { sellOrder, invoiceHeader, invoiceDetail } by new { SellOrderId = sellOrder.BaseId, invoiceHeader.Remarks, invoiceHeader.Reference, DocId = invoiceHeader.BaseId, SellOrderReceiptId = sellOrder.ReceiptId, DocReceiptId = invoiceHeader.ReceiptId } into myGroup
                                  select new ClaimReturnInvoiceDto
                                  {
                                      DocReceiptId = myGroup.Key.DocReceiptId,
                                      SellOrderReceiptId = myGroup.Key.SellOrderReceiptId,
                                      Remarks = myGroup.Key.Remarks,
                                      Reference = myGroup.Key.Reference,
                                      SellOrderId = myGroup.Key.SellOrderId,
                                      DocId = myGroup.Key.DocId,
                                      DocName = "فاتورة عميل",
                                      DocType = 8,
                                      TotalValue = ((Decimal?)myGroup.Sum(x => x.invoiceDetail.NetValue) ?? (Decimal?)0.0),
                                      ItemCount = myGroup.Count()
                                  };

                var myInvoiceJoin = invoiceJoin.ToList().Where(x => invoiceIds.All(s => s.DocId != x.DocId)).ToList();


                var returnJoin = from sellOrder in _sellOrderHeaderService.GetAll().AsQueryable()
                                 join returnHeader in _stockOutReturnHeaderService.GetAll().AsQueryable() on sellOrder.BaseId equals returnHeader.OrderId
                                 join returnDetail in _stockOutReturnDetailService.GetAll().AsQueryable() on returnHeader.BaseId equals returnDetail.StockOutReturnHeaderId
                                 join branch in _branchService.GetAll().AsQueryable() on returnHeader.BranchId equals branch.BaseId
                                 where sellOrder.BaseId == sellOrderId && branch.BranchClassificationId != 2
                                 group new { sellOrder, returnHeader, returnDetail } by new { SellOrderId = sellOrder.BaseId, returnHeader.Remarks, returnHeader.Reference, DocId = returnHeader.BaseId, SellOrderReceiptId = sellOrder.ReceiptId, DocReceiptId = returnHeader.ReceiptId } into myGroup
                                 select new ClaimReturnInvoiceDto
                                 {
                                     DocReceiptId = myGroup.Key.DocReceiptId,
                                     SellOrderReceiptId = myGroup.Key.SellOrderReceiptId,
                                     Remarks = myGroup.Key.Remarks,
                                     Reference = myGroup.Key.Reference,
                                     SellOrderId = myGroup.Key.SellOrderId,
                                     DocId = myGroup.Key.DocId,
                                     DocName = "مرتجع",
                                     DocType = 9,
                                     TotalValue = ((Decimal?)myGroup.Sum(x => x.returnDetail.NetValue) ?? (Decimal?)0.0),
                                     ItemCount = myGroup.Count()
                                 };


                var myReturnJoin = returnJoin.ToList().Where(x => returnIds.All(s => s.DocId != x.DocId)).ToList();

                var myUnion = myInvoiceJoin.Union(myReturnJoin).ToList();

                return myUnion;

            }
        }

        public List<ClientClaimDetailType> GetRequestDetail(int id)
        {
            var data = _requestService.Request_GetRequest(id, 20).ToCollection<ClientClaimDetailType>().ToList();
            var detail = data.Select(x => new ClientClaimDetailType()
            {
                ContentTypeId = x.ContentTypeId,
                DocId = x.DocId,
                SellOrderId = x.SellOrderId,
                TransactionTypeId = x.TransactionTypeId,
                Serial = x.Serial,
                ContentValue = x.ContentValue,
                ItemsCount = x.ItemsCount,
                ItemsValue = x.ItemsValue,
                Remarks = x.Remarks // Get Reference
            }).ToList();
            return detail;
        }
    }
}
