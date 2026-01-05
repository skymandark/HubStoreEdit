using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class PurchaseOrderReturnVm
    {
        public int BaseId { get; set; }
        [Display(Name = "امر الشراء")]
        public int PurchaseOrderId { get; set; }

        [Display(Name = "المورد")]
        public int SupplierId { get; set; }

        public string SupplierName { get; set; }
        public string BranchName { get; set; }

        [Display(Name = "الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        public DateTime DocDate { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "مرجع")]
        public string Reference { get; set; }

        public bool? IsDeleted { get; set; }

        public bool? Claimed { get; set; }


        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public int? ReturnReasonId { get; set; }

    }

    public class PurchaseOrderReturnDetailVm {

        public int BaseId { get; set; }
        [Display(Name = "كود")]
        public int PoReturnId { get; set; }

        [Display(Name = "مسلسل")]
        public int Serial { get; set; }

        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }
        public string ItemName { get; set; }

        [Display(Name = "الوحده")]
        public int PackageId { get; set; }
        public string PackageName { get; set; }

        [Display(Name = "كمية الامر")]
        public int? Quantity { get; set; }

        [Display(Name = "السعر")]
        public decimal? Price { get; set; }

        [Display(Name = "القيمة")]
        public decimal? Value { get; set; }

        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        [Display(Name = "ملاحظات")]
        public string Remarks { get; set; }

        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal ConsumerPrice { get; set; }


    }
}
