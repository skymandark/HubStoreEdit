using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.HubStore.Services
{
    public class StockOutReviewService : BaseService<StockOutReview>, IStockOutReviewService
    {
        private readonly IStockOutHeaderService _stockOutHeaderService;
        private readonly IStockOutDetailService _stockOutDetailService;
        private readonly IItemService _itemService;
        public StockOutReviewService(IRepository<StockOutReview> repository, IItemService itemService, IStockOutDetailService stockOutDetailService, IStockOutHeaderService stockOutHeaderService) : base(repository)
        {
            _itemService = itemService;
            _stockOutDetailService = stockOutDetailService;
            _stockOutHeaderService = stockOutHeaderService;
        }

        public SuccessMessageDto AddStockOutCompares(string userId, string userName, string iPAddress, List<StockOutCompare> stockOutReviews)
        {
            var successModel = new SuccessMessageDto();


            //Check if there are records on this StockOutHeaderId then delete the range
            var stockOutHeadersInDb = _repository.GetAll().AsQueryable().Where(x => x.StockOutHeaderId == stockOutReviews.Select(c => c.StockOutHeaderId).FirstOrDefault()).ToList();

            if (stockOutHeadersInDb.Count > 0)
            {
                _repository.DeleteRange(stockOutHeadersInDb);
                _repository.SaveChanges();
            }



            foreach (var item in stockOutReviews)
            {
                var model = new StockOutReview
                {
                    BaseId = _repository.GetMaxId(),
                    ActionDate = DateTime.Now,
                    ActionType = "I",
                    AddedDiscountPercent = item.AddedDiscountPercent,
                    AddedDiscountValue = item.AddedDiscountValue,
                    BatchNumber = item.BatchNumber,
                    BonusExpireDate = item.BonusExpireDate,
                    BonusQuantity = item.BonusQuantity,
                    ConsumerPrice = item.ConsumerPrice,
                    CostPrice = item.CostPrice,
                    DocHeaderId = null,
                    ExpireDate = item.ExpireDate,
                    Hide = false,
                    ItemId = item.ItemId,
                    MainDiscountPercent = item.MainDiscountPercent,
                    MainDiscountValue = item.MainDiscountValue,
                    NetValue = item.NetValue,
                    PackageId = item.PackageId,
                    Price = item.Price,
                    Quantity = Convert.ToInt32(item.Quantity),
                    RemarksArab = item.RemarksArab,
                    ReviewedQuantity =Convert.ToInt32(item.CompareQuantity),
                    Serial = item.Serial,
                    StockOutHeaderId = item.StockOutHeaderId,
                    TotalPrice = item.TotalPrice,
                    TotalValue = item.TotalValue,
                    VatValue = item.VatValue,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";")
                };

                try
                {
                    _repository.Insert(model);
                    _repository.SaveChanges();
                    successModel.Success = true;
                    successModel.Message = "تم اللإضافة بنجاح";
                }
                catch (Exception)
                {
                    successModel.Success = false;
                    successModel.Message = "حدث خطأ اثناء الإضافة";
                }

            }
            _stockOutHeaderService.UpdateReviewId(stockOutReviews);
            return successModel;
        }


        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public List<StockOutCompare> CheckStockOutWithSellOrderQuantity(int stockOutId)
        //{
        //    var data =
        //        from stockOutHeader in _stockOutHeaderService.GetAll().AsQueryable().Where(x => x.TransactionTypeId == 6)
        //        join stockOut in _stockOutDetailService.GetAll().AsQueryable().Where(x => x.StockOutHeaderId == stockOutId)
        //        on stockOutHeader.BaseId equals stockOut.StockOutHeaderId
        //        join item in _itemService.GetAll().AsQueryable() on stockOut.ItemId equals item.BaseId
        //        join stockOutCompare in _repository.GetAll().AsQueryable().Where(x => x.StockOutHeaderId == stockOutId) on stockOutHeader.BaseId equals stockOutCompare.StockOutHeaderId into res
        //        from result in res.DefaultIfEmpty()
        //        select new StockOutCompare
        //        {
        //            Serial = stockOut.Serial,
        //            ItemId = stockOut.ItemId,
        //            ItemName = item.NameArab,
        //            //PackageId = stockOut.PackageId,  ------------>>> fuck area
        //            Quantity = stockOut.Quantity,
        //            ExternalBarCode = item.ExternalBarCode,
        //            InternalBarCode = item.InternalBarCode,
        //            CompareQuantity = result == null ? 0 : result.ReviewedQuantity,
        //            BatchNumber = stockOut.BatchNumber,
        //            ExpireDate = stockOut.ExpireDate,
        //            AddedDiscountPercent = stockOut.AddedDiscountPercent,
        //            AddedDiscountValue = stockOut.AddedDiscountValue,
        //            BonusExpireDate = stockOut.BonusExpireDate,
        //            BonusQuantity = stockOut.BonusQuantity,
        //            ConsumerPrice = stockOut.ConsumerPrice,
        //            CostPrice = stockOut.CostPrice,
        //            MainDiscountPercent = stockOut.MainDiscountPercent,
        //            MainDiscountValue = stockOut.MainDiscountValue,
        //            NetValue = stockOut.NetValue,
        //            Price = stockOut.Price,
        //            RemarksArab = stockOut.RemarksArab,
        //            TotalPrice = stockOut.TotalPrice,
        //            TotalValue = stockOut.TotalValue,
        //            VatValue = stockOut.VatValue,
        //            StockOutHeaderId = stockOutId,

        //        };
        //    return data.ToList();
        //}
    
    }
}
