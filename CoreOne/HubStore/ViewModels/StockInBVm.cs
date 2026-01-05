using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class StockInBVm
    {
        [Display(Name = "كود")] public int BaseId { get; set; }

        [Display(Name = "الفرع")] public int BranchId { get; set; }

        [Display(Name = "الفرع")] public string BranchName { get; set; }

        [Display(Name = "الفرع")] public Branch Branch { get; set; }


        [Display(Name = "أمر الشراء")] public int PurchaseOrderId { get; set; }


        [Display(Name = "امر الشراء")] public PurchaseOrderHeaderB PurchaseOrderHeader { get; set; }


        [Display(Name = "المورد")] public int SupplierId { get; set; }

        [Display(Name = "المورد")] public string SupplierName { get; set; }


        [Display(Name = "المورد")] public Supplier Supplier { get; set; }


        [Display(Name = "تاريخ الادخال")] public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")] public DateTime DocDate { get; set; }

        public IEnumerable<PoDetailForStockIn> StockInDetails { get; set; }
    }

    public class PoDetailForStockInB
    {
        [Display(Name = "كود")]
        public int BaseId { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime? EntryDate { get; set; }

        [Display(Name = "تاريخ المستند")]
        public DateTime DocDate { get; set; }

        [Display(Name = "الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }


        [Display(Name = "الفرع")]
        public string BranchName { get; set; }

        [Display(Name = "المورد")]
        public string SupplierName { get; set; }


        [Display(Name = "طلب الشراء")]
        public int PurchaseOrderId { get; set; }

        public int OrderNo { get; set; }

        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }

        public int? InQuantity { get; set; }
        public int? InQuantityReceived { get; set; }


        [Display(Name = "كود")]
        public int StockInId { get; set; }


        [Display(Name = "مسلسل")]
        public int? Serial { get; set; }

        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }



        [Display(Name = "كمية الامر")]
        public int PurchaseOrderQuantity { get; set; }


        [Display(Name = "الكمية المستلمة")]
        public int QuantityReceived { get; set; }


        [Display(Name = "الكمية المرفوضة")]
        public int? RejectedQuantity { get; set; }


        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        [Display(Name = "سبب الرفض")]
        public string RejectComment { get; set; }


        [Display(Name = "كمية البونص")]
        public int? BonusQuantity { get; set; }

        public int? BonusReceived { get; set; }



        [Display(Name = "ملاحظات البونص")]
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string BonusComment { get; set; }


        [Display(Name = "الكمية التالفة")]
        public int? BadQuantity { get; set; }


        [Display(Name = "ملاحظات التالف")]
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string BadComment { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? BonusExpireDate { get; set; }


        [Display(Name = "ملاحظات عربي")]
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }


        [Display(Name = "ملاحظات انجليزي")]
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }

        public int IdToCheck { get; set; }
    }
}
