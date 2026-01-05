using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Service.HubStore.Helpers;
namespace Service.HubStore.Services
{
    public class SellOrderDetailsService : BaseService<SellOrderDetails>, ISellOrderDetailsService
    {
        private readonly IMapper _mapper;
        private readonly ISellOrderHeaderService _SellOrderHeaderService;
        private readonly IRequestService _requestService;
        private readonly IItemService _itemService;
        private readonly IPackageService _packageService;
        private readonly IItemPackageService _itemPackageService;
        public SellOrderDetailsService(IRepository<SellOrderDetails> repository, IRequestService requestService, IItemService itemService, IPackageService packageService, IMapper mapper, ISellOrderHeaderService sellOrderHeaderService , IItemPackageService itemPackageService) : base(repository)
        {
            _itemPackageService = itemPackageService;
            _mapper = mapper;
            _SellOrderHeaderService = sellOrderHeaderService;
            _requestService = requestService;
            _itemService = itemService;
            _packageService = packageService;
        }

        public void AddNewDetail(SellOrderRequestVm SellOrderRequestVm, string userName, string ipAddress)
        {
            throw new NotImplementedException();
        }

        public SuccessMessageDto AddNewOrder(SellOrderRequestVm SellOrderRequestVm, string userName, string ipAddress)
        {
            throw new NotImplementedException();
        }

        public IQueryable<SellOrderHeader> FindBy(Expression<Func<SellOrderHeader, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        // تم عمل كومت بسبب عدم استخدامها في اي مكان
        //public List<SellOrderDetailsVm> GetAllSellOrderDetails()
        //{
        //    var Details = _repository.GetAll().AsQueryable().Select(x => new SellOrderDetailsVm
        //    {
        //        AddedDiscountValue = x.AddedDiscountValue == null ? 0 : x.AddedDiscountValue,
        //        MainDiscountValue = x.MainDiscountValue == null ? 0 : x.MainDiscountValue,
        //        BonusQuantity = x.BonusQuantity,
        //        InQuantity = x.InQuantity,
        //        InQuantityBonus = x.InQuantityBonus,
        //        ItemId = x.ItemId,
        //        MainDiscountPercent = x.MainDiscountPercent,
        //        NetValue = x.NetValue,
        //        //PackageId = x.PackageId, //--------->>> fuck area
        //        Price = x.Price,
        //        Quantity = x.Quantity,
        //        RemarksArab = x.RemarksArab,
        //        RemarksEng = x.RemarksEng,
        //        SellOrderId = x.SellOrderId,
        //        TotalValue = x.TotalValue,
        //        VatValue = x.VatValue,
        //    }).ToList();


        //    return Details;
        //}

        public List<SellOrderDetailsDto> GetRequestDetails(int id)
        {
            var details = _requestService.Request_GetRequest(id, 12).ToCollection<SellOrderDetailsDto>().ToList();
            var itemsIds = details.Select(x => x.ItemId).ToList();
            var Details = (
                from order in details
                from item in _itemService.GetAll().AsQueryable().Where(x => itemsIds.Contains(x.BaseId) && x.BaseId == order.ItemId)
                from itemPackage in _itemPackageService.GetAll().AsQueryable().Where(x => x.BaseId == order.ItemPackageId).DefaultIfEmpty()
                from package in _packageService.GetAll().AsQueryable().Where(x => x.BaseId == itemPackage.PackageId).DefaultIfEmpty()
                select new SellOrderDetailsDto
                           {
                               AddedDiscountPercent = order.AddedDiscountPercent,
                               ItemId = order.ItemId,
                               ItemPackageId = order.ItemPackageId, //---->>> area
                               AddedDiscountValue = order.AddedDiscountValue,
                               BonusQuantity = order.BonusQuantity,
                               InQuantity = order.InQuantity,
                               InQuantityBonus = order.InQuantityBonus,
                               MainDiscountPercent = order.MainDiscountPercent,
                               MainDiscountValue = order.MainDiscountValue,
                               NetValue = order.NetValue,
                               Price = order.Price,
                               Quantity = order.Quantity,
                               RemarksArab = order.RemarksArab,
                               RemarksEng = order.RemarksEng,
                               Serial = order.Serial,
                               TotalValue = order.TotalValue,
                               VatValue = order.VatValue,
                               ItemName = item.NameArab,
                               ItemNameEng = item.NameEng,
                               PackageName = package.NameArab //---->>> area
                           }).ToList();
            return Details;
        }

        public void Insert(SellOrderHeader entity)
        {
            throw new NotImplementedException();
        }

        public void RemoveRange(IEnumerable<SellOrderHeader> entities)
        {
            throw new NotImplementedException();
        }

        public List<SellOrderDetailsVm> SellOrderPrevDiscounts(int ItemId, int ClientId)
        {

            var Data = (from sellHeader in _SellOrderHeaderService.GetAll().AsQueryable().Where(x => x.ClientId == ClientId)
                        join sellDetail in _repository.GetAll().AsQueryable().Where(x => x.ItemId == ItemId) on sellHeader.BaseId equals sellDetail.SellOrderId
                        join item in _itemService.GetAll().AsQueryable() on sellDetail.ItemId equals item.BaseId
                        join itemPackage in _itemPackageService.GetAll().AsQueryable() on sellDetail.ItemPackageId equals itemPackage.BaseId
                        join package in _packageService.GetAll().AsQueryable() on itemPackage.PackageId equals package.BaseId //--------->>> fuck area
                        select new SellOrderDetailsVm
                        {

                            DocDate = sellHeader.DocDate,
                            AddedDiscountPercent = sellDetail.AddedDiscountPercent,
                            BonusQuantity = sellDetail.BonusQuantity,
                            InQuantity = sellDetail.InQuantity,
                            InQuantityBonus = sellDetail.InQuantityBonus,
                            ItemId = sellDetail.ItemId,
                            ItemName = item.NameArab,
                            ItemNameEng = item.NameEng,
                            ItemPackageId = sellDetail.ItemPackageId, //--------->>> fuck area
                            PackageName = package.NameArab, //--------->>> fuck area
                            MainDiscountPercent = sellDetail.MainDiscountPercent,
                            NetValue = sellDetail.NetValue,
                            Price = sellDetail.Price,
                            TotalValue = sellDetail.TotalValue,
                            Quantity = sellDetail.Quantity,
                            VatValue = sellDetail.VatValue,
                            RemarksArab = sellDetail.RemarksArab,
                            SellOrderId = sellDetail.SellOrderId,


                        }).OrderByDescending(x => x.DocDate).ToList();

            return Data;

        }

        public void Update(SellOrderHeader entity)
        {
            throw new NotImplementedException();
        }


    }
}
