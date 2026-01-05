using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class PharmaReplenishmentDetail : BaseObject
    {
        public int ReplenishmentId { get; set; }
        public int ItemId { get; set; }

        [Display(Name = "اجمالي الكمية الخاصة بفترة التغطية")]
        public int TotalQuantity { get; set; }

        [Display(Name = "كمية المخزون")]
        public int BalanceQuantity { get; set; }

        [Display(Name = "كمية في الطريق")]
        public int NotReceivedQuantity { get; set; }

        public int RequestQuantity { get; set; }
        public int? SupplierId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int PurchaseOrderQuantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ActualAverage { get; set; }

        [Display(Name = "نواقص؟")]
        public bool IsDeficient { get; set; }


        [ForeignKey(nameof(ReplenishmentId))]
        public PharmaReplenishmentHeader ReplenishmentHeader { get; set; }

        [ForeignKey(nameof(ItemId))]
        public Item Item { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public Supplier Supplier { get; set; }

        [ForeignKey(nameof(PurchaseOrderId))]
        public PurchaseOrderHeader PurchaseOrderHeader { get; set; }

    }
}
