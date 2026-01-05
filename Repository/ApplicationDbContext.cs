using CoreOne.HubStore.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Repository
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<ActiveIngredient> ActiveIngredients { get; set; }
        public DbSet<ActiveIngredientFlagDef> ActiveIngredientFlagDefs { get; set; }
        public DbSet<ActiveIngredientFlagDetail> ActiveIngredientFlagDetails { get; set; }
        public DbSet<ActiveIngredientFlagType> ActiveIngredientFlagTypes { get; set; }
        public DbSet<FlagNature> FlagNatures { get; set; }
        public DbSet<FlagType> FlagTypes { get; set; }
        public DbSet<MainItem> MainItems { get; set; }
        public DbSet<MainItemFlagDef> MainItemFlagDefs { get; set; }
        public DbSet<MainItemFlagDetail> MainItemFlagDetails { get; set; }
        public DbSet<MainItemFlagType> MainItemFlagTypes { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<SectionFlagDef> SectionFlagDef { get; set; }
        public DbSet<SectionFlagDetail> SectionFlagDetails { get; set; }
        public DbSet<SectionFlagType> SectionFlagTypes { get; set; }
        public DbSet<SubItem> SubItems { get; set; }
        public DbSet<SubItemFlagDef> SubItemFlagDef { get; set; }
        public DbSet<SubItemFlagDetail> SubItemFlagDetails { get; set; }
        public DbSet<SubItemFlagType> SubItemFlagTypes { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<BranchType> BranchTypes { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<BranchContractInfo> BranchContractInfos { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<SupplierCategory> SupplierCategories { get; set; }
        public DbSet<SupplierContractInfo> SupplierContractInfos { get; set; }
        public DbSet<CreditPaymentDef> CreditPaymentDefs { get; set; }
        public DbSet<TradePolicy> TradePolicies { get; set; }
        public DbSet<Dealer> Dealers { get; set; }
        public DbSet<ClientCategory> ClientCategories { get; set; }
        public DbSet<DoctorGrade> DoctorGrades { get; set; }
        public DbSet<MedicineForm> MedicineForms { get; set; }
        public DbSet<SocialInsurance> SocialInsurances { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<TradeType> TradeTypes { get; set; }
        public DbSet<ItemDiscount> ItemDiscounts { get; set; }
        public DbSet<ItemsStockArea> ItemsStockAreas { get; set; }
        public DbSet<ScientificGroup> ScientificGroups { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<HowToUse> HowToUses { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; }
        public DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
        public DbSet<PurchaseOrderHeaderB> PurchaseOrderHeadersB { get; set; }
        public DbSet<PurchaseOrderDetailB> PurchaseOrderDetailsB { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<ShipmentType> ShipmentTypes { get; set; }
        public DbSet<SupplierItemPrice> SupplierItemPrices { get; set; }
        public DbSet<SupplierItem> SupplierItems { get; set; }
        public DbSet<SupplierItemDiscount> SupplierItemDiscounts { get; set; }
        public DbSet<SupplierInvoiceDiscount> SupplierInvoiceDiscounts { get; set; }
        public DbSet<SupplyPeriodType> SupplyPeriodTypes { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ClientBranch> ClientBranches { get; set; }
        public DbSet<ContractDiscountType> ContractDiscountTypes { get; set; }
        public DbSet<ContractType> ContractTypes { get; set; }
        public DbSet<ClientSuspendedDef> ClientSuspendedDefs { get; set; }
        public DbSet<Truck> Trucks { get; set; }
        public DbSet<ItemFlagMaster> ItemFlagMasters { get; set; }
        public DbSet<ItemFlagDetail> ItemFlagDetails { get; set; }
        public DbSet<ItemFlagValue> ItemFlagValues { get; set; }
        public DbSet<DistrictTruck> DistrictTrucks { get; set; }
        public DbSet<SystemUtility> SystemUtilities { get; set; }
        public DbSet<StockInHeader> StockInHeaders { get; set; }
        public DbSet<StockInDetail> StockInDetails { get; set; }
        public DbSet<StockInHeaderB> StockInHeadersB { get; set; }
        public DbSet<StockInDetailB> StockInDetailsB { get; set; }
        public DbSet<RequestDef> RequestDefs { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<SupplierInvoiceHeader> SupplierInvoiceHeaders { get; set; }
        public DbSet<SupplierInvoiceDetail> SupplierInvoiceDetails { get; set; }
        public DbSet<PurchaseOrderReturnHeader> PurchaseOrderReturnHeaders { get; set; }
        public DbSet<PurchaseOrderReturnDetail> PurchaseOrderReturnDetails { get; set; }
        public DbSet<SupplierClaimHeader> SupplierClaimHeaders { get; set; }
        public DbSet<SupplierClaimDetail> SupplierClaimDetails { get; set; }
        public DbSet<SupplierClaimContent> SupplierClaimContents { get; set; }
        public DbSet<SupplierClaimDocType> SupplierClaimDocTypes { get; set; }
        public DbSet<ItemOpenBalance> ItemOpenBalances { get; set; }
        public DbSet<SellOrderHeader> SellOrderHeaders { get; set; }
        public DbSet<SellOrderDetails> SellOrderDetails { get; set; }
        public DbSet<StockOutHeader> StockOutHeaders { get; set; }
        public DbSet<StockOutDetail> StockOutDetails { get; set; }
        public DbSet<ClientInvoiceHeader> ClientInvoiceHeaders { get; set; }
        public DbSet<ClientInvoiceDetail> ClientInvoiceDetails { get; set; }
        public DbSet<StockOutReturnHeader> StockOutReturnHeaders { get; set; }
        public DbSet<StockOutReturnDetail> StockOutReturnDetails { get; set; }
        public DbSet<TransactionType> TransactionTypes { get; set; }

        public DbSet<PackageTransactionType> packageTransactionTypes { get; set; }
        public DbSet<ClientItemPrice> ClientItemPrices { get; set; }
        public DbSet<ItemType> ItemTypes { get; set; }
        public DbSet<ImportType> ImportTypes { get; set; }

        public DbSet<ClientClaimHeader> ClientClaimHeaders { get; set; }
        public DbSet<ClientClaimDetail> ClientClaimDetails { get; set; }
        public DbSet<ClientClaimContent> ClientClaimContents { get; set; }

        public DbSet<ItemCurrentBalance> ItemCurrentBalances { get; set; }
        public DbSet<ItemCost> ItemCosts { get; set; }

        public DbSet<StockInReturnHeader> StockInReturnHeaders { get; set; }
        public DbSet<StockInReturnDetail> StockInReturnDetails { get; set; }

        public DbSet<ApplicationSettingMaster> ApplicationSettingMasters { get; set; }
        public DbSet<ApplicationSettingDetail> ApplicationSettingDetails { get; set; }
        public DbSet<ApplicationSettingValue> ApplicationSettingValues { get; set; }
        public DbSet<SectionType> SectionTypes { get; set; }
        public DbSet<SectionMainItem> SectionMainItems { get; set; }
        public DbSet<SectionMainSubItem> SectionMainSubItems { get; set; }

        public DbSet<DocHeader> DocHeaders { get; set; }
        public DbSet<DocDetail> DocDetails { get; set; }
        public DbSet<ReturnReason> ReturnReasons { get; set; }
        public DbSet<OrdersStatusDef> OrdersStatusDefs { get; set; }
        public DbSet<FormsTemp> FormsTemps { get; set; }

        public DbSet<ItemActiveingred> ItemActiveingreds { get; set; }

        public DbSet<Log> Logs { get; set; }

        public DbSet<DataTemp> DataTemps { get; set; }
        //public DbSet<TitleApi> TitleApis { get; set; }
        //public DbSet<StockTakingApi> StockTakingApis { get; set; }
        //public DbSet<AndroidVersion> AndroidVersions { get; set; }
        //public DbSet<MobileUserInfo> MobileUserInfos { get; set; }
        public DbSet<MessagePortalType> MessagePortalTypes { get; set; }
        public DbSet<MessagePortal> MessagePortal { get; set; }
        //public DbSet<InvTitle> InvTitles { get; set; }

        public DbSet<TransferOrderHeader> TransferOrderHeaders { get; set; }
        public DbSet<TransferOrderDetail> TransferOrderDetails { get; set; }

        public DbSet<TransferOrderStatus> TransferOrderStatuses { get; set; }

        public DbSet<BranchClassification> BranchClassifications { get; set; }
        public DbSet<StockOutReview> StockOutReviews { get; set; }
        public DbSet<ReceiptType> ReceiptTypes { get; set; }
        public DbSet<SellOrderBonusLevel> SellOrderBonusLevels { get; set; }
        public DbSet<ClientItemQuota> ClientItemQuotas { get; set; }
        public DbSet<ClientRequestedItem> ClientRequestedItems { get; set; }
        public DbSet<ClientSubCategory> ClientSubCategories { get; set; }

        public DbSet<PosFinTransType> PosFinTransTypes { get; set; }

        public DbSet<PosFinTransaction> PosFinTransactions { get; set; }
        public DbSet<TrafficLine> TrafficLines { get; set; }
        public DbSet<Day> Days { get; set; }
        public DbSet<DistributionCycle> DistributionCycles { get; set; }
        public DbSet<CarCostDef> CarCostDefs { get; set; }
        public DbSet<CarCost> CarCosts { get; set; }

        public DbSet<PosStockIn> PosStockIns { get; set; }
        public DbSet<CriticalLog> CriticalLogs { get; set; }
        public DbSet<PharmaReplenishmentHeader> PharmaReplenishmentHeader { get; set; }
        public DbSet<PharmaReplenishmentDetail> PharmaReplenishmentDetail { get; set; }
        public DbSet<PharmacyGlobalTransferHeader> PharmacyGlobalTransferHeaders { get; set; }
        public DbSet<PharmacyGlobalTransferOrderDetail> PharmacyGlobalTransferOrderDetails { get; set; }
        public DbSet<PharmacyTransferOrderStockInHeader> PharmacyTransferOrderStockInHeaders { get; set; }
        public DbSet<PharmacyTransferOrderStockInDetail> PharmacyTransferOrderStockInDetails { get; set; }
        public DbSet<CRMCaller> CRMCallers { get; set; }
        public DbSet<ItemPriceHistory> ItemPriceHistories { get; set; }
        public DbSet<ClientNationality> ClientNationalities { get; set; }
        public DbSet<ItemPackage> ItemPackages { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            #region FluentAPI
            //PurchaseOrderHeader Composite Keys
            builder.Entity<PurchaseOrderHeader>().HasAlternateKey(c => new
            {
                c.ReceiptId,
                c.ReceiptTypeId
            }).HasName("IX_PurchaseOrderHeader");

            //StockInHeader Composite Keys
            builder.Entity<StockInHeader>().HasAlternateKey(c => new
            {
                c.ReceiptId,
                c.ReceiptTypeId
            }).HasName("IX_StockInHeader");

            //StockInReturnHeader Composite Keys
            builder.Entity<StockInReturnHeader>().HasAlternateKey(c => new
            {
                c.ReceiptId,
                c.ReceiptTypeId
            }).HasName("IX_StockInReturnHeader");

            //SupplierInvoiceHeader Composite Keys
            builder.Entity<SupplierInvoiceHeader>().HasAlternateKey(c => new
            {
                c.ReceiptId,
                c.ReceiptTypeId
            }).HasName("IX_SupplierInvoiceHeader");

            //SellOrderHeader Composite Keys
            builder.Entity<SellOrderHeader>().HasAlternateKey(c => new
            {
                c.ReceiptId,
                c.ReceiptTypeId
            }).HasName("IX_SellOrderHeader");

            //StockOutHeader Composite Keys
            builder.Entity<StockOutHeader>().HasAlternateKey(c => new
            {
                c.ReceiptId,
                c.ReceiptTypeId
            }).HasName("IX_StockOutHeader");

            //StockOutReturnHeader Composite Keys
            builder.Entity<StockOutReturnHeader>().HasAlternateKey(c => new
            {
                c.ReceiptId,
                c.ReceiptTypeId
            }).HasName("IX_StockOutReturnHeader");

            //ClientInvoiceHeader Composite Keys
            builder.Entity<ClientInvoiceHeader>().HasAlternateKey(c => new
            {
                c.ReceiptId,
                c.ReceiptTypeId
            }).HasName("IX_ClientInvoiceHeader");

            ////PosFinTransaction Composite Keys
            //builder.Entity<PosFinTransaction>().HasAlternateKey(c => new
            //{
            //    c.ShiftDate,
            //    c.ShiftId,
            //    c.PosTransTypeId
            //}).HasName("IX_PosFinTransaction");


            //ItemOpenBalance Composite Keys
            //builder.Entity<ItemOpenBalance>()
            //    .HasKey(x => new { x.BaseId });


            //builder.Entity<ItemOpenBalance>().HasAlternateKey(c => new
            //{
            //    c.ItemId,
            //    c.BranchId,
            //    c.ConsumerPrice,
            //    c.ExpireDate,
            //    c.BatchNumber,
            //    c.PackageId
            //}).HasName("IX_ItemOpenBalance");

            //ItemCurrentBalance Unique Constraints
            //builder.Entity<ItemCurrentBalance>().HasAlternateKey(c => new
            //{
            //    c.ItemId,
            //    c.BranchId,
            //    c.ConsumerPrice,
            //    c.ExpireDate,
            //    c.BatchNumber,
            //    c.PackageId
            //}).HasName("IX_ItemCurrentBalance");



            //builder.Entity<StockInDetail>().HasAlternateKey(c => new
            //{
            //    c.Price,
            //    c.ConsumerPrice,
            //    c.BatchNumber,
            //    c.ExpireDate,
            //    c.StockInId,
            //    c.PackageId,
            //    c.ItemId
            //}).HasName("IX_StockInDetail");



            //builder.Entity<StockOutDetail>().HasAlternateKey(c => new
            //{
            //    c.Price,
            //    c.ConsumerPrice,
            //    c.BatchNumber,
            //    c.ExpireDate,
            //    c.StockOutHeaderId,
            //    c.PackageId,
            //    c.ItemId
            //}).HasName("IX_StockOutDetail");


            //builder.Entity<StockOutReturnDetail>().HasAlternateKey(c => new
            //{
            //    c.Price,
            //    c.ConsumerPrice,
            //    c.BatchNumber,
            //    c.ExpireDate,
            //    c.StockOutReturnHeaderId,
            //    c.PackageId,
            //    c.ItemId
            //}).HasName("IX_StockOutReturnDetail");


            //builder.Entity<StockInReturnDetail>().HasAlternateKey(c => new
            //{
            //    c.Price,
            //    c.ConsumerPrice,
            //    c.BatchNumber,
            //    c.ExpireDate,
            //    c.StockInReturnHeaderId,
            //    c.PackageId,
            //    c.ItemId

            //}).HasName("IX_StockInReturnDetail");



            #endregion

            //Import Types
            base.OnModelCreating(builder);
            builder.Entity<ImportType>().HasData(
                            new ImportType { BaseId = 1, NameArab = "محلى", NameEng = "Local" },
                            new ImportType { BaseId = 2, NameArab = "مستورد", NameEng = "Imported" },
                            new ImportType { BaseId = 3, NameArab = "الكل", NameEng = "All" }

                            );

            //CarCostDefs
            base.OnModelCreating(builder);
            builder.Entity<CarCostDef>().HasData(
                            new CarCostDef { BaseId = 1, NameArab = "تزويد وقود", NameEng = "تزويد وقود" },
                            new CarCostDef { BaseId = 2, NameArab = "غيار زيت", NameEng = "غيار زيت" },
                            new CarCostDef { BaseId = 3, NameArab = "صيانة", NameEng = "صيانة" },
                            new CarCostDef { BaseId = 4, NameArab = "إصلاح", NameEng = "إصلاح" },
                            new CarCostDef { BaseId = 5, NameArab = "أخري", NameEng = "أخري" }
                            );



            //ClientItemPrices

            base.OnModelCreating(builder);
            builder.Entity<ItemType>().HasData(
                            new ItemType { BaseId = 1, NameArab = "قسم رئيسى", NameEng = "Department" },
                            new ItemType { BaseId = 2, NameArab = "قسم فرعى", NameEng = "MainItems" },
                            new ItemType { BaseId = 3, NameArab = "مجموعات الأصناف", NameEng = "SubItems" },
                            new ItemType { BaseId = 4, NameArab = "اصناف", NameEng = "Items" }
                            );


            //Dealer
            base.OnModelCreating(builder);
            builder.Entity<Dealer>().HasData(
                            new Dealer { BaseId = 1, NameArab = "شركات تأمين", NameEng = "Insurance Company" },
                            new Dealer { BaseId = 2, NameArab = "دكاترة", NameEng = "Doctors" }
                        );

            //SupplierClaimDocType
            base.OnModelCreating(builder);
            builder.Entity<SupplierClaimDocType>().HasData(
                            new SupplierClaimDocType { BaseId = 1, NameArab = "فاتورة مورد", NameEng = "فاتورة مورد" },
                            new SupplierClaimDocType { BaseId = 2, NameArab = "كميات لم يتم استلامها", NameEng = "كميات لم يتم استلامها" },
                            new SupplierClaimDocType { BaseId = 3, NameArab = "مرتجع", NameEng = "مرتجع" }
                        );

            //ClientCategory
            base.OnModelCreating(builder);
            builder.Entity<ClientCategory>().HasData(
                            new ClientCategory { BaseId = 1, NameArab = "توريدات", NameEng = "Supplies" },
                            new ClientCategory { BaseId = 2, NameArab = "وكلاء", NameEng = "Agents" }
                        );

            //ContractType
            base.OnModelCreating(builder);
            builder.Entity<ContractType>().HasData(
                            new ContractType { BaseId = 1, NameArab = "شهري", NameEng = "Monthly" },
                            new ContractType { BaseId = 2, NameArab = "ربع سنوي", NameEng = "Semi-Annual" },
                            new ContractType { BaseId = 3, NameArab = "سنوي", NameEng = "Annual" }
                        );

            //ContractDiscountType
            base.OnModelCreating(builder);
            builder.Entity<ContractDiscountType>().HasData(
                            new ContractDiscountType { BaseId = 1, NameArab = "من إجمالي الإذن قبل الخصم" },
                            new ContractDiscountType { BaseId = 2, NameArab = "من إجمالي الإذن بعد الخصم" },
                            new ContractDiscountType { BaseId = 3, NameArab = "من إجمالي الإذن قبل الخصم أو الحد الأقصي أيهما أقل" },
                            new ContractDiscountType { BaseId = 4, NameArab = "من إجمالي الإذن قبل الخصم أو الحد الأقصي أيهما أكبر" },
                            new ContractDiscountType { BaseId = 5, NameArab = "من إجمالي الإذن بعد الخصم أو الحد الأقصي أيهما أقل" },
                            new ContractDiscountType { BaseId = 6, NameArab = "من إجمالي الإذن بعد الخصم أو الحد الأقصي أيهما أكبر" }
                        );

            //ClientSuspendedDef
            base.OnModelCreating(builder);
            builder.Entity<ClientSuspendedDef>().HasData(
                            new ClientSuspendedDef { BaseId = 1, NameArab = "ممنوع إصدار أوامر" },
                            new ClientSuspendedDef { BaseId = 2, NameArab = "ممنوع إصدار فواتير حتي لأوامر الشراء المعلقة" },
                            new ClientSuspendedDef { BaseId = 3, NameArab = "ممنوع كافة المعاملات" }
                        );


            //FlagNature
            base.OnModelCreating(builder);
            builder.Entity<FlagNature>().HasData(
                            new FlagNature { BaseId = 1, FlagNatureName = "ثابتة" },
                            new FlagNature { BaseId = 2, FlagNatureName = "متغيرة" }
                        );


            //FlagType
            base.OnModelCreating(builder);
            builder.Entity<FlagType>().HasData(
                            new FlagType { BaseId = 1, FlagTypeName = "نص" },
                            new FlagType { BaseId = 2, FlagTypeName = "رقم" },
                            new FlagType { BaseId = 3, FlagTypeName = "تاريخ" },
                            new FlagType { BaseId = 4, FlagTypeName = "نعم أم لا" }
                        );

            //ItemFlagDef
            base.OnModelCreating(builder);
            builder.Entity<ItemFlagDef>().HasData(
                            new ItemFlagDef { BaseId = 1, NameArab = "تحت التصريف" },
                            new ItemFlagDef { BaseId = 2, NameArab = "لا يتم الترحيل على المخزن" },
                            new ItemFlagDef { BaseId = 3, NameArab = "جدول" },
                            new ItemFlagDef { BaseId = 4, NameArab = "نواقص" },
                            new ItemFlagDef { BaseId = 5, NameArab = "ثلاجة" },
                            new ItemFlagDef { BaseId = 6, NameArab = "Pos" },
                            new ItemFlagDef { BaseId = 7, NameArab = "Online" },
                            new ItemFlagDef { BaseId = 8, NameArab = "يصرف بنظام النقاط" },
                            new ItemFlagDef { BaseId = 9, NameArab = "يصرف هدايا" }
                        );

            //RequestDef
            base.OnModelCreating(builder);
            builder.Entity<RequestDef>().HasData(
                            new RequestDef { BaseId = 1, RequestName_Arab = "PurchaseOrderHeader", RequestName_Eng = "PurchaseOrderHeader", IsHeader = true, TableName = "PurchaseOrderHeaders", TypeName = "PurchaseOrderHeaderType", DetailIds = "2" },
                            new RequestDef { BaseId = 2, RequestName_Arab = "PurchaseOrderDetail", RequestName_Eng = "PurchaseOrderDetail", IsHeader = false, TableName = "PurchaseOrderDetails", TypeName = "PurchaseOrderDetailType" }

                        );


            //SupplierClaimContent
            base.OnModelCreating(builder);
            builder.Entity<SupplierClaimContent>().HasData(
                            new SupplierClaimContent { BaseId = 1, NameArab = "خصم إضافي", NameEng = "خصم إضافي", Order = 1, DefaultValue = 0 },
                            new SupplierClaimContent { BaseId = 2, NameArab = "خصم ديل", NameEng = "خصم ديل", Order = 2, DefaultValue = 0 },
                            new SupplierClaimContent { BaseId = 3, NameArab = "ايراد برموتر", NameEng = "ايراد برموتر", Order = 3, DefaultValue = 0 },
                            new SupplierClaimContent { BaseId = 4, NameArab = "incentive", NameEng = "incentive", Order = 4, DefaultValue = 0 },
                            new SupplierClaimContent { BaseId = 5, NameArab = "%ضرائب 1", NameEng = "%ضرائب 1", Order = 5, DefaultValue = 0 },
                            new SupplierClaimContent { BaseId = 6, NameArab = "ضريبة الخصم والإضافة", NameEng = "ضريبة الخصم والإضافة", Order = 6, DefaultValue = 1 }
                        );


            //ClientClaimContent
            base.OnModelCreating(builder);
            builder.Entity<ClientClaimContent>().HasData(
                            new ClientClaimContent { BaseId = 1, NameArab = "خصم إضافي", NameEng = "خصم إضافي", Order = 1, DefaultValue = 0 },
                            new ClientClaimContent { BaseId = 2, NameArab = "خصم ديل", NameEng = "خصم ديل", Order = 2, DefaultValue = 0 },
                            new ClientClaimContent { BaseId = 3, NameArab = "ايراد برموتر", NameEng = "ايراد برموتر", Order = 3, DefaultValue = 0 },
                            new ClientClaimContent { BaseId = 4, NameArab = "incentive", NameEng = "incentive", Order = 4, DefaultValue = 0 },
                            new ClientClaimContent { BaseId = 5, NameArab = "%ضرائب 1", NameEng = "%ضرائب 1", Order = 5, DefaultValue = 0 }
                        );

            //ContactPersonTypes

            base.OnModelCreating(builder);
            builder.Entity<ContactPersonTypes>().HasData(
                            new ContactPersonTypes { BaseId = 1, NameArab = "مندوب", NameEng = "مندوب" },
                            new ContactPersonTypes { BaseId = 2, NameArab = "تيلى سيلز", NameEng = "تيلى سيلز" }
                            );


            //ReturnReason

            base.OnModelCreating(builder);
            builder.Entity<ReturnReason>().HasData(
                            new ReturnReason { BaseId = 1, NameArab = "منتهي الصلاحية", NameEng = "Expired" },
                            new ReturnReason { BaseId = 2, NameArab = "تالف", NameEng = "Damaged" }
                            );

            //MessagePortalType

            base.OnModelCreating(builder);
            builder.Entity<MessagePortalType>().HasData(
                            new MessagePortalType { BaseId = 1, NameArab = "العملاء", NameEng = "Clients" },
                            new MessagePortalType { BaseId = 2, NameArab = "الموردين", NameEng = "Suppliers" },
                            new MessagePortalType { BaseId = 3, NameArab = "الموظفين", NameEng = "Employees" }
                            );

            //ReceiptType
            base.OnModelCreating(builder);
            builder.Entity<ReceiptType>().HasData(
                            new ReceiptType { BaseId = 1, NameArab = "عادي", NameEng = "Ordinary" },
                            new ReceiptType { BaseId = 2, NameArab = "أمانات", NameEng = "Deposits" }
                            );

            //ClientSubCategory
            base.OnModelCreating(builder);
            builder.Entity<ClientSubCategory>().HasData(
                            new ClientSubCategory { BaseId = 1, NameArab = "OutDoor", NameEng = "OutDoor", ClientCategoryId = 2 },
                            new ClientSubCategory { BaseId = 2, NameArab = "Franchise", NameEng = "Franchise", ClientCategoryId = 2 }
                            );


            //ClientNationalites
            base.OnModelCreating(builder);
            builder.Entity<ClientNationality>().HasData(
                            new ClientNationality { BaseId = 1, NameArab = "محلى", NameEng = "Local" },
                            new ClientNationality { BaseId = 2, NameArab = "اجنبى", NameEng = "Imported"}
                            );



            //builder.Entity<City>()
            //    .HasIndex(u => u.Name_Arab)
            //    .IsUnique();

            //builder.Entity<Supplier>()
            //    .HasIndex(u => u.Name_Arab)
            //    .IsUnique();

            //builder.Entity<Country>()
            //    .HasIndex(u => u.Name_Arab)
            //    .IsUnique();

            //builder.Entity<Package>()
            //    .HasIndex(u => u.NameArab)
            //    .IsUnique();


            //builder.Entity<District>()
            //    .HasIndex(u => u.Name_Arab)
            //    .IsUnique();


            //builder.Entity<Item>()
            //    .HasIndex(u => u.NameArab)
            //    .IsUnique();


            //SystemUtility
            base.OnModelCreating(builder);
            builder.Entity<SystemUtility>().HasData(
                            new SystemUtility { BaseId = 1, UtilityText = "VAT", UtilityValue = "0.14", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 2, UtilityText = "CompanyName Ar", UtilityValue = "النور", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 3, UtilityText = "CompanyName Eng", UtilityValue = "ALNOUR", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 4, UtilityText = "Company Desc Ar", UtilityValue = "شركة مساهمة مصرية", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 5, UtilityText = "Company Desc Eng", UtilityValue = "Egyptain Joint-Stock Company  ", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 6, UtilityText = "ايميل", UtilityValue = "ahmedayman@outlook.com", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 7, UtilityText = "ت", UtilityValue = "01008884322", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 8, UtilityText = "العنوان", UtilityValue = "عباس العقاد - القاهرة", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 9, UtilityText = "ملف ضريبي", UtilityValue = "5445878/541548545", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 10, UtilityText = "تسجيل ض ق.م", UtilityValue = "54546485", Notes = "الدواء مسعر جبرياً ولا يخضع لرسم الدمغة النسبية طبقاً للمادة (و)المادة 82 من قانون الدمغة رقم 11 لسنة 1980", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 11, UtilityText = "للشكاوي", UtilityValue = "الاتصال بـ 19973 ", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 12, UtilityText = "رخصة", UtilityValue = "القاهرة 23-26/6/2000", CompanyName = "ALNOUR" },
                            new SystemUtility { BaseId = 13, UtilityText = "ClientInvoiceFooter", UtilityValue = "لا تعد الفاتورة خالصة السداد إلا بايصال سداد رسمي من الشركة *تسري أحكام القرار الوزاري رقم 499 لسنة 2012", CompanyName = "ALNOUR" }
                        );


            //TransactionType
            base.OnModelCreating(builder);
            builder.Entity<TransactionType>().HasData(
                            new TransactionType { BaseId = 1, NameArab = "أمر شراء", TableName = "PurchaseOrder" },
                            new TransactionType { BaseId = 2, NameArab = "اذن استلام", TableName = "StockIn" },
                            new TransactionType { BaseId = 3, NameArab = "فاتورة المورد", TableName = "SupplierInvoice" },
                            new TransactionType { BaseId = 4, NameArab = "مرتجع أمر الشراء", TableName = "PurchaseOrderReturn" },
                            new TransactionType { BaseId = 5, NameArab = "مطالبة المورد", TableName = "SupplierClaim" },
                            new TransactionType { BaseId = 6, NameArab = "أمر بيع", TableName = "SellOrder" },
                            new TransactionType { BaseId = 7, NameArab = "أمر توريد", TableName = "StockOut" },
                            new TransactionType { BaseId = 8, NameArab = "فاتورة العميل", TableName = "ClientInvoice" },
                            new TransactionType { BaseId = 9, NameArab = "أمر ارتجاع", TableName = "StockOutReturn" },
                            new TransactionType { BaseId = 10, NameArab = "مطالبة العميل", TableName = "ClientClaim" },
                            new TransactionType { BaseId = 11, NameArab = "طلب شراء", TableName = "Transfer" },
                            new TransactionType { BaseId = 12, NameArab = "شراء/استلام/فواتير", TableName = "DirectPO_StockIn_Invoice" },
                            new TransactionType { BaseId = 13, NameArab = "استلام مباشر", TableName = "DirectSell" },
                            new TransactionType { BaseId = 14, NameArab = "طلب شراء مباشر", TableName = "DirectPurchaseOrder" },
                            new TransactionType { BaseId = 15, NameArab = "مرتجع اذن استلام", TableName = "StockInReturn" }
                        );

            //PackageTransactionType
            base.OnModelCreating(builder);
            builder.Entity<PackageTransactionType>().HasData(
                           new PackageTransactionType { BaseId = 1, NameArab = "شراء" , NameEng = "buy"},
                           new PackageTransactionType { BaseId = 2, NameArab = "بيع" , NameEng = "sell"},
                           new PackageTransactionType { BaseId = 3, NameArab = "بيع و شراء" , NameEng = "sell and buy"}
                       );

            //SectionType
            base.OnModelCreating(builder);
            builder.Entity<SectionType>().HasData(
                new SectionType { BaseId = 1, NameArab = "أدوية", NameEng = "Medicines" },
                new SectionType { BaseId = 2, NameArab = "مستحضرات", NameEng = "Cosmetics" },
                new SectionType { BaseId = 3, NameArab = "مستلزمات", NameEng = "Accessories" }
            );


            //OrdersStatusDef
            base.OnModelCreating(builder);
            builder.Entity<OrdersStatusDef>().HasData(
                new OrdersStatusDef { BaseId = 1, StateName = "معلق", StateType = "حالة أوامر التوريد" },
                new OrdersStatusDef { BaseId = 2, StateName = "جارى الصرف", StateType = "حالة أوامر التوريد" },
                new OrdersStatusDef { BaseId = 3, StateName = "تم الصرف", StateType = "حالة أوامر التوريد" }
            );


            //BranchClassification
            base.OnModelCreating(builder);
            builder.Entity<BranchClassification>().HasData(
                new BranchClassification { BaseId = 1, NameArab = "عادي", NameEng = "Normal" },
                new BranchClassification { BaseId = 2, NameArab = "أمانات", NameEng = "Deposits" }
            );


            //PosFintTransTypes
            base.OnModelCreating(builder);
            builder.Entity<PosFinTransType>().HasData(
                new PosFinTransType { BaseId = 1, TransTypeName = "مبيعات نقدية" },
                new PosFinTransType { BaseId = 2, TransTypeName = "مبيعات فيزا" },
                new PosFinTransType { BaseId = 3, TransTypeName = "مبيعات آجل" },
                new PosFinTransType { BaseId = 4, TransTypeName = "تكلفة مبيعات" },
                new PosFinTransType { BaseId = 5, TransTypeName = "مصروفات" },
                new PosFinTransType { BaseId = 6, TransTypeName = "إجمالى الخصومات" },
                new PosFinTransType { BaseId = 7, TransTypeName = "المبيعات" }
            );


            //Days

            base.OnModelCreating(builder);
            builder.Entity<Day>().HasData(
                            new Day { BaseId = 1, NameArab = "الأحد", NameEng = "Sunday" },
                            new Day { BaseId = 2, NameArab = "الأثنين", NameEng = "Monday" },
                            new Day { BaseId = 3, NameArab = "الثلاثاء", NameEng = "Tuesday" },
                            new Day { BaseId = 4, NameArab = "الأربعاء", NameEng = "Wednesday" },
                            new Day { BaseId = 5, NameArab = "الخميس", NameEng = "Thursday" },
                            new Day { BaseId = 6, NameArab = "الجمعة", NameEng = "Friday" },
                            new Day { BaseId = 7, NameArab = "السبت", NameEng = "Saturday" }
                            );

            //BranchTypes

            base.OnModelCreating(builder);
            builder.Entity<BranchType>().HasData(
                            new BranchType { BaseId = 1, Name_Arab = "مخزن", Name_Eng = "Stock" });

        }
    }
}
