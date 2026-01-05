using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CoreOne.HubStore.Domain
{
   public class ClientItemPrice : BaseObject
    {
        [Column(TypeName = "decimal(19,0)")]
        public decimal? MainDiscount { get; set; }

        [StringLength(255)]
        public string Remarks { get; set; }

        //public int Imported { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime PriceDate { get; set; }

        public int ClientId { get; set; }
        [ForeignKey("ClientId")]
        public Client Client { get; set; }
   
        public int ItemTypeId { get; set; }
        [ForeignKey("ItemTypeId")]
        public ItemType ItemType { get; set; }

      
        public int ItemId { get; set; }


        public int ImportTypeId { get; set; }
        [ForeignKey("ImportTypeId")]
        public ImportType ImportType { get; set; }
      

    }
}
