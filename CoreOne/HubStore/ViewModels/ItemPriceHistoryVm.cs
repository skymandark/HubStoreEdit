using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemPriceHistoryVm
    {
        public int BaseId { get; set; }

        public int ItemId { get; set; }

        public string ItemName { get; set; }
        public string UserDesc { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime PriceDate { get; set; }

        public DateTime ActionDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OldPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NewPrice { get; set; }
    }

    public class SendItemPriceHistory
    {
        public int ItemId { get; set; }
        public int BaseId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal NewConsumerPrice { get; set; }
    }
}
