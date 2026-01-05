using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemVm
    {
        [Display(Name = "كود")]
        public int BaseId { get; set; }

        [Display(Name = "الاسم بالعربي")]
        public string NameArab { get; set; }

        [Display(Name = "الاسم بالانجليزي")]
        public string NameEng { get; set; }

        [Display(Name = "المادة الفعالة")]
        public string ActiveIngredientName { get; set; }

        [Display(Name = "نسبة التركيز")]
        public decimal? ActiveIngredientConcentrate { get; set; }

        [Display(Name = "القسم الرئيسى")]
        public string SectionName { get; set; }

        [Display(Name = "القسم الفرعى")]
        public string MainItemName { get; set; }

        [Display(Name = "مجموعة الصنف")]
        public string SubItemName { get; set; }

        [Display(Name = "المُصَنّع")]
        public string VendorName { get; set; }

        [Display(Name = "موقوف؟")]
        public bool Locked { get; set; }

        [Display(Name = "الشكل")]
        public string MedicineFormName { get; set; }

        [Display(Name = "وحده بيع")]
        public string SellMainPackageName { get; set; }

        [Display(Name = "محتوي وحده البيع")]
        public string SellSubPackageName { get; set; }


        [Display(Name = "العدد للوحده")]
        public int? SellSubPackageCount { get; set; }

        [Display(Name = "وحده شراء")]
        public string BuyMainPackageName { get; set; }

        public int BuySubPackageId { get; set; }
        [Display(Name = "محتوي وحده الشراء")]
        public string BuySubPackageName { get; set; }

        [Display(Name = "العدد للمحتوي")]
        public int? BuySubPackageCount { get; set; }

        [Display(Name = "سعر الوحده")]
        public decimal? UnitPrice { get; set; }

        [Display(Name = "لا يوجد ضريبة؟")]
        public bool? NoVat { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "الخصم الأساسي")]
        public decimal? MainDiscount { get; set; }

        [Display(Name = "التكلفة الكلية")]
        public decimal? TotalCost { get; set; }

        [Display(Name = "نوع التداول للبيع")]
        public string BuyTradeTypeName { get; set; }

        public int? ImportTypeId { get; set; }
        [Display(Name = "نوع التداول للشراء")]
        public string SellTradeTypeName { get; set; }

        [Display(Name = "المجموعة العلمية")]
        public string ScientificGroupName { get; set; }

        [Display(Name = "المحاذير")]
        public string Caution { get; set; }

        [Display(Name = "رقم حساب المخزون")]
        public long? StockAccount { get; set; }
        [Display(Name = "رقم حساب المبيعات")]
        public long? TradeAccount { get; set; }

        [Display(Name = "رقم حساب القيمة المضافة")]
        public int? VatAccount { get; set; }

        [Display(Name = "السعر للجمهور")]
        public decimal? CustomerPrice { get; set; }

        [Display(Name = "سعر التكلفة")]
        public decimal? BasicPrice { get; set; }

        [Display(Name = "السعر بدون القيمة المضافة")]
        public decimal? CostWithoutVat { get; set; }

        [Display(Name = "مبلغ الربح")]
        public decimal? ProfitAmount { get; set; }


        [Display(Name = "كيفية الاستخدام")]
        public string HowToUseName { get; set; }

        [Display(Name = "باركود داخلي")]
        public string InternalBarCode { get; set; }

        [Display(Name = "باركود خارجي")]
        public string ExternalBarCode { get; set; }

        [Display(Name= "عدد العلب بالكرتونة")]
        public int?  PackageCount { get; set; }

        [Display(Name = "حد الطلب")]
        public decimal? AskQuantity { get; set; }


        [Display(Name = "حد الأمان")]
        public decimal? SafeQuantity { get; set; }


        [Display(Name = "الحد الأقصي للمخزون")]
        public decimal? MaxQuantity { get; set; }


        [Display(Name = "عدد أيام المتوسط")]
        public decimal? AverageQuantityPeriodDays { get; set; }


        [Display(Name = "الحد الأدني للمخزون")]
        public decimal? MinQuantity { get; set; }

        [Display(Name = "فترة تغطية المخزون")]
        public decimal? CoverageDays { get; set; }

        [Display(Name = "أقل كمية للطلب")]
        public decimal? OrderMinQuantity { get; set; }

        [Display(Name = "أقصي كمية للطلب")]
        public decimal? OrderMaxQuantity { get; set; }

        [Display(Name = "لا يدخل في تجديد الرصيد")]

        public bool NoReplenishment { get; set; }


        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }


        public int? QuotaQuantity { get; set; }


        [Display(Name = "اختر المادة الفعالة")]
        public int ActiveIngredientId { get; set; }



        // خصائص الأصناف


        [Display(Name = "تحت التصريف")]
        public bool IsUnderSelling { get; set; }


        [Display(Name = "لا يتم الترحيل للمخزن")]
        public bool IsNoStock { get; set; }


        [Display(Name = "جدول")]
        public bool IsUnTradable { get; set; }


        [Display(Name = "نواقص")]
        public bool IsDeficient { get; set; }


        [Display(Name = "ثلاجة")]
        public bool IsFridge { get; set; }


        [Display(Name = "POS")]
        public bool IsPos { get; set; }

        [Display(Name = "Online")]
        public bool IsOnline { get; set; }

        [Display(Name = "يصرف بنظام النقاط")]
        public bool IsPoints { get; set; }

        [Display(Name = "يصرف هدايا")]
        public bool IsGifts { get; set; }


        [Display(Name = "عرض ؟")]
        public bool IsPromoted { get; set; }


        [Display(Name = "له تاريخ صلاحية؟")]
        public bool IsExpired { get; set; }

        [Display(Name = "له رقم تشغيلة؟")]
        public bool IsBatched { get; set; }

        [Display(Name = "تاريخ بداية العرض")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferStartDate { get; set; }


        [Display(Name = "تاريخ نهاية العرض")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferEndDate { get; set; }


        [Display(Name = "العرض ينتهى فى ")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferEndedDate { get; set; }


        public IEnumerable<Section> SectionsList { get; set; }
        public IEnumerable<MainItem> MainItemList { get; set; }
        public IEnumerable<SubItem> SubItemList { get; set; }
        public IEnumerable<ActiveIngredient> ActiveIngredientList { get; set; }
        public IEnumerable<Vendor> VendorList { get; set; }
        public IEnumerable<TradeType> TradeTypeList { get; set; }
        public IEnumerable<Package> PackageList { get; set; }
        public IEnumerable<MedicineForm> MedicineFormList { get; set; }
        public IEnumerable<ScientificGroup> ScientificGroupList { get; set; }
        public IEnumerable<HowToUse> HowToUseList { get; set; }

        public IEnumerable<ImportType> ImportTypesList { get; set; }
        public Item Item { get; set; }

        public SelectList ItemFlagDefs { get; set; }
        public List<int> ItemFlag { get; set; }

        public ICollection<ItemFlag> ItemFlags { get; set; }


        public List<ItemActiveIngredientDto> ItemActiveingreds { get; set; }

    }

    public class ItemDto
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
    }

    public class UpdateItemDto
    {
        public int ItemId { get; set; }
        public decimal CustomerPrice { get; set; }
    }
}
