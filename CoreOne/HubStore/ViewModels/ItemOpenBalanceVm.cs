using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.ViewModels;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemOpenBalanceVm
    {
        public int BaseId { get; set; }

        public int BalanceQuantity { get; set; }
        [Required(ErrorMessage ="من فضلك ادخل الفرع")]
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public Item Item { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }

        [Required(ErrorMessage = "من فضلك ادخل تاريخ الارصدة")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime StockDate { get; set; }

        public int OpenQuantity { get; set; }

        //[DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        public decimal ConsumerPrice { get; set; }

        [Required(ErrorMessage ="برجاء ادخال سعر التكلفة")]
        public decimal CostPrice { get; set; }

        public string BatchNumber { get; set; } = "0";

        public bool? NoVat { get; set; }
        public List<Branch> BranchList { get; set; }

        public List<ItemOpenBalance> BalanceGridArray { get; set; }

        public Package Package { get; set; }
        public int ItemPackageId { get; set; }

        public string PackageName { get; set; }

        public int? SellOrderQuantity { get; set; }
        public int BonusQuantity { get; set; }
        public int BonusReceived { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
    }

    public class AllItemBalancesVm {

        [Display(Name = "كود")]
        public int BaseId { get; set; }

        [Display(Name = "الاسم بالعربي")]
        public string NameArab { get; set; }

        [Display(Name = "الاسم بالانجليزي")]
        public string NameEng { get; set; }

        [Display(Name = "القسم الرئيسى")]
        public string SectionName { get; set; }

        [Display(Name = "القسم الفرعى")]
        public string MainItemName { get; set; }

        [Display(Name = "مجموعة الصنف")]
        public string SubItemName { get; set; }

        [Display(Name = "وحده شراء")]
        public string BuyMainPackageName { get; set; }

        public int BuySubPackageId { get; set; }
        [Display(Name = "محتوي وحده الشراء")]
        public string BuySubPackageName { get; set; }

        [Display(Name = "العدد للمحتوي")]
        public int? BuySubPackageCount { get; set; }

        [Display(Name = "سعر الوحدة")]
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

        [Display(Name = "السعر للجمهور")]
        public decimal? ConsumerPrice { get; set; }

        [Display(Name = "سعر التكلفة")]
        public decimal? BasicPrice { get; set; }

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

        public string BatchNumber { get; set; }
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

        public Item Item { get; set; }

        public SelectList ItemFlagDefs { get; set; }
        public List<int> ItemFlag { get; set; }

        public ICollection<ItemFlag> ItemFlags { get; set; }
        public object BalanceQuantity { get; set; }
    }


    public class ItemOpenBalanceForStockOutVm
    {
        public int BaseId { get; set; }
        public int BalanceQuantity { get; set; }
        public bool? NoVat { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public DateTime StockDate { get; set; }
        public int OpenQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal CostPrice { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public int SellOrderQuantity { get; set; }
        public int BonusQuantity { get; set; }
        public string BatchNumber { get; set; }
    }
}
