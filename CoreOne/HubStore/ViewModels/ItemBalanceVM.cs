using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemBalanceVM
    {

    }




    public class NewItemBalanceVM
    {
        public int ItemId { get; set; }
        public int BranchId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public int CurrentBalance { get; set; }
        public decimal TotalCurrentBalance { get; set; }
        public int? CostBaseId { get; set; }
        public int? BalanceBaseId { get; set; }
        public int ItemPackageId { get; set; }

    }
    public class NewItemBalanceVM2
    {
        public int ItemId { get; set; }
        public int BranchId { get; set; }
        public int ToBranchId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public int CurrentBalance { get; set; }
        public decimal TotalCurrentBalance { get; set; }
        public int? CostBaseId { get; set; }
        public int? BalanceBaseId { get; set; }
        public int ItemPackageId { get; set; }

    }
    public class NewTranferedItemBalanceVM
    {
        public int ItemId { get; set; }
        public int BranchId { get; set; }
        public int ToBranchId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public int CurrentBalance { get; set; }
        public decimal TotalCurrentBalance { get; set; }
        public int? CostBaseId { get; set; }
        public int? BalanceBaseId { get; set; }
        public int ItemPackageId { get; set; }

    }


    public class ItemTransactionVM
    {
        public int BaseId { get; set; }
        public string TransactionType { get; set; }
        public int TransactionTypeId { get; set; }
        public int ItemId { get; set; }
        public DateTime DocDate { get; set; }
        public string Remarks { get; set; }
        public int InQuantity { get; set; }
        public int InBonusQuantity { get; set; }
        public int OutQuantity { get; set; }
        public int OutBonusQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public decimal Price { get; set; }
        public decimal Balance { get; set; }
        public decimal OpenBalance { get; set; }
        public DateTime ActionDate { get; set; }
        //Generic property for Either ClientId or SupplierId
        //public int? SupplierId { get; set; }
        //public int? ClientId { get; set; }

        //Generic property for Either ClientName or SupplierName
        //public string SupplierName { get; set; }
        //public string ClientName { get; set; }

        public int ItemPackageId { get; set; }
        public string ItemPackageName { get; set; }
        public int LowistPackageBalance { get; set; }

        public int? SupplierClientId { get; set; }
        public string SupplierClientName { get; set; }

        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string UserData { get; set; }

        //public string UserData
        //{

        //    get => UserData.Split(";")[0].Split("=")[1];

        //    set => UserData = value;
        //}

        public DateTime? EntryDate { get; set; }

    }

    public class ItemsTransactionsDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string SectionName { get; set; }
        public string MainItemName { get; set; }
        public string SubItemName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public decimal StockInQuantity { get; set; }
        public decimal StockOutQuantity { get; set; }
        public decimal StockInReturnQuantity { get; set; }
        public decimal StockOutReturnQuantity { get; set; }
        public decimal Balance { get; set; }
    }

    public class ItemSheetVm
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ToDate { get; set; }

        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public int? ItemId { get; set; }
        public int? TransactionTypeId { get; set; }
        public string ItemName { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
    }

    public class ItemsTransactionsVm
    {
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime ToDate { get; set; }

        public int TransactionTypeIdStockIn { get; set; }
        public int TransactionTypeIdStockOut { get; set; }
        public int TransactionTypeIdStockInReturn { get; set; }
        public int TransactionTypeIdStockOutReturn { get; set; }
        public UserCanDoDto UserCanDoDto { get; set; }
    }
    public class ItemBalanceDto
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
    }

    public class BalanceAfterDeductionDto
    {
        public int ItemId { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpireDate { get; set; }
        public decimal ConsumerPrice { get; set; }
        public int Quantity { get; set; }
        public int PackageId { get; set; }
    }

    public class ItemCurrentBalanceDto
    {
        public int BalanceQuantity { get; set; }

        public decimal CostPrice { get; set; }

        public int BranchId { get; set; }

        public int ItemId { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }

        public int PackageId { get; set; }

        public decimal ConsumerPrice { get; set; }

        public string BatchNumber { get; set; }
    }
}