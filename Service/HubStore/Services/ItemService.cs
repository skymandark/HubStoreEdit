using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Service.HubStore.Services
{
    public class ItemService : BaseService<Item>, IItemService
    {
        private readonly IMapper _mapper;
        private readonly IItemFlagsService _itemFlagsService;
        private readonly IActiveIngredientService _activeIngredientService;
        private readonly IItemActiveingredService _itemActiveingredService;
        private readonly IMedicineFormService _medicineFormService;
        private readonly IItemPackageService _itemPackageService;

        public ItemService(IRepository<Item> repository, IMapper mapper, IMedicineFormService medicineFormService,IItemPackageService itemPackageService, IItemFlagsService itemFlagsService, IActiveIngredientService activeIngredientService, IItemActiveingredService itemActiveingredService) : base(repository)

        {
            _medicineFormService = medicineFormService;
            _itemActiveingredService = itemActiveingredService;
            _activeIngredientService = activeIngredientService;
            _mapper = mapper;
            _itemFlagsService = itemFlagsService;
            _itemPackageService = itemPackageService;
        }

        public IQueryable<ItemVm> GetAllItems()
        {
            var mainItems = _repository.GetAll().AsQueryable().Select(x => new ItemVm()
            {
                BaseId = x.BaseId,
                MainItemName = x.MainItem.MainItemName,
                SubItemName = x.SubItem.SubItemName,
                ActiveIngredientConcentrate = x.ActiveIngredientConcentrate,
                BuyMainPackageName = x.BuyMainPackage.NameArab,
                BuySubPackageCount = x.BuySubPackageCount,
                BuySubPackageName = x.BuySubPackage.NameArab,
                MedicineFormName = x.MedicineForm.NameArab,
                NameArab = x.NameArab,
                NameEng = x.NameEng,
                Notes = x.Notes,
                SectionName = x.Section.SectionName,
                ScientificGroupName = x.ScientificGroup.NameArab,
                Caution = x.Caution,
                BuyTradeTypeName = x.BuyTradeType.NameArab,
                SellMainPackageName = x.SellMainPackage.NameArab,
                SellSubPackageCount = x.SellSubPackageCount,
                SellSubPackageName = x.SellSubPackage.NameArab,
                Locked = x.Locked,
                SellTradeTypeName = x.SellTradeType.NameArab,
                StockAccount = x.StockAccount,
                TotalCost = x.TotalCost,
                TradeAccount = x.TradeAccount,
                UnitPrice = x.UnitPrice,
                VatAccount = x.VatAccount,
                NoVat = x.NoVat,
                VendorName = x.Vendor.NameArab,
                BasicPrice = x.BasicPrice,
                ExternalBarCode = x.ExternalBarCode,
                AskQuantity = x.AskQuantity,
                CostWithoutVat = x.CostWithoutVat,
                HowToUseName = x.HowToUse.NameArab,
                InternalBarCode = x.InternalBarCode,
                MaxQuantity = x.MaxQuantity,
                ProfitAmount = x.ProfitAmount,
                SafeQuantity = x.SafeQuantity,
                CustomerPrice = x.CustomerPrice,
                AverageQuantityPeriodDays = x.AverageQuantityPeriodDays,
                MainDiscount = x.MainDiscount,
                MinQuantity = x.MinQuantity,
                CoverageDays = x.CoverageDays,
                NoReplenishment = x.NoReplenishment,
                OrderMaxQuantity = x.OrderMaxQuantity,
                OrderMinQuantity = x.OrderMinQuantity,
                BuySubPackageId = x.BuySubPackageId.GetValueOrDefault(),
                QuotaQuantity = x.QuotaQuantity,
                IsExpired = x.IsExpired,
                IsBatched = x.IsBatched
            });
            return mainItems;
        }

        public IQueryable<ItemVm> GetItemsBasics()
        {
            var items = _repository.GetAll().AsQueryable().Select(x => new ItemVm()
            {
                BaseId = x.BaseId,
                MainItemName = x.MainItem.MainItemName,
                SubItemName = x.SubItem.SubItemName,
                NameArab = x.NameArab,
                NameEng = x.NameEng,
                SectionName = x.Section.SectionName,
                CustomerPrice = x.CustomerPrice
            });
            return items;
        }

        public List<ItemVm> GetItemsForIndex()
        {
            var mainItems = _repository.GetAll().AsQueryable().Select(x => new ItemVm()
            {
                BaseId = x.BaseId,
                //ActiveIngredientName = x.ActiveIngredient.ActiveIngredientName,
                NameArab = x.NameArab,
                NameEng = x.NameEng,
                ScientificGroupName = x.ScientificGroup.NameArab,
                Locked = x.Locked,
                SectionName = x.Section.SectionName,
                MainItemName = x.MainItem.MainItemName,
                SubItemName = x.SubItem.SubItemName,
                NoVat = x.NoVat,
                MinQuantity = x.MinQuantity,
                CoverageDays = x.CoverageDays,
                NoReplenishment = x.NoReplenishment,
                OrderMaxQuantity = x.OrderMaxQuantity,
                OrderMinQuantity = x.OrderMinQuantity,
                QuotaQuantity = x.QuotaQuantity,
                IsExpired = x.IsExpired,
                IsBatched = x.IsBatched
            }).ToList();
            return mainItems;
        }

        public SuccessMessageDto AddNewItem(ItemVm itemVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;
            var itemModel = new Item();
            if (itemVm.Item.BaseId == 0)
            {
                var NameArabFound = _repository.GetAll().AsQueryable().Where(x => x.NameArab.Replace(" ", "") == itemVm.Item.NameArab.ToUpper().Trim().Replace(" ", "")).FirstOrDefault();
                var NameEngFound = _repository.GetAll().AsQueryable().Where(x => x.NameEng.Replace(" ", "") == itemVm.Item.NameEng.ToUpper().Trim().Replace(" ", "")).FirstOrDefault();

                if (NameArabFound != null)
                {
                    model.Success = false;
                    model.Message = "نأسف اسم الصنف بالعربية مكرر";
                    return model;
                }

                else if (NameEngFound != null)
                {
                    model.Success = false;
                    model.Message = "نأسف اسم الصنف بالإنجليزية مكرر";
                    return model;
                }

                else
                {
                    // For Create
                    itemModel.BaseId = _repository.GetMaxId();
                    itemModel.PackageCount = itemVm.Item.PackageCount;
                    itemModel.HowToUseId = 1;
                    itemModel.SectionId = itemVm.Item.SectionId;
                    itemModel.MainItemId = itemVm.Item.MainItemId;
                    itemModel.SubItemId = 1;
                    itemModel.BuyMainPackageId = itemVm.Item.BuyMainPackageId;
                    itemModel.BuySubPackageId = itemVm.Item.BuySubPackageId;
                    itemModel.BuyTradeTypeId = itemVm.Item.BuyTradeTypeId;
                    itemModel.MedicineFormId = 1;
                    itemModel.Caution = itemVm.Item.Caution;
                    itemModel.SafeQuantity = itemVm.Item.SafeQuantity;
                    itemModel.SellSubPackageCount = itemVm.Item.SellSubPackageCount;
                    itemModel.BuySubPackageCount = itemVm.Item.BuySubPackageCount;
                    itemModel.StockAccount = itemVm.Item.StockAccount;
                    itemModel.ScientificGroupId = 1;
                    itemModel.VendorId = itemVm.Item.VendorId;
                    itemModel.SellMainPackageId = itemVm.Item.SellMainPackageId;
                    itemModel.SellSubPackageId = itemVm.Item.SellSubPackageId;
                    itemModel.SellTradeTypeId = itemVm.Item.SellTradeTypeId;
                    itemModel.MainDiscount = itemVm.Item.MainDiscount;
                    itemModel.MinQuantity = itemVm.Item.MinQuantity;
                    itemModel.CoverageDays = itemVm.Item.CoverageDays;
                    itemModel.NoReplenishment = itemVm.Item.NoReplenishment;
                    itemModel.OrderMaxQuantity = itemVm.Item.OrderMaxQuantity;
                    itemModel.OrderMinQuantity = itemVm.Item.OrderMinQuantity;
                    itemModel.UnitPrice = itemVm.Item.UnitPrice;
                    itemModel.ActiveIngredientConcentrate = itemVm.Item.ActiveIngredientConcentrate;
                    itemModel.AskQuantity = itemVm.Item.AskQuantity;
                    itemModel.BasicPrice = itemVm.Item.BasicPrice;
                    itemModel.CostWithoutVat = itemVm.Item.CostWithoutVat;
                    itemModel.MaxQuantity = itemVm.Item.MaxQuantity;
                    itemModel.AverageQuantityPeriodDays = itemVm.Item.AverageQuantityPeriodDays;
                    itemModel.Locked = itemVm.Item.Locked;
                    itemModel.CustomerPrice = itemVm.Item.CustomerPrice;
                    itemModel.ProfitAmount = itemVm.Item.ProfitAmount;
                    itemModel.NameArab = itemVm.Item.NameArab;
                    itemModel.NameEng = itemVm.Item.NameEng;
                    itemModel.NoVat = itemVm.Item.NoVat;
                    itemModel.VatAccount = itemVm.Item.VatAccount;
                    itemModel.TotalCost = itemVm.Item.TotalCost;
                    itemModel.ExternalBarCode = itemVm.Item.ExternalBarCode;
                    itemModel.InternalBarCode = itemVm.Item.InternalBarCode;
                    itemModel.ImportTypeId = itemVm.Item.ImportTypeId;
                    itemModel.IsUnderSelling = itemVm.Item.IsUnderSelling;
                    itemModel.IsNoStock = itemVm.Item.IsNoStock;
                    itemModel.IsUnTradable = itemVm.Item.IsUnTradable;
                    itemModel.IsDeficient = itemVm.Item.IsDeficient;
                    itemModel.IsFridge = itemVm.Item.IsFridge;
                    itemModel.IsPos = itemVm.Item.IsPos;
                    itemModel.IsOnline = itemVm.Item.IsOnline;
                    itemModel.IsPoints = itemVm.Item.IsPoints;
                    itemModel.IsGifts = itemVm.Item.IsGifts;
                    itemModel.IsExpired = itemVm.Item.IsExpired;
                    itemModel.IsBatched = itemVm.Item.IsBatched;
                    itemModel.QuotaQuantity = itemVm.Item.QuotaQuantity;
                    itemModel.IsPromoted = itemVm.IsPromoted;
                    itemModel.OfferStartDate = itemVm.IsPromoted == true ? itemVm.OfferStartDate : null;
                    itemModel.OfferEndDate = itemVm.IsPromoted == true ? (itemVm.OfferEndedDate == null ? itemVm.OfferEndDate : itemVm.OfferEndedDate) : null;
                    itemModel.OfferEndedDate = itemVm.IsPromoted == true ? itemVm.OfferEndedDate : null;
                    itemModel.LastUpdateDate = DateTime.Now;
                    itemModel.ActionType = "I";
                    itemModel.ActionDate = DateTime.Now;
                    itemModel.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    itemModel.Hide = false;
                    _repository.Insert(itemModel);                   
                    _repository.SaveChanges();
                    var itemPackage = new ItemPackageVm();
                    itemPackage.BaseId = 0;
                    itemPackage.PackageId = itemModel.BuyMainPackageId;
                    itemPackage.ItemId = itemModel.BaseId;
                    itemPackage.PackageCount = 1;
                    itemPackage.LevelId = 1;
                    itemPackage.PackageTransactionTypeId = 1;
                    itemPackage.IsDefault = true;
                    itemPackage.ItemPackageVmList = new List<ItemPackageVm>
                    {
                        itemPackage
                    };
                    
                    _itemPackageService.AddNewItemPackage(itemPackage, userName, ipAddress);
                    model.Message = " تم إضافة الصنف " + itemModel.NameArab + " بنجاح ";
                    model.Success = true;
                    model.BaseId = itemModel.BaseId;
                }
            }
            else
            {

                var NameArabFound = _repository.GetAll().AsQueryable().Where(x => x.NameArab.Replace(" ", "") == itemVm.Item.NameArab.ToUpper().Trim().Replace(" ", "") && x.BaseId != itemVm.Item.BaseId).FirstOrDefault();
                var NameEngFound = _repository.GetAll().AsQueryable().Where(x => x.NameEng.Replace(" ", "") == itemVm.Item.NameEng.ToUpper().Trim().Replace(" ", "") && x.BaseId != itemVm.Item.BaseId).FirstOrDefault();

                if (NameArabFound != null)
                {
                    model.Success = false;
                    model.Message = "نأسف اسم الصنف بالعربية مكرر";
                    return model;
                }

                else if (NameEngFound != null)
                {
                    model.Success = false;
                    model.Message = "نأسف اسم الصنف بالإنجليزية مكرر";
                    return model;
                }

                else
                {
                    // For Update
                    var oldItem = _repository.FindBy(x => x.BaseId == itemVm.Item.BaseId).AsNoTracking().FirstOrDefault();
                    if (oldItem != null)
                    {
                        oldItem.SectionId = itemVm.Item.SectionId;
                        //   oldItem.ActiveIngredientId = itemVm.Item.ActiveIngredientId;
                        oldItem.MainItemId = itemVm.Item.MainItemId;
                        oldItem.SubItemId =1;
                        oldItem.PackageCount = itemVm.Item.PackageCount;
                        oldItem.HowToUseId = 1;
                        oldItem.BuyMainPackageId = itemVm.Item.BuyMainPackageId;
                        oldItem.BuySubPackageId = itemVm.Item.BuySubPackageId;
                        oldItem.BuyTradeTypeId = itemVm.Item.BuyTradeTypeId;
                        oldItem.MedicineFormId = 1;
                        oldItem.Caution = itemVm.Item.Caution;
                        oldItem.SafeQuantity = itemVm.Item.SafeQuantity;
                        oldItem.SellSubPackageCount = itemVm.Item.SellSubPackageCount;
                        oldItem.BuySubPackageCount = itemVm.Item.BuySubPackageCount;
                        oldItem.StockAccount = itemVm.Item.StockAccount;
                        oldItem.ScientificGroupId = 1;
                        oldItem.VendorId = itemVm.Item.VendorId;
                        oldItem.SellMainPackageId = itemVm.Item.SellMainPackageId;
                        oldItem.SellSubPackageId = itemVm.Item.SellSubPackageId;
                        oldItem.SellTradeTypeId = itemVm.Item.SellTradeTypeId;
                        oldItem.MainDiscount = itemVm.Item.MainDiscount;
                        oldItem.MinQuantity = itemVm.Item.MinQuantity;
                        oldItem.CoverageDays = itemVm.Item.CoverageDays;
                        oldItem.NoReplenishment = itemVm.Item.NoReplenishment;
                        oldItem.OrderMaxQuantity = itemVm.Item.OrderMaxQuantity;
                        oldItem.OrderMinQuantity = itemVm.Item.OrderMinQuantity;
                        oldItem.UnitPrice = itemVm.Item.UnitPrice;
                        oldItem.ActiveIngredientConcentrate = itemVm.Item.ActiveIngredientConcentrate;
                        oldItem.AskQuantity = itemVm.Item.AskQuantity;
                        oldItem.BasicPrice = itemVm.Item.BasicPrice;
                        oldItem.CostWithoutVat = itemVm.Item.CostWithoutVat;
                        oldItem.MaxQuantity = itemVm.Item.MaxQuantity;
                        oldItem.AverageQuantityPeriodDays = itemVm.Item.AverageQuantityPeriodDays;
                        oldItem.Locked = itemVm.Item.Locked;
                        oldItem.CustomerPrice = itemVm.Item.CustomerPrice;
                        oldItem.ProfitAmount = itemVm.Item.ProfitAmount;
                        oldItem.NameArab = itemVm.Item.NameArab;
                        oldItem.NameEng = itemVm.Item.NameEng;
                        oldItem.NoVat = itemVm.Item.NoVat;
                        oldItem.VatAccount = itemVm.Item.VatAccount;
                        oldItem.TotalCost = itemVm.Item.TotalCost;
                        oldItem.ExternalBarCode = itemVm.Item.ExternalBarCode;
                        oldItem.InternalBarCode = itemVm.Item.InternalBarCode;
                        oldItem.IsUnderSelling = itemVm.Item.IsUnderSelling;
                        oldItem.IsNoStock = itemVm.Item.IsNoStock;
                        oldItem.IsUnTradable = itemVm.Item.IsUnTradable;
                        oldItem.IsDeficient = itemVm.Item.IsDeficient;
                        oldItem.IsFridge = itemVm.Item.IsFridge;
                        oldItem.IsPos = itemVm.Item.IsPos;
                        oldItem.IsOnline = itemVm.Item.IsOnline;
                        oldItem.IsPoints = itemVm.Item.IsPoints;
                        oldItem.IsGifts = itemVm.Item.IsGifts;
                        oldItem.IsExpired = itemVm.Item.IsExpired;
                        oldItem.IsBatched = itemVm.Item.IsBatched;
                        oldItem.QuotaQuantity = itemVm.Item.QuotaQuantity;
                        itemModel.IsPromoted = itemVm.IsPromoted;
                        itemModel.OfferStartDate = itemVm.IsPromoted == true ? itemVm.OfferStartDate : null;
                        itemModel.OfferEndDate = itemVm.IsPromoted == true ? (itemVm.OfferEndedDate == null ? itemVm.OfferEndDate : itemVm.OfferEndedDate) : null;
                        itemModel.OfferEndedDate = itemVm.IsPromoted == true ? itemVm.OfferEndedDate : null;
                        oldItem.ImportTypeId = itemVm.Item.ImportTypeId;
                        oldItem.LastUpdateDate = DateTime.Now;
                        oldItem.ActionType = "U";
                        oldItem.ActionDate = DateTime.Now;
                        oldItem.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                        _repository.Update(oldItem);
                        _repository.SaveChanges();
                        _itemFlagsService.RemoveRange(_itemFlagsService.FindBy(a => a.ItemId == itemVm.Item.BaseId));
                        model.Message = " تم تعديل الصنف " + oldItem.NameArab + " بنجاح ";
                        model.Success = true;
                        model.BaseId = oldItem.BaseId;
                    }
                }
            }
            return model;
        }

        public IQueryable<ItemPoVm> GetItemForPurchaseOrder()
        {
            var items = _repository.GetAll().AsQueryable().Where(x => x.UnitPrice > 0 && x.SectionId != 6).Select(item => new ItemPoVm()
            {
                ItemId = item.BaseId,
                ItemName = item.NameArab,
                SectionName = item.Section.SectionName,
                MainItemName = item.MainItem.MainItemName,
                SubItemName = item.SubItem.SubItemName,
                UnitPrice = item.UnitPrice,
                VendorName = item.Vendor.NameArab,
                // ActiveIngredientName = item.ActiveIngredient.ActiveIngredientName,
                BuyMainPackageId = item.BuyMainPackage.BaseId,
                BuyMainPackageName = item.BuyMainPackage.NameArab,
                BuySubPackageName = item.BuySubPackage.NameArab,
                BuyTradeTypeName = item.BuyTradeType.NameArab,
                MedicineFormName = item.MedicineForm.NameArab,
                ScientificGroupName = item.ScientificGroup.NameArab,
                SellMainPackageName = item.SellMainPackage.NameArab,
                SellSubPackageName = item.SellSubPackage.NameArab,
                SellTradeTypeName = item.SellTradeType.NameArab,
                QuotaQuantity = item.QuotaQuantity,
                Quantity = 0,
                AddedDiscount = (decimal)0.00,
                AddedDiscountValue = 0,
                MainDiscount = item.MainDiscount,
                MainDiscountValue = 0,
                ItemValue = 0,
                ValueAfterDeduction = 0,
                ValueAfterTaxes = 0,
                TaxesValue = 0,
                BonusQuantity = 0
            }).AsQueryable();
            return items;
        }

        public IQueryable<AlternativeSheetDto> GetAlternativesForItem(int ActiveID, int ItemId, int MedicalFormId)
        {
            var FinalList = new List<AlternativeSheetDto>();
            var items = from item in _repository.GetAll().AsQueryable().Where(x => x.Locked == false)
                        join medicalForm in _medicineFormService.GetAll().AsQueryable() on item.MedicineFormId equals medicalForm.BaseId
                        join ItemActiveIng in _itemActiveingredService.GetAll().AsQueryable() on item.BaseId equals ItemActiveIng.ItemId
                        join activeIng in _activeIngredientService.GetAll().AsQueryable() on ItemActiveIng.ActiveIngId equals activeIng.BaseId
                        select new AlternativeSheetDto
                        {
                            ItemId = item.BaseId,
                            ActiveIngredientId = ItemActiveIng.ActiveIngId,
                            ActiveIngredientName = activeIng.ActiveIngredientName,
                            Cautions = item.Caution == null ? "لا يوجد محاذير" : item.Caution,
                            ItemName = item.NameArab,
                            Concentration = ItemActiveIng.ActiveIngredientConcentrate,
                            MedicineFormId = item.MedicineFormId,
                            MedicineFormName = medicalForm.NameArab
                        };


            if (ItemId > 0)
            {
                var ItemActiveIng = items.Where(x => x.ItemId == ItemId).Select(x => x.ActiveIngredientId).FirstOrDefault();
                items = items.Where(x => x.ActiveIngredientId == ItemActiveIng);
            }


            if (MedicalFormId > 0)
                items = items.Where(x => x.MedicineFormId == MedicalFormId);

            if (ActiveID > 0)
                items = items.Where(x => x.ActiveIngredientId == ActiveID);


            if (ItemId == 0 && MedicalFormId == 0 && ActiveID == 0)
                items = items.Where(x => x.ItemId < 0);

            return items.AsQueryable();

        }

        public void UpdateItemsFromPurchaseOrder(PurchaseOrderRequestReaultVM purchaseOrder, string userName, string userId,
            string ipAddress)
        {
            foreach (var item in purchaseOrder.PurchaseOrderDetailRequests)
            {
                var itemDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == item.ItemId);
                if (itemDb != null)
                {
                    itemDb.CustomerPrice = item.Price;
                    itemDb.MainDiscount = item.MainDiscountPercent;
                    //itemDb.NoVat = item.NoVat;
                    _repository.Update(itemDb);
                    _repository.SaveChanges();
                }
            }
        }

        public void UpdateIsDeficient(List<PurchaseOrderDetailRequestDto> details)
        {
            foreach (var item in details)
            {
                var itemInDb = _repository.Get(item.ItemId);
                if (itemInDb != null)
                {
                    itemInDb.IsDeficient = item.IsDeficient;
                    _repository.Update(itemInDb);
                    _repository.SaveChanges();
                }
            }
        }

        public List<UpdateItemDto> GetUpdatedItem(DateTime lastUpdateDate)
        {
            var data = _repository.GetAll().AsQueryable().Where(x => x.LastUpdateDate > lastUpdateDate).Select(x =>
                new UpdateItemDto()
                {
                    ItemId = x.BaseId,
                    CustomerPrice = x.CustomerPrice.GetValueOrDefault()
                }).ToList();
            return data;
        }

        public bool UpdatePrice(int itemId, decimal newPrice)
        {
            var item = _repository.Get(itemId);
            if (item != null)
            {
                item.CustomerPrice = newPrice;
                _repository.Update(item);
                _repository.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
