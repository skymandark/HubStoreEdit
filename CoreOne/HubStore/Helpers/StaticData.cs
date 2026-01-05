using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Dtos.UserDetail;

namespace CoreOne.HubStore.Helpers
{
    public class StaticData
    {
    }

    public class AuthApps
    {

        public const string MedicalStoreName = "MedicalStore";
        public const string PosName = "Pos";
        public const string PayrollName = "Payroll";
        public const string AdminName = "Admin";
        public const string HubStoreName = "HubStore";

        public const int MedicalStoreId = 1;
        public const int PosId = 2;
        public const int PayrollId = 3;
        public const int AdminId = 4;
        public const int HubStoreId = 5;

        public static readonly List<UserAppsDto> AllAppsLocal = new List<UserAppsDto>
        {
            new UserAppsDto()
            {
                ApplicationId = MedicalStoreId,
                ApplicationName = MedicalStoreName,
                ApplicationText = MedicalStoreName,
                ApplicationUrl = ApplicationsLinks.MedicalStoreLocal
            },
            new UserAppsDto()
            {
                ApplicationId = PosId,
                ApplicationName = PosName,
                ApplicationText = PosName,
                ApplicationUrl = ApplicationsLinks.PosLocal
            },
            new UserAppsDto()
            {
                ApplicationId = PayrollId,
                ApplicationName = PayrollName,
                ApplicationText = PayrollName,
                ApplicationUrl = ApplicationsLinks.PayrollLocal
            },
            new UserAppsDto()
            {
                ApplicationId = AdminId,
                ApplicationName = AdminName,
                ApplicationText = AdminName,
                ApplicationUrl = ApplicationsLinks.AdminLocal
            },
             new UserAppsDto()
            {
                ApplicationId = HubStoreId,
                ApplicationName = HubStoreName,
                ApplicationText = HubStoreName,
                ApplicationUrl = ApplicationsLinks.HubStoreLocal
            },
        };

        public static readonly List<UserAppsDto> AllAppsServer = new List<UserAppsDto>
        {
            new UserAppsDto()
            {
                ApplicationId = HubStoreId,
                ApplicationName = HubStoreName,
                ApplicationText = HubStoreName,
                ApplicationUrl = ApplicationsLinks.HubStoreServer
            },
            new UserAppsDto()
            {
                ApplicationId = PosId,
                ApplicationName = PosName,
                ApplicationText = PosName,
                ApplicationUrl = ApplicationsLinks.PosServer
            },
            new UserAppsDto()
            {
                ApplicationId = PayrollId,
                ApplicationName = PayrollName,
                ApplicationText = PayrollName,
                ApplicationUrl = ApplicationsLinks.PayrollServer
            },
            new UserAppsDto()
            {
                ApplicationId = AdminId,
                ApplicationName = AdminName,
                ApplicationText = AdminName,
                ApplicationUrl = ApplicationsLinks.AdminServer
            }
        };
    }

    public class ApplicationsLinks
    {
        //Local Links
        public const string MedicalStoreLocal = "http://localhost:8088";
        public const string PosLocal = "http://localhost:8099";
        public const string PayrollLocal = "http://localhost:53786";
        public const string IdentityLocal = "http://localhost:7000";
        public const string IdentityLocalLogin = "http://localhost:7000/Account/Login";
        public const string AdminLocal = "http://localhost:9000";
        public const string HubStoreLocal = "http://localhost:8066";

        //Server Links
        public const string HubStoreServer = "http://192.168.95.75:8066";
        public const string PosServer = "http://10.0.10.101:8099";
        public const string PayrollServer = "http://10.0.10.101:53786";
        public const string IdentityServer = "http://192.168.95.75:7000";
        public const string IdentityServerLogin = "http://192.168.95.75:7000/Account/Login";
        public const string AdminServer = "http://192.168.95.75:9000";

    }
    public class UserFlagData
    {
        public const int SendVoid = 3;   //حذف صنف من المبيعات
        public const int SendVoidTradable = 4;   //حذف صنف غير قابل للتداول
        public const int AddPrecedentDates = 7;   //إضافة تواريخ سابقة
        public const int SalesAndPosTogether = 8;   //مبيعات وكاشير معاً
        public const int AddUnderZeroStock = 11;   //إضافة أرصدة بزيرو أو سالب-POS
        public const int AddPromotionDiscount = 12;   // إضافة خصم عرض
        public const int IgnorePinCode = 14;   // تجاهل إدخال Pin Code
        public const int ExportExcel = 15;   // ExportExcel
    }
    public class TransactionTypeData
    {
        public const int PurchaseOrder = 1;
        public const int StockIn = 2;
        public const int SupplierInvoice = 3;
        public const int PurchaseOrderReturn = 4;
        public const int SupplierClaim = 5;
        public const int SellOrder = 6;
        public const int StockOut = 7;
        public const int ClientInvoice = 8;
        public const int StockOutReturn = 9;
        public const int ClientClaim = 10;
        public const int Transfer = 11;
        public const int DirectPO_StockIn_Invoice = 12;
        public const int DirectSell = 13;
        public const int DirectPurchaseOrder = 14;
        public const int StockInReturn = 15;
    }

    public static class PaymentTypeGl
    {
        public const int Normal = 1; // عادي
        public const int Monetary = 2; // نقدي
        public const int Expired = 3;  // منتهي الصلاحية -- محروق

        public static readonly List<PaymentTypeGlDto> PaymentTypeGlList = new List<PaymentTypeGlDto>
        {
            new PaymentTypeGlDto()
            {
                Id = Normal,
                NameArab = "عادي",
                NameEnglish = "Normal"
            },
            new PaymentTypeGlDto()
            {
                Id = Monetary,
                NameArab = "نقدي",
                NameEnglish = "Monetary"
            },
            new PaymentTypeGlDto()
            {
                Id = Expired,
                NameArab = "منتهي الصلاحية -- محروق",
                NameEnglish = "Expired"
            }
        };
    }
    public static class SectionTypeGl
    {
        public const int Medicines = 1020301; // مخزون ادويه
        public const int Cosmetics = 1020302; // مخزون مستحضرات
        public const int Accessories = 1020303;  // مخزون مستلزمات


        public static readonly List<SectionTypeGlDto> PaymentTypeGlList = new List<SectionTypeGlDto>
        {
            new SectionTypeGlDto()
            {
                Id = Medicines,
                NameArab = "مخزون ادويه",
                NameEnglish = "Medicines"
            },
            new SectionTypeGlDto()
            {
                Id = Cosmetics,
                NameArab = "مخزون مستحضرات",
                NameEnglish = "Cosmetics"
            },
            new SectionTypeGlDto()
            {
                Id = Accessories,
                NameArab = "مخزون مستلزمات",
                NameEnglish = "Accessories"
            }
        };
    }

    public class GlStaticData
    {
        public const int BranchAccount = 10203;  //حساب رئيسي بضاعة بالمخزن
        public const int ClientAccount = 20101;  // رئيسي عملاء
        public const int SupplierAccount = 20102;  // رئيسي موردين
    }
    public class CompanyData
    {
        public const string Name = "AlNOUR PHARMA";
    }

    public static class LogData
    {
        public const string PurchaseOrderHeaders = "PurchaseOrderHeaders";
        public const string PurchaseOrderHeadersRequest = "PurchaseOrderHeadersRequest";
        public const string DirectPurchaseOrderHeadersRequest = "DirectPurchaseOrderHeadersRequest";
        public const string PurchaseOrderDetails = "PurchaseOrderDetails";
        public const string PurchaseOrderDetailsRequest = "PurchaseOrderDetailsRequest";
        public const string DirectPurchaseOrderDetailsRequest = "DirectPurchaseOrderDetailsRequest";
        public const string StockInHeaders = "StockInHeaders";
        public const string StockInHeadersRequest = "StockInHeadersRequest";
        public const string StockInDetails = "StockInDetails";
        public const string StockInDetailsRequest = "StockInDetailsRequest";
        public const string SupplierInvoiceHeaders = "SupplierInvoiceHeaders";
        public const string SupplierInvoiceHeadersRequest = "SupplierInvoiceHeadersRequest";
        public const string SupplierInvoiceDetails = "SupplierInvoiceDetails";
        public const string SupplierInvoiceDetailsRequest = "SupplierInvoiceDetailsRequest";
        public const string StockInReturnHeaders = "StockInReturnHeaders";
        public const string StockInReturnHeadersRequest = "StockInReturnHeadersRequest";
        public const string StockInReturnDetails = "StockInReturnDetails";
        public const string StockInReturnDetailsRequest = "StockInReturnDetailsRequest";
        public const string SupplierClaimHeaders = "SupplierClaimHeaders";
        public const string SupplierClaimHeadersRequest = "SupplierClaimHeadersRequest";
        public const string SupplierClaimDetails = "SupplierClaimDetails";
        public const string SupplierClaimDetailsRequest = "SupplierClaimDetailsRequest";
        public const string SalesHeaders = "SalesHeaders";
        public const string SalesDetails = "SalesDetails";
        public const string SalesReturnHeaders = "SalesReturnHeaders";
        public const string SalesReturnDetails = "SalesReturnDetails";
        public const string ItemCurrentBalances = "ItemCurrentBalances";
        public const string ItemCosts = "ItemCosts";
        public const string FinTransactions = "FinTransactions";
        public const string FinOpenBalance = "FinOpenBalances";
        public const string FinBankDef = "FinBankDef";
        public const string ItemOpenBalances = "ItemOpenBalances";
        public const string SellOrderHeaders = "SellOrderHeaders";
        public const string SellOrderHeadersRequest = "SellOrderHeadersRequest";
        public const string SellOrderDetails = "SellOrderDetails";
        public const string SellOrderDetailsRequest = "SellOrderDetailsRequest";
        public const string StockOutHeaders = "StockOutHeaders";
        public const string StockOutHeadersRequest = "StockOutHeadersRequest";
        public const string StockOutDetails = "StockOutDetails";
        public const string StockOutDetailsRequest = "StockOutDetailsRequest";
        public const string ClientInvoiceHeaders = "ClientInvoiceHeaders";
        public const string ClientInvoiceHeadersRequest = "ClientInvoiceHeadersRequest";
        public const string ClientInvoiceDetails = "ClientInvoiceDetails";
        public const string ClientInvoiceDetailsRequest = "ClientInvoiceDetailsRequest";
        public const string StockOutReturnHeaders = "StockOutReturnHeaders";
        public const string StockOutReturnHeadersRequest = "StockOutReturnHeadersRequest";
        public const string StockOutReturnDetails = "StockOutReturnDetails";
        public const string StockOutReturnDetailsRequest = "StockOutReturnDetailsRequest";
        public const string ReplenishmentHeaders = "ReplenishmentHeaders";
        public const string ReplenishmentDetails = "ReplenishmentDetails";
        public const string BranchShifts = "BranchShifts";
        public const string GlobalTransferheaders = "GlobalTransferheaders";
        public const string DirectInvoicesAndStockInHeaderRequest = "DirectInvoicesAndStockInHeaderRequest";
        public const string DirectInvoicesAndStockInDetailsRequest = "DirectInvoicesAndStockInDetailsRequest";
        public const string ClientClaimHeaders = "ClientClaimHeaders";
        public const string ClientClaimHeadersRequest = "ClientClaimHeadersRequest";
        public const string ClientClaimDetails = "ClientClaimDetails";
        public const string ClientClaimDetailsRequest = "ClientClaimDetailsRequest";
        public const string TransferOrderHeaders = "TransferOrderHeaders";
        public const string TransferOrderHeadersRequest = "TransferOrderHeadersRequest";
        public const string TransferOrderDetails = "TransferOrderDetails";
        public const string TransferOrderDetailsRequest = "TransferOrderDetailsRequest";

        public static readonly List<LogDataDto> LogDataList = new List<LogDataDto> {
            new LogDataDto() {Name = "PurchaseOrderHeaders", Value = "PurchaseOrderHeaders"},
            new LogDataDto() {Name = "PurchaseOrderDetails", Value = "PurchaseOrderDetails"},
            new LogDataDto() {Name = "StockInHeaders", Value = "StockInHeaders"},
            new LogDataDto() {Name = "StockInDetails", Value = "StockInDetails"},
            new LogDataDto() {Name = "SupplierInvoiceHeaders", Value = "SupplierInvoiceHeaders"},
            new LogDataDto() {Name = "SupplierInvoiceDetails", Value = "SupplierInvoiceDetails"},
            new LogDataDto() {Name = "StockInReturnHeaders", Value = "StockInReturnHeaders"},
            new LogDataDto() {Name = "StockInReturnDetails", Value = "StockInReturnDetails"},
            new LogDataDto() {Name = "SupplierClaimHeaders", Value = "SupplierClaimHeaders"},
            new LogDataDto() {Name = "SupplierClaimDetails", Value = "SupplierClaimDetails"},
            new LogDataDto() {Name = "SalesHeaders", Value = "SalesHeaders"},
            new LogDataDto() {Name = "SalesDetails", Value = "SalesDetails"},
            new LogDataDto() {Name = "SalesReturnHeaders", Value = "SalesReturnHeaders"},
            new LogDataDto() {Name = "SalesReturnDetails", Value = "SalesReturnDetails"},
            new LogDataDto() {Name = "ItemCurrentBalances", Value = "ItemCurrentBalances"},
            new LogDataDto() {Name = "ItemCosts", Value = "ItemCosts"},
            new LogDataDto() {Name = "FinTransactions", Value = "FinTransactions"},
            new LogDataDto() {Name = "FinOpenBalances", Value = "FinOpenBalances"},
            new LogDataDto() {Name = "FinBankDef", Value = "FinBankDef"},
            new LogDataDto() {Name = "ItemOpenBalances", Value = "ItemOpenBalances"},
            new LogDataDto() {Name = "SellOrderHeaders", Value = "SellOrderHeaders"},
            new LogDataDto() {Name = "SellOrderDetails", Value = "SellOrderDetails"},
            new LogDataDto() {Name = "StockOutHeaders", Value = "StockOutHeaders"},
            new LogDataDto() {Name = "StockOutDetails", Value = "StockOutDetails"},
            new LogDataDto() {Name = "ClientInvoiceHeaders", Value = "ClientInvoiceHeaders"},
            new LogDataDto() {Name = "ClientInvoiceDetails", Value = "ClientInvoiceDetails"},
            new LogDataDto() {Name = "StockOutReturnHeaders", Value = "StockOutReturnHeaders"},
            new LogDataDto() {Name = "StockOutReturnDetails", Value = "StockOutReturnDetails"},
            new LogDataDto() {Name = "ReplenishmentHeaders", Value = "ReplenishmentHeaders"},
            new LogDataDto() {Name = "ReplenishmentDetails", Value = "ReplenishmentDetails"},
            new LogDataDto(){ Name = "BranchShifts", Value = "BranchShifts"},
            new LogDataDto(){ Name = "GlobalTransferheaders", Value = "GlobalTransferheaders"},
            new LogDataDto(){ Name = "DirectInvoicesAndStockInHeader", Value = "DirectInvoicesAndStockInHeader"},
            new LogDataDto(){ Name = "ClientClaimHeaders", Value = "ClientClaimHeaders"},
            new LogDataDto(){ Name = "ClientClaimDetails", Value = "ClientClaimDetails"},
            new LogDataDto(){ Name = "TransferOrderHeaders", Value = "TransferOrderHeaders"},
            new LogDataDto(){ Name = "TransferOrderDetails", Value = "TransferOrderDetails"}
        };
    }

    public class RequestData
    {
        //Supplier Cycle

        public const int PurchaseOrderHeaderRequestDef = 1;
        public const int PurchaseOrderDetailRequestDef = 2;
        public const int PurchaseOrderApprovedDef = 1;
        public const int PurchaseOrderPendingStep = 1;
        public const int PurchaseOrderPendingStatus = 1;
        public const int PurchaseOrderApprovedStep = 2;
        public const int PurchaseOrderApprovedStatus = 4;
        public const int PurchaseOrderDeclinedStatus = 3;

        public const int StockInHeaderRequestDef = 3;
        public const int StockInDetailRequestDef = 4;
        public const int StockInApprovedDef = 2;
        public const int StockInPendingStep = 6;
        public const int StockInPendingStatus = 8;
        public const int StockInApprovedStep = 7;
        public const int StockInApprovedStatus = 9;
        public const int StockInDeclinedStatus = 10;

        public const int SupplierInvoiceHeaderRequestDef = 5;
        public const int SupplierInvoiceDetailRequestDef = 6;
        public const int SupplierInvoiceApprovedDef = 3;
        public const int SupplierInvoicePendingStep = 8;
        public const int SupplierInvoicePendingStatus = 12;
        public const int SupplierInvoiceApprovedStep = 9;
        public const int SupplierInvoiceApprovedStatus = 13;
        public const int SupplierInvoiceDeclinedStatus = 14;


        public const int SupplierClaimHeaderRequestDef = 9;
        public const int SupplierClaimDetailRequestDef = 10;
        public const int SupplierClaimApprovedDef = 5;
        public const int SupplierClaimPendingStep = 12;
        public const int SupplierClaimPendingStatus = 20;
        public const int SupplierClaimApprovedStep = 13;
        public const int SupplierClaimApprovedStatus = 21;
        public const int SupplierClaimDeclinedStatus = 22;


        public const int StockInReturnHeaderRequestDef = 21;
        public const int StockInReturnDetailRequestDef = 22;
        public const int StockInReturnApprovedDef = 11;
        public const int StockInReturnPendingStep = 27;
        public const int StockInReturnPendingStatus = 47;
        public const int StockInReturnApprovedStep = 28;
        public const int StockInReturnApprovedStatus = 48;
        public const int StockInReturnDeclinedStatus = 49;

        public const int DirectStockInHeaderRequestDef = 25;
        public const int DirectStockInDetailRequestDef = 26;
        public const int DirectStockInApprovedDef = 13;
        public const int DirectStockInPendingStep = 31;
        public const int DirectStockInPendingStatus = 51;
        public const int DirectStockInApprovedStep = 32;
        public const int DirectStockInApprovedStatus = 52;
        public const int DirectStockInDeclinedStatus = 53;
        public const int DirectStockInFinalStatus = 54;


        //Client Cycle
        public const int SellOrderHeaderRequestDef = 11;
        public const int SellOrderDetailRequestDef = 12;
        public const int SellOrderApprovedDef = 6;
        public const int SellOrderPendingStep = 14;
        public const int SellOrderPendingStatus = 24;
        public const int SellOrderApprovedStep = 15;
        public const int SellOrderApprovedStatus = 25;
        public const int SellOrderDeclinedStatus = 26;

        public const int StockOutHeaderRequestDef = 15;
        public const int StockOutDetailRequestDef = 16;
        public const int StockOutApprovedDef = 7;
        public const int StockOutPendingStep = 19;
        public const int StockOutPendingStatus = 31;
        public const int StockOutApprovedStep = 20;
        public const int StockOutApprovedStatus = 32;
        public const int StockOutDeclinedStatus = 33;

        public const int StockOutReturnHeaderRequestDef = 13;
        public const int StockOutReturnDetailRequestDef = 14;
        public const int StockOutReturnApprovedDef = 8;
        public const int StockOutReturnPendingStep = 21;
        public const int StockOutReturnPendingStatus = 35;
        public const int StockOutReturnApprovedStep = 22;
        public const int StockOutReturnApprovedStatus = 36;
        public const int StockOutReturnDeclinedStatus = 37;

        public const int ClientInvoiceHeaderRequestDef = 17;
        public const int ClientInvoiceDetailRequestDef = 18;
        public const int ClientInvoiceApprovedDef = 9;
        public const int ClientInvoicePendingStep = 23;
        public const int ClientInvoicePendingStatus = 39;
        public const int ClientInvoiceApprovedStep = 24;
        public const int ClientInvoiceApprovedStatus = 40;
        public const int ClientInvoiceDeclinedStatus = 41;

        public const int ClientClaimHeaderRequestDef = 19;
        public const int ClientClaimDetailRequestDef = 20;
        public const int ClientClaimApprovedDef = 10;
        public const int ClientClaimPendingStep = 25;
        public const int ClientClaimPendingStatus = 43;
        public const int ClientClaimApprovedStep = 26;
        public const int ClientClaimApprovedStatus = 44;
        public const int ClientClaimDeclinedStatus = 45;

        public const int TransferOrderHeaderRequestDef = 23;
        public const int TransferOrderDetailRequestDef = 24;
        public const int TransferOrderApprovedDef = 12;
        public const int TransferOrderPendingStep = 29;
        public const int TransferOrderPendingStatus = 55;
        public const int TransferOrderApprovedStep = 30;
        public const int TransferOrderApprovedStatus = 56;
        public const int TransferOrderDeclinedStatus = 57;
        public const int TransferOrderFinalStatus = 58;
    }
}
