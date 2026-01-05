using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.ViewModels
{
    public class LostSalesReportVm
    {

        public int MainItemId { get; set; }
        public string MainItemName { get; set; }

        public int SectionId { get; set; }
        public string SectionName { get; set; }

        public int SubItemId { get; set; }
        public string SubItemName { get; set; }

        public int VendorId { get; set; }
        public string VendorName { get; set; }

        public int ClientId { get; set; }
        public string ClientName { get; set; }

        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ActionDate { get; set; }

        public int ItemId { get; set; }


        public int BalanceQuantity { get; set; }


        public int missingQuantity;


        public int MissingQuantity {
            get { return missingQuantity; }
            set {
                
                missingQuantity = BalanceQuantity - AskQuantity;
                if (missingQuantity < 0)
                {
                    missingQuantity= missingQuantity*-1;
                } 
               
                }
        }

     
        public decimal ItemPrice { get; set; }
        public decimal MissingPrice { get; set; }
        public string ItemName { get; set; }

      //  public decimal MissingPrice { get; set; }

        public int AskQuantity { get; set; }
        public int StockInQty { get; set; }
        public bool IsDelivered { get; set; }

        public UserCanDoDto UserCanDoDto { get; set; }
        // Lists

        public List<MainItemDto> MainItems { get; set; }
        public List<SectionDto> Sections { get; set; }
        public List<SubItemDto> SubItems { get; set; }
        public List<LostReportClientDto> Clients { get; set; }
        public List<VendorDto> Vendors { get; set; }
    }

    public class LostReportClientDto
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
    }

    public class SellOrderLostItemsDto
    {
        public int BaseId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int AskQuantity { get; set; }
        public int StockInQty { get; set; }
        public bool IsDelivered { get; set; }
    }

    public class DeliveredItemVm{
        public int BaseId { get; set; }
        public bool IsDelivered { get; set; }
    }
}
