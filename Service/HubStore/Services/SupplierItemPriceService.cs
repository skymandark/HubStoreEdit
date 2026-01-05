using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PowerfulExtensions.Linq;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class SupplierItemPriceService : BaseService<SupplierItemPrice>, ISupplierItemPriceService
    {
        private readonly IMapper _mapper;
        private readonly IItemService _itemService;
        private readonly ISupplierService _supplierService;
        private readonly IConfiguration _configuration;
        private static bool UpdateDatabase = false;
        public SupplierItemPriceService(IRepository<SupplierItemPrice> repository, IMapper mapper, IItemService itemService, ISupplierService supplierService, IConfiguration configuration) : base(repository)
        {
            _mapper = mapper;
            _itemService = itemService;
            _supplierService = supplierService;
            _configuration = configuration;
        }

        public List<SupplierItemPriceVm> GetAllIItemPrice()
        {
            //var itemId = _repository.GetAll().Select(x => x.ItemId).ToList();
            var supplierItemPrices = _repository.GetAll().AsQueryable().Select(x => new SupplierItemPriceVm()
            {
                BaseId = x.BaseId,
                ItemId = x.ItemId,
                ItemName = x.Item.NameArab,
                Price = x.Price,
                MinQuantity = x.MinQuantity,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier.Name_Arab,
                MainDiscount = x.MainDiscount,
                AddedDiscount = x.AddedDiscount,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Notes = x.Notes,
                Item = x.Item,
                Supplier = x.Supplier
            }).ToList();
            return supplierItemPrices;
        }

        public void Destroy(SupplierItemPriceVm product)
        {
            if (!UpdateDatabase)
            {
                var products = GetAll();
                var target = products.FirstOrDefault(e => e.BaseId == product.BaseId);

                if (target != null)
                {
                    _repository.Delete(target);
                    _repository.SaveChanges();
                }

            }
        }

        public SuccessMessageDto AddNewPrice(SupplierItemPriceVm supplierItemPriceVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;
            if (supplierItemPriceVm.BaseId == 0)
            {
                // For Create
                var itemIdList = _repository.GetAll().AsQueryable().Select(x => x.ItemId).ToList();
                var supplierIdList = _repository.GetAll().AsQueryable().Select(x => x.SupplierId).ToList();
                if (!itemIdList.Contains(supplierItemPriceVm.ItemId) && !supplierIdList.Contains(supplierItemPriceVm.SupplierId))
                {
                    var supplierItem = new SupplierItemPrice()
                    {
                        BaseId = _repository.GetMaxId(),
                        ItemId = supplierItemPriceVm.ItemId,
                        SupplierId = supplierItemPriceVm.SupplierId,
                        Price = supplierItemPriceVm.Price,
                        MinQuantity = supplierItemPriceVm.MinQuantity,
                        StartDate = supplierItemPriceVm.StartDate,
                        EndDate = supplierItemPriceVm.EndDate,
                        Notes = supplierItemPriceVm.Notes,
                        MainDiscount = supplierItemPriceVm.MainDiscount,
                        AddedDiscount = supplierItemPriceVm.AddedDiscount,
                        ActionDate = DateTime.Now,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        Hide = false,
                        ActionType = "I"
                    };

                    _repository.Insert(supplierItem);
                    _repository.SaveChanges();

                    model.Message = " تم إضافة السعر بنجاح ";
                    model.Success = true;

                }
                else
                {
                    var oldPrice = _repository.FindBy(x => x.ItemId == supplierItemPriceVm.ItemId && x.SupplierId == supplierItemPriceVm.SupplierId).AsNoTracking().FirstOrDefault();

                    var supplierItem = new SupplierItemPrice()
                    {
                        BaseId = _repository.GetMaxId(),
                        ItemId = supplierItemPriceVm.ItemId,
                        SupplierId = supplierItemPriceVm.SupplierId,
                        Price = supplierItemPriceVm.Price,
                        MainDiscount = supplierItemPriceVm.MainDiscount,
                        AddedDiscount = supplierItemPriceVm.AddedDiscount,
                        MinQuantity = supplierItemPriceVm.MinQuantity,
                        StartDate = supplierItemPriceVm.StartDate,
                        EndDate = supplierItemPriceVm.EndDate,
                        Notes = supplierItemPriceVm.Notes,
                        ActionDate = DateTime.Now,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        Hide = false,
                        ActionType = "I"
                    };

                    _repository.Insert(supplierItem);

                    if (oldPrice != null)
                    {
                        if (oldPrice.Price != null)
                        {
                            oldPrice.EndDate = DateTime.Today.Date;
                        }

                        if (oldPrice.MainDiscount != null)
                        {
                            oldPrice.EndDate = DateTime.Today.Date;
                        }
                        if (oldPrice.AddedDiscount != null)
                        {
                            oldPrice.EndDate = DateTime.Today.Date;
                        }
                        _repository.Update(oldPrice);
                    }
                    _repository.SaveChanges();

                    model.Message = " تم إضافة السعر بنجاح ";
                    model.Success = true;
                }
            }
            else
            {
                // For Update
                var oldPrice = _repository.FindBy(x => x.BaseId == supplierItemPriceVm.BaseId).AsNoTracking().FirstOrDefault();
                if (oldPrice != null)
                {
                    oldPrice.ItemId = supplierItemPriceVm.ItemId;
                    oldPrice.SupplierId = supplierItemPriceVm.SupplierId;
                    oldPrice.Price = supplierItemPriceVm.Price;
                    oldPrice.MainDiscount = supplierItemPriceVm.MainDiscount;
                    oldPrice.AddedDiscount = supplierItemPriceVm.AddedDiscount;
                    oldPrice.MinQuantity = supplierItemPriceVm.MinQuantity;
                    oldPrice.StartDate = supplierItemPriceVm.StartDate;
                    oldPrice.EndDate = supplierItemPriceVm.EndDate;
                    oldPrice.Notes = supplierItemPriceVm.Notes;
                    oldPrice.ActionType = "U";
                    oldPrice.ActionDate = DateTime.Now;
                    oldPrice.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(oldPrice);
                    _repository.SaveChanges();

                    model.Message = "تم تعديل السعر بنجاح";
                    model.Success = true;
                }
            }
            return model;
        }

        public List<SupplierItemVm> GetSupplierItems(string models)
        {
            var quantity = 0;
            var supplierVat = _supplierService.GetAll().AsQueryable().Where(x => x.BaseId == Convert.ToInt32(models))
                .Select(x => x.VatIncluded).FirstOrDefault();
            var result =
                from item in _itemService.GetAll().AsQueryable()
                join supplierPrice in _repository.GetAll().AsQueryable() on item.BaseId equals supplierPrice.ItemId
                select new SupplierItemVm
                {
                    ItemId = item.BaseId,
                    ItemName = item.NameArab,
                    SectionName = item.Section.SectionName,
                    MainItemName = item.MainItem.MainItemName,
                    SubItemName = item.SubItem.SubItemName,
                    UnitPrice = supplierPrice.Price,
                    SupplierId = supplierPrice.SupplierId,
                    SupplierName = supplierPrice.Supplier.Name_Arab,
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
                    Quantity = quantity,
                    AddedDiscount = supplierPrice.AddedDiscount,
                    AddedDiscountValue = 0,
                    MainDiscount = supplierPrice.MainDiscount,
                    MainDiscountValue = 0,
                    QuantityDiscount = supplierPrice.QuantityDiscount,
                    QuantityDiscountValue = 0,
                    ItemValue = supplierPrice.Price * quantity,
                    ValueAfterDeduction = 0,
                    VatIncluded = supplierVat,
                    ValueAfterTaxes = 0,
                    TaxesValue = 0
                };


            return result.ToList();
        }

        public IQueryable<ItemPoVm> GetSupplierItemForPurchaseOrder(int supplierId, DateTime priceDate, DateTime PoDocDate)
        {
            //var data = from item in _itemService.GetAll().AsQueryable()
            //           join itemPrice in _repository.GetAll().AsQueryable() on item.BaseId equals itemPrice.ItemId into supplierPrice
            //           from itemPrice in supplierPrice
            //           where item.SectionId != 6 && item.BaseId == itemPrice.ItemId && itemPrice.SupplierId == supplierId
            //          group new { item , itemPrice }
            //              by new
            //{
            //    item.BaseId ,
            //    item.UnitPrice,
            //    item.MainDiscount,
            //    item.
            //}



            var items = _itemService.GetAll().AsQueryable().Where(x => x.Locked == false);

            var suppliersItems = from sp1 in _repository.GetAll().AsQueryable()
                                 where
                                   sp1.BaseId ==
                                     (from sp in _repository.GetAll().AsQueryable()
                                      where sp.ItemId == sp1.ItemId &&sp.SupplierId == sp1.SupplierId
                                      select new {sp.BaseId}).Max(p => p.BaseId) && sp1.SupplierId == supplierId
                                 select new
                                 {
                                     BaseId = sp1.BaseId,
                                     SupplierId = sp1.SupplierId,
                                     ItemId = sp1.ItemId,
                                     MinQuantity = sp1.MinQuantity,
                                     Price = sp1.Price,
                                     StartDate = sp1.StartDate,
                                     EndDate = sp1.EndDate,
                                     Notes = sp1.Notes,
                                     DocHeaderId = sp1.DocHeaderId,
                                     ActionType = sp1.ActionType,
                                     ActionDate = sp1.ActionDate,
                                     UserDesc = sp1.UserDesc,
                                     Hide = sp1.Hide,
                                     AddedDiscount = sp1.AddedDiscount,
                                     MainDiscount = sp1.MainDiscount,
                                     QuantityDiscount = sp1.QuantityDiscount,
                                     SupplierPrice = sp1.SupplierPrice,
                                     VatIncluded = sp1.VatIncluded
                                 };


            var data = (from item in items
                        from supplier in suppliersItems.Where(s => s.ItemId == item.BaseId).DefaultIfEmpty()
                        select new ItemPoVm()
                        {
                            ItemId = item.BaseId,
                            ItemName = item.NameArab,
                            ItemNameEng = item.NameEng,
                            SectionName = item.Section.SectionName,
                            MainItemName = item.MainItem.MainItemName,
                            SubItemName = item.SubItem.SubItemName,
                            UnitPrice = item.CustomerPrice,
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
                            Quantity = 0,
                            AddedDiscount = suppliersItems.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.AddedDiscount != null).OrderByDescending(o => o.BaseId).Select(x => x.AddedDiscount).FirstOrDefault() ?? 0,
                            AddedDiscountValue = 0,
                            MainDiscount = suppliersItems.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.MainDiscount != null).OrderByDescending(o => o.BaseId).Select(x => x.MainDiscount).FirstOrDefault() ?? item.MainDiscount ?? 0,
                            MainDiscountValue = 0,
                            ItemValue = 0,
                            ValueAfterDeduction = 0,
                            ValueAfterTaxes = 0,
                            TaxesValue = 0,
                            BonusQuantity = 0,
                            SupplierId = supplier.SupplierId,
                            MinQuantity = supplier.MinQuantity,
                            NoVAT = item.NoVat,
                            CustomerPrice = item.CustomerPrice.GetValueOrDefault(),
                            IsPromoted = item.IsPromoted,
                            OfferStartDate = item.OfferStartDate,
                            OfferEndDate = item.OfferEndDate,
                            OfferEndedDate = item.OfferEndedDate,
                            IsDeficient = item.IsDeficient,
                            Vat = 0,
                            PharmacyPrice = item.CustomerPrice.GetValueOrDefault()
                        });


            data = data.Where(x => (x.IsPromoted == false) || (x.IsPromoted == true && x.OfferStartDate <= PoDocDate && x.OfferEndDate >= PoDocDate));

            return data;


            //var supplierItem = _repository.GetAll().AsQueryable().Where(c=>c.SupplierId == supplierId);
            //var items = _itemService.GetAll().AsQueryable().Where(x=>x.SectionId != 6).Select(item => new ItemPoVm()
            //{
            //    ItemId = item.BaseId,
            //    ItemName = item.NameArab,
            //    SectionName = item.Section.SectionName,
            //    MainItemName = item.MainItem.MainItemName,
            //    SubItemName = item.SubItem.SubItemName,
            //    UnitPrice = supplierItem.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.Price != null).OrderByDescending(o => o.BaseId).Select(x => x.Price).FirstOrDefault() ?? item.UnitPrice,
            //    VendorName = item.Vendor.NameArab,
            //    ActiveIngredientName = item.ActiveIngredient.ActiveIngredientName,
            //    BuyMainPackageId = item.BuyMainPackage.BaseId,
            //    BuyMainPackageName = item.BuyMainPackage.NameArab,
            //    BuySubPackageName = item.BuySubPackage.NameArab,
            //    BuyTradeTypeName = item.BuyTradeType.NameArab,
            //    MedicineFormName = item.MedicineForm.NameArab,
            //    ScientificGroupName = item.ScientificGroup.NameArab,
            //    SellMainPackageName = item.SellMainPackage.NameArab,
            //    SellSubPackageName = item.SellSubPackage.NameArab,
            //    SellTradeTypeName = item.SellTradeType.NameArab,
            //    Quantity = 0,
            //    AddedDiscount = supplierItem.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.AddedDiscount != null).OrderByDescending(o=>o.BaseId).Select(x => x.AddedDiscount).FirstOrDefault() ?? 0,
            //    AddedDiscountValue = 0,
            //    MainDiscount = supplierItem.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.MainDiscount != null).OrderByDescending(o => o.BaseId).Select(x => x.MainDiscount).FirstOrDefault() ??  item.MainDiscount,
            //    MainDiscountValue = 0,
            //    ItemValue = 0,
            //    ValueAfterDeduction = 0,
            //    ValueAfterTaxes = 0,
            //    TaxesValue = 0,
            //    BonusQuantity = 0,
            //    SupplierId =
            //}).AsQueryable();
            //return items;
        }

        public SuccessMessageDto AddNewSupplierPrice(SupplierItemPriceVm supplierItemPriceVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;


            if (supplierItemPriceVm.BaseId == 0)
            {
                try
                {
                    var List = supplierItemPriceVm.SupplierItemPriceList.Distinct(co => co.ItemId);
                    foreach (var row in List)
                    {
                        var supplierItem = new SupplierItemPrice()
                        {
                            BaseId = _repository.GetMaxId(),
                            ItemId = row.ItemId,
                            SupplierId = supplierItemPriceVm.SupplierId,
                            Price = row.UnitPrice,
                            MinQuantity = row.MinQuantity,
                            StartDate = supplierItemPriceVm.StartDate,
                            EndDate = null,
                            Notes = supplierItemPriceVm.Notes,
                            MainDiscount = row.MainDiscount,
                            AddedDiscount = row.AddedDiscount,
                            SupplierItemId = row.SupplierItemId,
                            ActionDate = DateTime.Now,
                            UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                            Hide = false,
                            ActionType = "I",
                        };
                        _repository.Insert(supplierItem);
                        _repository.SaveChanges();

                        var pr = _repository.GetAll().AsQueryable().FirstOrDefault(x =>
                            x.ItemId == row.ItemId && x.StartDate < supplierItemPriceVm.StartDate && x.EndDate == null);
                        if (pr != null)
                        {
                            pr.EndDate = supplierItemPriceVm.StartDate.AddDays(-1);
                            _repository.Update(pr);
                            _repository.SaveChanges();
                        }
                    }

                    model.Message = " تم إضافة الأسعار بنجاح ";
                    model.Success = true;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    model.Message = " هناك مشكلة لم يتم الإضافة ";
                    model.Success = false;
                }
            }
            else
            {

            }

            return model;
        }

        public List<SupplierItemPriceDto> GetItemAndSupplierPrices(int supplierId, DateTime startDate)
        {
            var enDate = startDate.ToString("MM/dd/yyyy");
            var mySupplierId = new SqlParameter("@SupplierId", supplierId);
            var myStartDate = new SqlParameter("@StartDate", startDate);
            var connectionString = _configuration.GetConnectionString("HubStore");
            var result = _repository.SqlQuery("SELECT * FROM [dbo].[GetSupplierItemPrices] (@SupplierId,@StartDate)", connectionString, new SqlParameter("@SupplierId", supplierId), new SqlParameter("@StartDate", enDate));

            var data = result.AsEnumerable().Select(dataRow => new SupplierItemPriceDto
            {
                ItemId = dataRow.Field<int>("ItemId"),
                ItemName = dataRow.Field<string>("ItemName"),
                UnitPrice = dataRow.Field<decimal?>("UnitPrice"),
                StartDate = dataRow.Field<DateTime?>("StartDate"),
                SupplierId = dataRow.Field<int?>("SupplierId"),
                MainDiscount = dataRow.Field<decimal?>("MainDiscount"),
                AddedDiscount = dataRow.Field<decimal?>("AddedDiscount"),
                ActiveIngredientId = dataRow.Field<int?>("ActiveIngredientId"),
                ActiveIngredientName = dataRow.Field<string>("ActiveIngredientName"),
                MainItemId = dataRow.Field<int>("MainItemId"),
                MainItemName = dataRow.Field<string>("MainItemName"),
                MinQuantity = dataRow.Field<int?>("MinQuantity"),
                SectionId = dataRow.Field<int>("SectionId"),
                SectionName = dataRow.Field<string>("SectionName"),
                SubItemId = dataRow.Field<int>("SubItemId"),
                SubItemName = dataRow.Field<string>("SubItemName"),
                SupplierItemPriceId = dataRow.Field<int?>("SupplierItemPriceId")
            });
            return data.ToList();
        }

        public IQueryable<ItemPoVm> GetSupplierPurchaseOrderForItem(int supplierId, DateTime priceDate, DateTime PoDocDate, int itemId)
        {
            var items = _itemService.GetAll().AsQueryable().Where(x => x.Locked == false && x.BaseId == itemId);

            var suppliersItems = from sp1 in _repository.GetAll().AsQueryable()
                                 where
                                   sp1.BaseId ==
                                     (from sp in _repository.GetAll().AsQueryable()
                                      where sp.ItemId == sp1.ItemId && sp.SupplierId == sp1.SupplierId && sp.ItemId == itemId
                                      select new { sp.BaseId }).Max(p => p.BaseId) && sp1.SupplierId == supplierId
                                 select new
                                 {
                                     BaseId = sp1.BaseId,
                                     SupplierId = sp1.SupplierId,
                                     ItemId = sp1.ItemId,
                                     MinQuantity = sp1.MinQuantity,
                                     Price = sp1.Price,
                                     StartDate = sp1.StartDate,
                                     EndDate = sp1.EndDate,
                                     Notes = sp1.Notes,
                                     DocHeaderId = sp1.DocHeaderId,
                                     ActionType = sp1.ActionType,
                                     ActionDate = sp1.ActionDate,
                                     UserDesc = sp1.UserDesc,
                                     Hide = sp1.Hide,
                                     AddedDiscount = sp1.AddedDiscount,
                                     MainDiscount = sp1.MainDiscount,
                                     QuantityDiscount = sp1.QuantityDiscount,
                                     SupplierPrice = sp1.SupplierPrice,
                                     VatIncluded = sp1.VatIncluded
                                 };


            var data = (from item in items
                        from supplier in suppliersItems.Where(s => s.ItemId == item.BaseId).DefaultIfEmpty()
                        select new ItemPoVm()
                        {
                            ItemId = item.BaseId,
                            ItemName = item.NameArab,
                            ItemNameEng = item.NameEng,
                            SectionName = item.Section.SectionName,
                            MainItemName = item.MainItem.MainItemName,
                            SubItemName = item.SubItem.SubItemName,
                            UnitPrice = item.CustomerPrice,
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
                            Quantity = 0,
                            AddedDiscount = suppliersItems.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.AddedDiscount != null).OrderByDescending(o => o.BaseId).Select(x => x.AddedDiscount).FirstOrDefault() ?? 0,
                            AddedDiscountValue = 0,
                            MainDiscount = suppliersItems.Where(s => s.EndDate == null && s.ItemId == item.BaseId && s.MainDiscount != null).OrderByDescending(o => o.BaseId).Select(x => x.MainDiscount).FirstOrDefault() ?? item.MainDiscount ?? 0,
                            MainDiscountValue = 0,
                            ItemValue = 0,
                            ValueAfterDeduction = 0,
                            ValueAfterTaxes = 0,
                            TaxesValue = 0,
                            BonusQuantity = 0,
                            SupplierId = supplier.SupplierId,
                            MinQuantity = supplier.MinQuantity,
                            NoVAT = item.NoVat,
                            CustomerPrice = item.CustomerPrice.GetValueOrDefault(),
                            IsPromoted = item.IsPromoted,
                            OfferStartDate = item.OfferStartDate,
                            OfferEndDate = item.OfferEndDate,
                            OfferEndedDate = item.OfferEndedDate,
                            IsDeficient = item.IsDeficient,
                            Vat = 0,
                            PharmacyPrice = item.CustomerPrice.GetValueOrDefault()
                        });


            data = data.Where(x => (x.IsPromoted == false) || (x.IsPromoted == true && x.OfferStartDate <= PoDocDate && x.OfferEndDate >= PoDocDate));

            return data;
        }
    }
}
