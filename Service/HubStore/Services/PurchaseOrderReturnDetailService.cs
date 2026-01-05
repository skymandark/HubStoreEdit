using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore.Internal;
using PowerfulExtensions.Linq;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class PurchaseOrderReturnDetailService : BaseService<PurchaseOrderReturnDetail>, IPurchaseOrderReturnDetailService
    {
        private readonly IItemService _itemServcie;
        private readonly IPackageService _packageService;
        public PurchaseOrderReturnDetailService(IRepository<PurchaseOrderReturnDetail> repository, IItemService itemService, IPackageService packageService) : base(repository)
        {
            _packageService = packageService;
            _itemServcie = itemService;
        }

        public List<PurchaseOrderReturnDetailVm> GetPoReturnDetails(int id)
        {
            var Data = from PoDetail in _repository.GetAll().AsQueryable().Where(x => x.PoReturnId == id)
                       join item in _itemServcie.GetAll().AsQueryable() on PoDetail.ItemId equals item.BaseId
                       join package in _packageService.GetAll().AsQueryable() on PoDetail.PackageId equals package.BaseId
                       select new PurchaseOrderReturnDetailVm
                       {
                           Serial = PoDetail.Serial,
                           BaseId = PoDetail.BaseId,
                           AddedDiscountValue = PoDetail.AddedDiscountValue,
                           DiscountValue = PoDetail.DiscountValue,
                           ConsumerPrice = PoDetail.ConsumerPrice,
                           ItemId = PoDetail.ItemId,
                           NetValue = PoDetail.NetValue,
                           PackageId = PoDetail.PackageId,
                           Quantity = PoDetail.Quantity,
                           ItemName = item.NameArab,
                           PackageName =package.NameArab,
                           PoReturnId=PoDetail.PoReturnId,
                           TotalValue = PoDetail.TotalValue,
                           VatValue = PoDetail.VatValue
                       };

            return Data.ToList();
        }
    }
}
