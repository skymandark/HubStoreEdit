using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class StockInHeaderBService : BaseService<StockInHeaderB>, IStockInHeaderBService
    {
        public StockInHeaderBService(IRepository<StockInHeaderB> repository) : base(repository)
        {
        }

        public List<StockInBVm> GetStockInHeader()
        {
            var stockIn = _repository.GetAll().AsQueryable().Where(w => w.IsDeleted == false).Select(x => new StockInBVm()
            {
                BaseId = x.BaseId,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier.Name_Arab,
                BranchId = x.BranchId,
                BranchName = x.Branch.Name_Arab,
                DocDate = x.DocDate,
                EntryDate = x.EntryDate,
                PurchaseOrderId = x.PurchaseOrderId,
            }).ToList();
            return stockIn;
        }
    }
}
