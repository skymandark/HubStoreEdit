using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
    public class SupplierInvoiceDiscount : BaseObject
    {
        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Percent { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal MinValue { get; set; }

    }
}
