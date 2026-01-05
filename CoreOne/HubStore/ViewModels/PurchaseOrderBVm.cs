using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CoreOne.HubStore.ViewModels
{
    public class PurchaseOrderBVm
    {
        public int BaseId { get; set; }
        public int BaseIdForHeader { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "برجاء ادخال تاريخ المستند")]
        public DateTime DocDate { get; set; }


        public DateTime EntryDate { get; set; }


        [Required(ErrorMessage = "برجاء اختيار المورد")]
        public int? SupplierId { get; set; }

        public string SupplierName { get; set; }

        [Required(ErrorMessage = "برجاء ادخال رقم الأمر")]
        public int OrderNo { get; set; }

        public long? InvoiceId { get; set; }

        public string StatusName { get; set; }
        public int StatusId { get; set; }

        public decimal TotalValue { get; set; }

        public decimal VatValue { get; set; }
        public decimal VatPercent { get; set; }

        public decimal NetAfterTax { get; set; }

        public bool CreditPayment { get; set; }

        public DateTime? DueDate { get; set; }

        public int? PaymentPeriodDays { get; set; }

        public string BranchName { get; set; }

        [Required(ErrorMessage = "برجاء تحديد الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "مخزن")]
        public int? BranchStockId { get; set; }

        public string ShipmentTypeName { get; set; }
        [Required(ErrorMessage = "برجاء اختيار نوع الشحن")]
        public int? ShipmentTypeId { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "برجاء ادخال تاريخ التوصيل")]
        public DateTime DeliveryDate { get; set; }

        //public bool DirectShipping { get; set; }

        public string CustomerName { get; set; }

        public int? CustomerId { get; set; }

        public string Notes { get; set; }



        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }


        public IEnumerable<Supplier> SupplierList { get; set; }
        public IList<Customer> CustomerList { get; set; }
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<BranchStock> BranchStockList { get; set; }
        public IEnumerable<Item> ItemList { get; set; }
        public IEnumerable<ShipmentType> ShipmentTypeList { get; set; }
        public IEnumerable<Status> StatusList { get; set; }
        public IEnumerable<Package> PackageList { get; set; }
        public List<PurchaseOrderDetailB> PurchaseOrderDetailList { get; set; }



        public PurchaseOrderHeaderB PurchaseOrderHeader { get; set; }
        public PurchaseOrderDetailB PurchaseOrderDetail { get; set; }
        public Supplier Supplier { get; set; }
        public Customer Customer { get; set; }
        public List<string> PurchaseOrderList { get; set; }
        public List<string> ItemNameList { get; set; }



        public SelectList AllBranches { get; set; }
        public List<int> SelectedBranches { get; set; }
        public SelectList AllShipmentTypes { get; set; }
        public List<int> SelectedShipmentTypes { get; set; }

    }
}
