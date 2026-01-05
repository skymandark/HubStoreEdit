using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class StockInDetailB : BaseObject
    {
        [Display(Name = "كود")]
        public int StockInId { get; set; }

        [ForeignKey("StockInId")]
        public StockInHeaderB StockInHeaderB { get; set; }

        [Display(Name = "مسلسل")]
        public int Serial { get; set; }

        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }


        [ForeignKey("ItemId")]
        public Item Item { get; set; }


        [Display(Name = "الوحده")]
        public int PackageId { get; set; }


        [ForeignKey("PackageId")]
        public Package Package { get; set; }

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

        [Display(Name = "كمية البونص المستلمة")]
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
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }


        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? BonusExpireDate { get; set; }


        [Display(Name = "ملاحظات عربي")]
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksArab { get; set; }


        [Display(Name = "ملاحظات انجليزي")]
        [StringLength(300, ErrorMessage = "لا يمكن أن تتعدي 300 حرف")]
        public string RemarksEng { get; set; }
    }
}
