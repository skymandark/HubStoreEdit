using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using Newtonsoft.Json;
using PowerfulExtensions.Linq;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class StockOutReturnDetailService : BaseService<StockOutReturnDetail>, IStockOutReturnDetailService
    {
        private readonly ISellOrderDetailsService _sellOrderDetailsService;
        private readonly IStockOutReturnHeaderService _stockOutReturnHeaderService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IRequestService _requestService;
        private readonly ISellOrderHeaderService _sellOrderHeaderService;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;
        private readonly ISubItemService _subItemService;
        private readonly IBranchService _branchService;
        private readonly IItemPackageService _itemPackageService;

        public StockOutReturnDetailService(IRepository<StockOutReturnDetail> repository, ISellOrderDetailsService sellOrderDetailsService, IStockOutReturnHeaderService stockOutReturnHeaderService, IItemService itemService, IPackageService packageService, IStockOutHeaderService stockOutHeaderService, IStockOutDetailService stockOutDetailService, IRequestService requestService, ISubItemService subItemService, IMainItemService mainItemService, ISectionService sectionService, ISellOrderHeaderService sellOrderHeaderService, IBranchService branchService , IItemPackageService itemPackageService) : base(repository)
        {
            _itemPackageService = itemPackageService;
            _branchService = branchService;
            _subItemService = subItemService;
            _mainItemService = mainItemService;
            _sectionService = sectionService;
            _sellOrderDetailsService = sellOrderDetailsService;
            _stockOutReturnHeaderService = stockOutReturnHeaderService;
            _itemService = itemService;
            _packageService = packageService;
            _stockOutHeaderService = stockOutHeaderService;
            _stockOutDetailService = stockOutDetailService;
            _requestService = requestService;
            _sellOrderHeaderService = sellOrderHeaderService;
        }

        public List<StockOutDetailDto> GetSoDetailForReturn(int orderId, string userId)
        {
            var requestHeaders = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 21 && x.Status == 35 && x.UserId == userId && x.RequestDefId == 13)
                .Select(s => new { RequestId = s.RequestId }).Distinct().ToList();

            var requestDetailList = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 21 && x.Status == 35 && x.UserId == userId && x.RequestDefId == 14).ToList();

            var myRequestDetails = requestDetailList.Where(w => requestHeaders.Any(x => x.RequestId == w.RequestId)).Select(s => s.RequestContent).ToList();

            var models = new List<StockOutReturnDetailTypeVm>();
            if (myRequestDetails.Any())
            {
                string delimiter = ",";
                var myRequests = myRequestDetails.Aggregate((i, j) => i + delimiter + j);

                models = JsonConvert.DeserializeObject<IEnumerable<StockOutReturnDetailTypeVm>>("[" + myRequests + "]").ToList();
            }

            var itemIdList = _sellOrderDetailsService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == orderId).Select(x => x.ItemId).ToList();

            //var packageIdList = _sellOrderDetailsService.GetAll().AsQueryable()
            //    .Where(x => x.SellOrderId == orderId).Select(x => x.PackageId).ToList(); //----------->>> fuck area

            var itemList = _itemService.GetAll().AsQueryable().Where(x => itemIdList.Contains(x.BaseId)).AsEnumerable();
            //var packageList = _packageService.GetAll().AsQueryable().Where(x => packageIdList.Contains(x.BaseId)).AsEnumerable(); //----------->>> fuck area


            var dateFromDb = from so in _sellOrderDetailsService.GetAll().AsEnumerable()
                             join prevRequest in models on so.ItemId equals prevRequest.ItemId into prevRequestList
                             from prevRequest in prevRequestList.DefaultIfEmpty()
                             join myItem in itemList on so.ItemId equals myItem.BaseId
                             join itemPackage in _itemPackageService.GetAll().AsQueryable() on so.ItemPackageId equals itemPackage.BaseId
                             join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId //----------->>> fuck area
                             join stockOut in _stockOutDetailService.GetAll().AsEnumerable() on so.ItemId
                                 equals stockOut.ItemId into stockOutDetail
                             from stockOut in stockOutDetail.DefaultIfEmpty()
                             join returnSo in _repository.GetAll().AsEnumerable() on
                                 so.ItemId equals returnSo.ItemId into returnSoDetail
                             from returnSo in returnSoDetail.DefaultIfEmpty()
                             where so.SellOrderId == orderId
                             group new { so, stockOut, returnSo, myItem, itemPackage , prevRequest , package } //----------->>> fuck area
                             by new
                             {
                                 so.ItemId,
                                 so.SellOrderId,
                                 so.ItemPackageId, //----------->>> fuck area
                                 PackageName = package.NameArab,
                                 so.Quantity,
                                 so.NetValue,
                                 so.VatValue,
                                 so.TotalValue
                             }
                into soGroup
                             select soGroup;

            var stockOutHeader = _stockOutHeaderService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == orderId).Select(x => new { BaseId = x.BaseId }).ToList();

            var stockOutReturnHeader = _stockOutReturnHeaderService.GetAll().AsQueryable()
                .Where(x => x.OrderId == orderId).Select(x => new { BaseId = x.BaseId }).ToList();


            var modelList = new List<StockOutDetailDto>();

            foreach (var item in dateFromDb)
            {
                var model = new StockOutDetailDto();
                model.ItemId = item.Key.ItemId;
                model.SellOrderQuantity = item.Key.Quantity;
                model.ItemName = item.Select(x => x.myItem.NameArab).FirstOrDefault();
                model.ItemNameEng = item.Select(x => x.myItem.NameEng).FirstOrDefault();
                model.StockOutReturnHeaderId = item.Key.SellOrderId;

                var prevRequestQty = item.Select(x => x.prevRequest).FirstOrDefault() != null ? item.Where(x => x.prevRequest.ItemId == model.ItemId).Select(s => s.prevRequest.Quantity).Distinct().Sum() : 0;

                var stockOutQuantitySum = item.Select(x => x.stockOut).FirstOrDefault() == null ? 0 : item.Select(x => x.stockOut).Distinct(x => x.StockOutHeaderId).Where(a => stockOutHeader.Any(a2 => a2.BaseId == a.StockOutHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.StockOutQuantity = stockOutQuantitySum;

                var previousQuantitySum = item.Select(x => x.returnSo).FirstOrDefault() == null ? 0 : item.Select(x => x.returnSo).Distinct(x => x.StockOutReturnHeaderId).Where(a => stockOutReturnHeader.Any(a2 => a2.BaseId == a.StockOutReturnHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.PreviousQuantity = previousQuantitySum;
                model.Price = item.Key.NetValue.GetValueOrDefault() / item.Key.Quantity;
                model.Quantity = item.Key.Quantity - stockOutQuantitySum - previousQuantitySum - prevRequestQty;
                model.ItemPackageId = item.Key.ItemPackageId; //----------->>> fuck area
                model.PackageName = item.Key.PackageName;
                model.Value = item.Key.TotalValue;
                model.RequestPendingQuantity = prevRequestQty;
                if (model.Quantity > 0)
                {
                    modelList.Add(model);
                }
            }

            return modelList.ToList();
        }

        public List<StockOutDetailDto> GetSoDetailForEditReturn(int orderId, int requestId, string userId)
        {
            var requestHeaders = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 21 && x.Status == 35 && x.UserId == userId && x.RequestDefId == 13)
                .Select(s => new { RequestId = s.RequestId }).Distinct().ToList();

            var requestDetailList = _requestService.GetAll().AsQueryable()
                .Where(x => x.Step == 21 && x.Status == 35 && x.UserId == userId && x.RequestDefId == 14).ToList();

            var myRequestDetails = requestDetailList.Where(w => requestHeaders.Any(x => x.RequestId == w.RequestId)).Select(s => s.RequestContent).ToList();

            var models = new List<StockOutReturnDetailTypeVm>();
            if (myRequestDetails.Any())
            {
                string delimiter = ",";
                var myRequests = myRequestDetails.Aggregate((i, j) => i + delimiter + j);

                models = JsonConvert.DeserializeObject<IEnumerable<StockOutReturnDetailTypeVm>>("[" + myRequests + "]").ToList();
            }


            var itemIdList = _sellOrderDetailsService.GetAll().AsQueryable()
                 .Where(x => x.SellOrderId == orderId).Select(x => x.ItemId).ToList();

            var requestDetails = _requestService.Request_GetRequest(requestId, 14).ToCollection<StockOutReturnDetailVm>().ToList();

            //var packageIdList = _sellOrderDetailsService.GetAll().AsQueryable()
            //    .Where(x => x.SellOrderId == orderId).Select(x => x.PackageId).ToList(); //----------->>> fuck area

            var itemList = _itemService.GetAll().AsQueryable().Where(x => itemIdList.Contains(x.BaseId)).AsEnumerable();
            //var packageList = _packageService.GetAll().AsQueryable().Where(x => packageIdList.Contains(x.BaseId)).AsEnumerable(); //----------->>> fuck area


            var dateFromDb = from so in _sellOrderDetailsService.GetAll().AsEnumerable()
                             join prevRequest in models on so.ItemId equals prevRequest.ItemId into prevRequestList
                             from prevRequest in prevRequestList.DefaultIfEmpty()
                             join request in requestDetails on so.ItemId equals request.ItemId into myRequest
                             from request in myRequest.DefaultIfEmpty()
                             join myItem in itemList on so.ItemId equals myItem.BaseId
                             join itemPackage in _itemPackageService.GetAll().AsQueryable() on so.ItemPackageId equals itemPackage.BaseId
                             join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId //----------->>> fuck area
                             join stockOut in _stockOutDetailService.GetAll().AsEnumerable() on so.ItemId
                                 equals stockOut.ItemId into stockOutDetail
                             from stockOut in stockOutDetail.DefaultIfEmpty()
                             join returnSo in _repository.GetAll().AsEnumerable() on
                                 so.ItemId equals returnSo.ItemId into returnSoDetail
                             from returnSo in returnSoDetail.DefaultIfEmpty()
                             where so.SellOrderId == orderId
                             group new { so, stockOut, returnSo, myItem, package, itemPackage , request, prevRequest } //----------->>> fuck area
                             by new
                             {
                                 so.ItemId,
                                 so.SellOrderId,
                                 so.ItemPackageId, //----------->>> fuck area
                                 PackageName = package.NameArab,
                                 so.Quantity,
                                 so.NetValue,
                                 so.VatValue,
                                 so.TotalValue
                             }
                into soGroup
                             select soGroup;

            var stockOutHeader = _stockOutHeaderService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == orderId).Select(x => new { BaseId = x.BaseId }).ToList();

            var stockOutReturnHeader = _stockOutReturnHeaderService.GetAll().AsQueryable()
                .Where(x => x.OrderId == orderId).Select(x => new { BaseId = x.BaseId }).ToList();


            var modelList = new List<StockOutDetailDto>();

            foreach (var item in dateFromDb)
            {
                var model = new StockOutDetailDto();
                model.ItemId = item.Key.ItemId;
                model.SellOrderQuantity = item.Key.Quantity;
                model.ItemName = item.Select(x => x.myItem.NameArab).FirstOrDefault();
                model.ItemNameEng = item.Select(x => x.myItem.NameEng).FirstOrDefault();
                model.StockOutReturnHeaderId = item.Key.SellOrderId;

                var prevRequestQty = item.Select(x => x.prevRequest).FirstOrDefault() != null ? item.Where(x => x.prevRequest.ItemId == model.ItemId).Select(s => s.prevRequest.Quantity).Distinct().Sum() : 0;


                var stockOutQuantitySum = item.Select(x => x.stockOut).FirstOrDefault() == null ? 0 : item.Select(x => x.stockOut).Distinct(x => x.StockOutHeaderId).Where(a => stockOutHeader.Any(a2 => a2.BaseId == a.StockOutHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.StockOutQuantity = stockOutQuantitySum;

                var previousQuantitySum = item.Select(x => x.returnSo).FirstOrDefault() == null ? 0 : item.Select(x => x.returnSo).Distinct(x => x.StockOutReturnHeaderId).Where(a => stockOutReturnHeader.Any(a2 => a2.BaseId == a.StockOutReturnHeaderId) && a.ItemId == model.ItemId).Select(w => w.Quantity).Sum();
                model.PreviousQuantity = previousQuantitySum;
                model.Price = item.Key.NetValue.GetValueOrDefault() / item.Key.Quantity;
                model.Quantity = item.Select(x => x.request).FirstOrDefault() == null ? item.Key.Quantity - stockOutQuantitySum - previousQuantitySum - prevRequestQty : item.Select(x => x.request.Quantity).FirstOrDefault();
                model.ItemPackageId = item.Key.ItemPackageId; //----------->>> fuck area
                model.PackageName = item.Key.PackageName; //----------->>> fuck area
                model.Value = item.Key.TotalValue;
                model.RequestPendingQuantity = prevRequestQty;
                if (model.Quantity > 0)
                {
                    modelList.Add(model);
                }
            }

            return modelList.ToList();
        }


        public List<StockOutDetailForStockOutReturnVm> GetStockOutForNewStockOutReturn(int clientId, int sellOrderId)
        {
            var DetailedList = from stockOutHead in _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.SellOrderId == sellOrderId && x.ClientId == clientId)
                               join stockOutDetail in _stockOutDetailService.GetAll().AsQueryable() on stockOutHead.BaseId equals stockOutDetail.StockOutHeaderId
                               join item in _itemService.GetAll().AsQueryable() on stockOutDetail.ItemId equals item.BaseId
                               join itemPackage in _itemPackageService.GetAll().AsQueryable() on stockOutDetail.ItemPackageId equals itemPackage.BaseId
                               join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId  //---------->>> fuck area
                               join returnDetail in (from r in _repository.GetAll().AsQueryable() group r by new { r.StockOutHeaderId, r.ItemId, r.ExpireDate } into g select new { g.Key.ItemId, g.Key.StockOutHeaderId, g.Key.ExpireDate, Quantity = g.Sum(x => x.Quantity) ?? 0 }) on new { StoId = (int)stockOutDetail.StockOutHeaderId, stockOutDetail.ExpireDate, stockOutDetail.ItemId } equals new { StoId = (int)returnDetail.StockOutHeaderId, returnDetail.ExpireDate, returnDetail.ItemId } into returnDetailList
                               from returnDetail in returnDetailList.DefaultIfEmpty()
                               join branch in _branchService.GetAll().AsQueryable() on stockOutHead.BranchId equals branch.BaseId
                               select new StockOutDetailForStockOutReturnVm
                               {
                                   StockOutReceiptId = stockOutHead.ReceiptId,
                                   StockOutHeaderId = stockOutDetail.StockOutHeaderId,
                                   BonusQuantity = stockOutDetail.BonusQuantity.GetValueOrDefault(),
                                   ExpireDate = stockOutDetail.ExpireDate,
                                   ItemName = item.NameArab,
                                   ItemNameEng = item.NameEng,
                                   PackageName = package.NameArab, //---------->>> fuck area
                                   Price = stockOutDetail.Price,
                                   Quantity = stockOutDetail.Quantity - (returnDetail == null ? 0 : returnDetail.Quantity),
                                   ItemId = stockOutDetail.ItemId,
                                   BatchNumber = stockOutDetail.BatchNumber,
                                   ItemPackageId = stockOutDetail.ItemPackageId, //---------->>> fuck area
                                   StockOutQuantity = stockOutDetail.Quantity,
                                   PreviousQuantity = returnDetail == null ? 0 : returnDetail.Quantity,
                                   AddedDiscountPercent = stockOutDetail.AddedDiscountPercent,
                                   ConsumerPrice = stockOutDetail.ConsumerPrice,
                                   DiscountPercent = stockOutDetail.MainDiscountPercent,
                                   NoVat = branch.BranchClassificationId == 2 ? true : item.NoVat.GetValueOrDefault(),
                                   AddedDiscountValue = stockOutDetail.AddedDiscountValue,
                                   DiscountValue = stockOutDetail.MainDiscountValue,
                                   NetValue = stockOutDetail.NetValue,
                                   TotalPrice = stockOutDetail.TotalPrice,
                                   TotalValue = stockOutDetail.TotalValue,
                                   VatValue = stockOutDetail.VatValue,
                                   CostPrice = stockOutDetail.CostPrice
                               };
            return DetailedList.ToList();
        }



        public List<StockOutReturnDetailVm> GetStockOutReturnRequestDetails(int id)
        {
            //var header = _stockOutReturnHeaderService.GetRequestHeader(id);
            var request = _requestService.Request_GetRequest(id, 14).ToCollection<StockOutReturnDetailVm>().ToList();
            var itemsIds = request.Select(x => x.ItemId).Distinct().ToList();
            var stockOutIds = request.Select(x => x.StockOutHeaderId).Distinct().ToList();
            var details = (

                from stockOutH in _stockOutHeaderService.GetAll().AsQueryable().Where(x => stockOutIds.Contains(x.BaseId))
                join
branch in _branchService.GetAll().AsQueryable() on stockOutH.BranchId equals branch.BaseId
                join
                             stockOut in _stockOutDetailService.GetAll().AsQueryable().Where(so => stockOutIds.Contains(so.StockOutHeaderId)
                            && itemsIds.Contains(so.ItemId)) on stockOutH.BaseId equals stockOut.StockOutHeaderId
                join returnDetail in (from r in _repository.GetAll().AsQueryable() group r by new { r.StockOutHeaderId, r.ItemId, r.ExpireDate } into g select new { g.Key.ItemId, g.Key.StockOutHeaderId, g.Key.ExpireDate, Quantity = g.Sum(x => x.Quantity ?? 0) }) on new { stoId = (int)stockOut.StockOutHeaderId, stockOut.ExpireDate, stockOut.ItemId } equals new { stoId = (int)returnDetail.StockOutHeaderId, returnDetail.ExpireDate, returnDetail.ItemId } into returnDetailList
                from returnDetail in returnDetailList.DefaultIfEmpty()
                select new StockOutReturnDetailVm
                {
                    StockOutReceiptId = stockOutH.ReceiptId,
                    StockOutHeaderId = stockOut.StockOutHeaderId,
                    BonusQuantity = stockOut.BonusQuantity,
                    ExpireDate = stockOut.ExpireDate,
                    ItemName = stockOut.Item.NameArab,
                    ItemNameEng = stockOut.Item.NameEng,
                    PackageName = stockOut.ItemPackage.Package.NameArab, //---------->>> fuck area
                    Price = stockOut.Price,
                    Quantity = stockOut.Quantity,
                    ItemId = stockOut.ItemId,
                    BatchNumber = stockOut.BatchNumber,
                    ItemPackageId = stockOut.ItemPackageId, //---------->>> fuck area
                    StockOutQuantity = stockOut.Quantity,
                    PreviousQuantity = returnDetail == null ? 0 : returnDetail.Quantity,
                    ConsumerPrice = stockOut.ConsumerPrice,
                    NoVat = branch.BranchClassificationId == 2 ? true : false,
                    DiscountPercent = stockOut.MainDiscountPercent,
                    AddedDiscountPercent = stockOut.AddedDiscountPercent

                }).ToList();


            var d = from req in request
                    join det in details.AsEnumerable() on new { req.StockOutHeaderId, req.ItemId, req.ExpireDate } equals new { det.StockOutHeaderId, det.ItemId, det.ExpireDate }

                    select new StockOutReturnDetailVm
                    {
                        StockOutReceiptId = det.StockOutReceiptId,
                        StockOutHeaderId = det.StockOutHeaderId,
                        BonusQuantity = det.BonusQuantity,
                        ExpireDate = det.ExpireDate,
                        ItemName = det.ItemName,
                        ItemNameEng = det.ItemNameEng,
                        PackageName = det.PackageName,
                        Price = det.Price,
                        Quantity = req.Quantity,
                        ItemId = det.ItemId,
                        BatchNumber = det.BatchNumber,
                        ItemPackageId = det.ItemPackageId,
                        StockOutQuantity = det.StockOutQuantity,
                        PreviousQuantity = det.PreviousQuantity ?? 0,
                        ConsumerPrice = det.ConsumerPrice,
                        NoVat = det.NoVat,
                        DiscountPercent = det.DiscountPercent,
                        AddedDiscountPercent = det.AddedDiscountPercent
                    };



            return d.ToList();
        }

        public bool IsSoReceivedCompleted(int sellOrderId)
        {
            var sellOrderQuantity = _sellOrderDetailsService.GetAll().AsQueryable()
                .Where(x => x.SellOrderId == sellOrderId).Select(s => s.Quantity).Sum();


            var stockOut =
                 from sOutHeader in _stockOutHeaderService.GetAll().AsQueryable()
                    .Where(x => x.SellOrderId == sellOrderId)
                 join sOutDetail in _stockOutDetailService.GetAll().AsQueryable() on sOutHeader.BaseId equals sOutDetail.StockOutHeaderId
                 group new { sOutDetail } by new { sOutHeader.SellOrderId }
                into g
                 select new
                 {
                     StockOutQuantity = g.Sum(x => x.sOutDetail.Quantity)
                 };


            //var data = from soHeader in _sellOrderHeaderService.GetAll().AsQueryable()
            //           join sOutHeader in _stockOutHeaderService.GetAll().AsQueryable() on soHeader.BaseId equals sOutHeader.SellOrderId into sOutHeaderList
            //           from sOutHeader in sOutHeaderList.DefaultIfEmpty()
            //           join sOutDetail in _stockOutDetailService.GetAll().AsQueryable() on sOutHeader.BaseId equals sOutDetail.StockOutHeaderId into sOutDetailList
            //           from sOutDetail in sOutDetailList.DefaultIfEmpty()
            //           join soReturnHeader in _stockOutReturnHeaderService.GetAll().AsQueryable() on soHeader.BaseId equals soReturnHeader.OrderId into soReturnHeaderList
            //           from soReturnHeader in soReturnHeaderList.DefaultIfEmpty()
            //           join soReturnDetail in _repository.GetAll().AsQueryable() on soReturnHeader.BaseId equals soReturnDetail.StockOutReturnHeaderId into soReturnDetailList
            //           from soReturnDetail in soReturnDetailList.DefaultIfEmpty()

            //           where soHeader.BaseId == sellOrderId && soReturnHeader.TransactionTypeId == 6 // TransactionTypeId == 6 من أمر بيع
            //           group new { soHeader, sOutHeader, sOutDetail, soReturnHeader, soReturnDetail } by new { soHeader.BaseId } into myGroup
            //           select new
            //           {
            //               SellOrderId = myGroup.Key.BaseId,
            //               Quantity = myGroup.Sum(x => x.sOutDetail.Quantity) + myGroup.Sum(x => x.soReturnDetail.Quantity.GetValueOrDefault())
            //           };

            var stockOutQuantity = stockOut.Select(x => x.StockOutQuantity).FirstOrDefault();

            if (sellOrderQuantity == stockOutQuantity)
            {
                return true;
            }
            else
            {
                return false;
            }
        }






    }
}

