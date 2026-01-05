using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class Item : BaseObject
    {
        [Display(Name = "الاسم بالعربي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Display(Name = "الاسم بالانجليزي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالانجليزية")]
        public string NameEng { get; set; }

        //[Display(Name = "المادة الفعالة")]
        //[Required(ErrorMessage = "برجاء اختيار المادة الفعالة")]
        //public int ActiveIngredientId { get; set; }

        //[ForeignKey("ActiveIngredientId")]
        //[Display(Name = "المادة الفعالة")]
        //public virtual ActiveIngredient ActiveIngredient { get; set; }

        [Column(TypeName = "decimal(10,5)")]
        [Display(Name = "نسبة التركيز")]
        public decimal? ActiveIngredientConcentrate { get; set; }

        [Display(Name = "القسم الرئيسى")]
        [Required(ErrorMessage = "برجاء اختيار القسم")]
        public int SectionId { get; set; }

        [ForeignKey("SectionId")]
        [Display(Name = "القسم الرئيسى")]
        public virtual Section Section { get; set; }

        [Display(Name = "القسم الفرعى")]
        [Required(ErrorMessage = "برجاء اختيار القسم الفرعى")]
        public int MainItemId { get; set; }

        [ForeignKey("MainItemId")]
        [Display(Name = "القسم الفرعى")]
        public virtual MainItem MainItem { get; set; }

        [Display(Name = "مجموعة الصنف")]
        [Required(ErrorMessage = "برجاء اختيار مجموعة الصنف")]
        public int SubItemId { get; set; }

        [ForeignKey("SubItemId")]
        [Display(Name = "مجموعة الصنف")]
        public virtual SubItem SubItem { get; set; }

        [Display(Name = "المُصَنّع")]
        [Required(ErrorMessage = "برجاء اختيار المُصَنّع")]
        public int VendorId { get; set; }

        [ForeignKey("VendorId")]
        [Display(Name = "المُصَنّع")]
        public virtual Vendor Vendor { get; set; }

        [Display(Name = "موقوف؟")]
        [Required(ErrorMessage = "برجاء الاختيار")]
        public bool Locked { get; set; }

        [Display(Name = "الشكل")]
        [Required(ErrorMessage = "برجاء اختيار الشكل")]
        public int MedicineFormId { get; set; }

        [ForeignKey("MedicineFormId")]
        [Display(Name = "الشكل")]
        public virtual MedicineForm MedicineForm { get; set; }

        [Display(Name = "وحده بيع")]
        [Required(ErrorMessage = "برجاء الاختيار")]
        public int SellMainPackageId { get; set; }

        [ForeignKey("SellMainPackageId")]
        [Display(Name = "وحده بيع")]
        public virtual Package SellMainPackage { get; set; }

        [Display(Name = "محتوي وحده البيع")]
        public int? SellSubPackageId { get; set; }

        [ForeignKey("SellSubPackageId")]
        [Display(Name = "محتوي وحده البيع")]
        public virtual Package SellSubPackage { get; set; }


        [Display(Name = "العدد للوحده")]
        public int? SellSubPackageCount { get; set; }

        [Display(Name = "وحده شراء")]
        [Required(ErrorMessage = "برجاء الاختيار")]
        public int BuyMainPackageId { get; set; }

        [ForeignKey("BuyMainPackageId")]
        [Display(Name = "وحده شراء")]
        public virtual Package BuyMainPackage { get; set; }

        [Display(Name = "محتوي وحده الشراء")]
        public int? BuySubPackageId { get; set; }

        [ForeignKey("BuySubPackageId")]
        [Display(Name = "محتوي وحده الشراء")]
        public virtual Package BuySubPackage { get; set; }

        [Display(Name = "العدد للمحتوي")]
        public int? BuySubPackageCount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "التكلفة الكلية")]
        public decimal? TotalCost { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "السعر للجمهور")]
        public decimal? CustomerPrice { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "سعر التكلفة")]
        public decimal? BasicPrice { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "السعر بدون القيمة المضافة")]
        public decimal? CostWithoutVat { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "مبلغ الربح")]
        public decimal? ProfitAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "سعر الوحدة الداخلية")]
        public decimal? UnitPrice { get; set; }

        [Display(Name = "غير شامل ضريبة القيمة المضافة ؟")]
        public bool? NoVat { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "الخصم الأساسي")]
        public decimal? MainDiscount { get; set; }


        [Display(Name = "نوع التداول للبيع")]
        public int? BuyTradeTypeId { get; set; }

        [ForeignKey("BuyTradeTypeId")]
        [Display(Name = "نوع التداول للبيع")]
        public virtual TradeType BuyTradeType { get; set; }

        [Display(Name = "نوع التداول للشراء")]
        public int? SellTradeTypeId { get; set; }

        [ForeignKey("SellTradeTypeId")]
        [Display(Name = "نوع التداول للشراء")]
        public virtual TradeType SellTradeType { get; set; }

        [Display(Name = "المجموعة العلمية")]
        [Required(ErrorMessage = "برجاء اختيار المجموعة العلمية")]
        public int ScientificGroupId { get; set; }

        [ForeignKey("ScientificGroupId")]
        [Display(Name = "المجموعة العلمية")]
        public virtual ScientificGroup ScientificGroup { get; set; }

        [StringLength(150, ErrorMessage = "لا يمكن أن تتعدي 150 حرف")]
        [Display(Name = "المحاذير")]
        public string Caution { get; set; }


        [Display(Name = "رقم حساب المخزون")]
        public long? StockAccount { get; set; }
        [Display(Name = "رقم حساب المبيعات")]
        public long? TradeAccount { get; set; }

        [Display(Name = "رقم حساب القيمة المضافة")]
        public int? VatAccount { get; set; }

        [Display(Name = "كيفية الاستخدام")]
        [Required(ErrorMessage = "برجاء اختيار طريقة الاستخدم")]
        public int HowToUseId { get; set; }

        [ForeignKey("HowToUseId")]
        [Display(Name = "كيفية الاستخدام")]
        public  HowToUse HowToUse { get; set; }

        [StringLength(500, ErrorMessage = "لا يمكن أن تتعدي 500 حرف")]
        [Display(Name = "باركود داخلي")]
        public string InternalBarCode { get; set; }

        [StringLength(500, ErrorMessage = "لا يمكن أن تتعدي 500 حرف")]
        [Display(Name = "باركود خارجي")]
        public string ExternalBarCode { get; set; }


        [Column(TypeName = "decimal(19,2)")]
        [Display(Name = "حد الطلب")]
        public decimal? AskQuantity { get; set; }


        [Column(TypeName = "decimal(19,2)")]
        [Display(Name = "حد الأمان")]
        public decimal? SafeQuantity { get; set; }


        [Column(TypeName = "decimal(19,2)")]
        [Display(Name = "الحد الأقصي للمخزون")]
        public decimal? MaxQuantity { get; set; }


        [Column(TypeName = "decimal(19,2)")]
        [Display(Name = "عدد أيام المتوسط")]
        public decimal? AverageQuantityPeriodDays { get; set; }



        [Display(Name = "الحد الأدني للمخزون")]
        [Column(TypeName = "decimal(19,2)")]
        public decimal? MinQuantity { get; set; }


        [Display(Name = "فترة تغطية المخزون")]
        [Column(TypeName = "decimal(19,2)")]
        public decimal? CoverageDays { get; set; }

        [Display(Name = "أقل كمية للطلب")]
        [Column(TypeName = "decimal(19,2)")]
        public decimal? OrderMinQuantity { get; set; }

        [Display(Name = "أقصي كمية للطلب")]
        [Column(TypeName = "decimal(19,2)")]
        public decimal? OrderMaxQuantity { get; set; }

        [Display(Name = "لا يدخل في تجديد الرصيد")]

        public bool NoReplenishment { get; set; }


        [Display(Name = "نوع الصنف")]
        public int? ImportTypeId { get; set; }

        [ForeignKey("ImportTypeId")]

        public ImportType ImportType { get; set; }

        public ICollection<ItemFlag> ItemFlags { get; set; }

        [Display(Name = "حد الكوتا")]
        public int? QuotaQuantity { get; set; }

        [Display(Name = "عدد العلب في الكرتونة")]
        public int? PackageCount { get; set; }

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

        [Display(Name = "له تاريخ صلاحية ؟")]
        public bool IsExpired { get; set; }

        [Display(Name = "له رقم تشغيلة ؟")]
        public bool IsBatched { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferStartDate { get; set; }



        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferEndDate { get; set; }



        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? OfferEndedDate { get; set; }


        public DateTime? LastUpdateDate { get; set; }
        //public bool IsDeleted { get; set; }
    }
}
