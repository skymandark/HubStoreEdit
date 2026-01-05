using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class ClientItemPriceVm
    {

        public int BaseId { get; set; }
        [Column(TypeName = "decimal(19,0)")]
        public decimal? MainDiscount { get; set; }

        [StringLength(255)]
        public string Remarks { get; set; }

        public int Imported { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime PriceDate { get; set; }

        public int ClientId { get; set; }
        [ForeignKey("ClientId")]
        public Client Client { get; set; }

        public string ClientName { get; set; }

        public int ItemTypeId { get; set; }
        [ForeignKey("ItemTypeId")]
        public ItemType ItemType { get; set; }

        public Item Item { get; set; }
        public int ItemId { get; set; }

        public string ItemName { get; set; }
        public string MainItemName {get; set;}
        public string SubItemName { get; set; }
        public string SectionName { get; set; }



        public int ImportTypeId { get; set; }
        [ForeignKey("ImportTypeId")]
        public ImportType ImportType { get; set; }

        public string ImportTypeName { get; set; }
        public string ItemTypeName { get; set; }

        public List<ItemType> ItemTypes { get; set; }

        public int GlobalDiscountPercent { get; set; }

        //  public GenericClientItemsPriceVm GenericClientItemsPriceVm { get; set; }
        // public List<GenericClientItemsPriceVm> GlobalClientItemPriceArray { get; set; }



        public List<ClientSectionVm> GlobalClientSectionPriceArray { get; set; }
        public List<ClientMainItemsVm> GlobalClientMainItemsPriceArray { get; set; }
        public List<ClientSubItemsVm> GlobalClientSubItemsPriceArray { get; set; }
        public List<ClientItemsPriceVm> GlobalClientItemsPriceArray { get; set; }

    }


    
    public class GenericClientItemsPriceVm
    {
        public int BaseId { get; set; }
        public string Name { get; set; }

        public int Discount { get; set; }

        public int ImportTypeId { get; set; }

        public int ItemTypeId { get; set; }
    }

    //Client Section Price
    public class ClientSectionVm {
        public int BaseId { get; set; }

        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم القسم")]
        [Required(ErrorMessage = "برجاء ادخال القسم")]
        [Column(Order = 1)]
        public string SectionName { get; set; }

        public string Notes { get; set; }
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "الوصف")]
        [Column(Order = 2)]
        public string SectionDescription { get; set; }


        [Display(Name = "يتفرع منه قسم آخر؟")]
        [Column(Order = 3)]
        public Boolean? IsParent { get; set; }


        [Display(Name = "اسم القسم الفرعي")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 4)]
        public string ChildSectionName { get; set; }


        public int Discount { get; set; }

        public int ImportTypeId { get; set; }

        public int ItemTypeId { get; set; }
    }

    //Client MainItems Price

    public class ClientMainItemsVm {
        public int BaseId { get; set; }

        [Display(Name = "اسم القسم")]
        [Required(ErrorMessage = "برجاء ادخال القسم")]
        [Column(Order = 1)]
        public int SectionId { get; set; }

        public string Notes { get; set; }
        [ForeignKey("SectionId")]
        [Display(Name = "اسم القسم")]
        public Section Section { get; set; }


        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Display(Name = "اسم القسم الفرعى")]
        [Required(ErrorMessage = "برجاء ادخال اسم الصنف")]
        [Column(Order = 2)]
        public string MainItemName { get; set; }


        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "الوصف")]
        [Column(Order = 3)]
        public string MainItemDescription { get; set; }



        [Display(Name = "يتفرع منه قسم فرعي آخر؟")]
        [Column(Order = 4)]
        public Boolean? IsParent { get; set; }


        [Display(Name = "اسم القسم الفرعى المتفرع")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 5)]
        public string ChildMainItemName { get; set; }

        public int Discount { get; set; }

        public int ImportTypeId { get; set; }

        public int ItemTypeId { get; set; }
    }
    //Client SubItems Price 
    public class ClientSubItemsVm {
        public int BaseId { get; set; }
        [Display(Name = "القسم الرئيسى")]
        [Required(ErrorMessage = "برجاء إختيار القسم")]
        [Column(Order = 1)]
        public int SectionId { get; set; }

        [ForeignKey("SectionId")]
        [Display(Name = "القسم الرئيسى")]
        public Section Section { get; set; }
        public string Notes { get; set; }

        [Display(Name = "القسم الفرعى")]
        [Required(ErrorMessage = "برجاء اختيار القسم الفرعى")]
        [Column(Order = 2)]
        public int MainItemId { get; set; }


        [ForeignKey("MainItemId")]
        [Display(Name = "القسم الفرعى")]
        public MainItem MainItem { get; set; }


        [Display(Name = "مجموعة الصنف")]
        [Required(ErrorMessage = "برجاء ادخال اسم مجموعة الصنف")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 3)]
        public string SubItemName { get; set; }


        [Display(Name = "الوصف")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Column(Order = 4)]
        public string SubItemDescription { get; set; }


        [Display(Name = "يتفرع منه صنف فرعي آخر؟")]
        [Column(Order = 5)]
        public Boolean? IsParent { get; set; }


        [Display(Name = "اسم مجموعة الصنف الأصغر")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي 50 حرف")]
        [Column(Order = 6)]
        public string ChildSubItemName { get; set; }
        public int Discount { get; set; }

        public int ImportTypeId { get; set; }

        public int ItemTypeId { get; set; }
    }

    // Client Items Price 
    public class ClientItemsPriceVm {
        public int BaseId { get; set; }

        [Display(Name = "الاسم بالعربي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالعربية")]
        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string NameArab { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        [Display(Name = "الاسم بالانجليزي")]
        [Required(ErrorMessage = "برجاء ادخال الاسم بالانجليزية")]
        public string NameEng { get; set; }

        [Display(Name = "المادة الفعالة")]
        [Required(ErrorMessage = "برجاء اختيار المادة الفعالة")]
        public int ActiveIngredientId { get; set; }

        [ForeignKey("ActiveIngredientId")]
        [Display(Name = "المادة الفعالة")]
        public virtual ActiveIngredient ActiveIngredient { get; set; }

        [Column(TypeName = "decimal(10,5)")]
        [Display(Name = "نسبة التركيز")]
        public decimal? ActiveIngredientConcentrate { get; set; }
        public string Notes { get; set; }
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
        [Required(ErrorMessage = "برجاء الاختيار")]
        public int SellSubPackageId { get; set; }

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
        [Required(ErrorMessage = "برجاء الاختيار")]
        public int BuySubPackageId { get; set; }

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

        [Display(Name = "شامل ضريبة القيمة المضافة")]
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
        public virtual HowToUse HowToUse { get; set; }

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
        public int ImportTypeId { get; set; }

        [ForeignKey("ImportTypeId")]

        public ImportType ImportType { get; set; }

        public ICollection<ItemFlag> ItemFlags { get; set; }
        public int Discount { get; set; }

        public int ItemTypeId { get; set; }
    }

}
