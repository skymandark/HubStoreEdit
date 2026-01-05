using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using CoreOne.HubStore.Domain;

namespace CoreOne.HubStore.ViewModels
{
    public class PurchaseOrderDetailVm
    {
        public int PurchaseOrderId { get; set; }

        public int Serial { get; set; }

        public int ItemName { get; set; }


        public int BranchName { get; set; }


        public decimal Quantity { get; set; }

        public int PackageName { get; set; }


        public decimal Price { get; set; }

        public decimal TotalValue { get; set; }

        public bool VatIncluded { get; set; }


        public IEnumerable<Package> PackageList { get; set; }
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<Item> ItemList { get; set; }


        public PurchaseOrderDetail PurchaseOrderDetail { get; set; }
        public List<string> PurchaseOrderDetailList { get; set; }


    }
}
