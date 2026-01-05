using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repository;
using Service.HubStore.Services;
using Service.MedicalStore.Services;

namespace Service.HubStore.Helpers
{
    public static class InjectServices
    {
        public static IServiceCollection InjectMyServices(this IServiceCollection services,
           IConfiguration configuration)
        {
            services.AddMemoryCache();
            services.AddScoped<ISectionService, SectionService>();
            services.AddScoped(typeof(IRepository<Section>), typeof(Repository<Section>));

            services.AddScoped<IMainItemService, MainItemService>();
            services.AddScoped(typeof(IRepository<MainItem>), typeof(Repository<MainItem>));

            services.AddScoped<IBranchTypeService, BranchTypeService>();
            services.AddScoped(typeof(IRepository<BranchType>), typeof(Repository<BranchType>));

            services.AddScoped<ICountryService, CountryService>();
            services.AddScoped(typeof(IRepository<Country>), typeof(Repository<Country>));

            services.AddScoped<ICityService, CityService>();
            services.AddScoped(typeof(IRepository<City>), typeof(Repository<City>));

            services.AddScoped<IDistrictService, DistrictService>();
            services.AddScoped(typeof(IRepository<District>), typeof(Repository<District>));

            services.AddScoped<ISubItemService, SubItemService>();
            services.AddScoped(typeof(IRepository<SubItem>), typeof(Repository<SubItem>));

            services.AddScoped<IActiveIngredientService, ActiveIngredientService>();
            services.AddScoped(typeof(IRepository<ActiveIngredient>), typeof(Repository<ActiveIngredient>));

            services.AddScoped<IFlagNatureService, FlagNatureService>();
            services.AddScoped(typeof(IRepository<FlagNature>), typeof(Repository<FlagNature>));


            services.AddScoped<IFlagTypeService, FlagTypeService>();
            services.AddScoped(typeof(IRepository<FlagType>), typeof(Repository<FlagType>));


            services.AddScoped<IMainItemFlagDefService, MainItemFlagDefService>();
            services.AddScoped(typeof(IRepository<MainItemFlagDef>), typeof(Repository<MainItemFlagDef>));

            services.AddScoped<IMainItemFlagDetailsService, MainItemFlagDetailsService>();
            services.AddScoped(typeof(IRepository<MainItemFlagDetail>), typeof(Repository<MainItemFlagDetail>));

            services.AddScoped<IMainItemFlagTypeService, MainItemFlagTypeService>();
            services.AddScoped(typeof(IRepository<MainItemFlagType>), typeof(Repository<MainItemFlagType>));

            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped(typeof(IRepository<Branch>), typeof(Repository<Branch>));

            services.AddScoped<IBranchContractInfoService, BranchContractInfoService>();
            services.AddScoped(typeof(IRepository<BranchContractInfo>), typeof(Repository<BranchContractInfo>));

            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped(typeof(IRepository<Supplier>), typeof(Repository<Supplier>));

            services.AddScoped<ISupplierCategoryService, SupplierCategoryService>();
            services.AddScoped(typeof(IRepository<SupplierCategory>), typeof(Repository<SupplierCategory>));

            services.AddScoped<ISupplierContractInfoService, SupplierContractInfoService>();
            services.AddScoped(typeof(IRepository<SupplierContractInfo>), typeof(Repository<SupplierContractInfo>));

            services.AddScoped<ICreditPaymentDefService, CreditPaymentDefService>();
            services.AddScoped(typeof(IRepository<CreditPaymentDef>), typeof(Repository<CreditPaymentDef>));

            services.AddScoped<ITradePolicyService, TradePolicyService>();
            services.AddScoped(typeof(IRepository<TradePolicy>), typeof(Repository<TradePolicy>));

            services.AddScoped<IItemService, ItemService>();
            services.AddScoped(typeof(IRepository<Item>), typeof(Repository<Item>));

            services.AddScoped<IVendorService, VendorService>();
            services.AddScoped(typeof(IRepository<Vendor>), typeof(Repository<Vendor>));

            services.AddScoped<IItemDiscountService, ItemDiscountService>();
            services.AddScoped(typeof(IRepository<ItemDiscount>), typeof(Repository<ItemDiscount>));

            services.AddScoped<IMedicineFormService, MedicineFormService>();
            services.AddScoped(typeof(IRepository<MedicineForm>), typeof(Repository<MedicineForm>));

            services.AddScoped<IPackageService, PackageService>();
            services.AddScoped(typeof(IRepository<Package>), typeof(Repository<Package>));

            services.AddScoped<ITradeTypeService, TradeTypeService>();
            services.AddScoped(typeof(IRepository<TradeType>), typeof(Repository<TradeType>));

            services.AddScoped<IScientificGroupService, ScientificGroupService>();
            services.AddScoped(typeof(IRepository<ScientificGroup>), typeof(Repository<ScientificGroup>));


            services.AddScoped<IHowToUSeService, HowToUseService>();
            services.AddScoped(typeof(IRepository<HowToUse>), typeof(Repository<HowToUse>));

            services.AddScoped<IPurchaseOrderHeaderService, PurchaseOrderHeaderService>();
            services.AddScoped(typeof(IRepository<PurchaseOrderHeader>), typeof(Repository<PurchaseOrderHeader>));

            services.AddScoped<IPurchaseOrderHeaderBService, PurchaseOrderHeaderBService>();
            services.AddScoped(typeof(IRepository<PurchaseOrderHeaderB>), typeof(Repository<PurchaseOrderHeaderB>));


            services.AddScoped<IPurchaseOrderDetailsService, PurchaseOrderDetailsService>();
            services.AddScoped(typeof(IRepository<PurchaseOrderDetail>), typeof(Repository<PurchaseOrderDetail>));

            services.AddScoped<IPurchaseOrderDetailsBService, PurchaseOrderDetailsBService>();
            services.AddScoped(typeof(IRepository<PurchaseOrderDetailB>), typeof(Repository<PurchaseOrderDetailB>));

            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped(typeof(IRepository<Customer>), typeof(Repository<Customer>));

            services.AddScoped<IStatusService, StatusService>();
            services.AddScoped(typeof(IRepository<Status>), typeof(Repository<Status>));

            services.AddScoped<IShipmentTypeService, ShipmentTypeService>();
            services.AddScoped(typeof(IRepository<ShipmentType>), typeof(Repository<ShipmentType>));

            services.AddScoped<ISupplierItemPriceService, SupplierItemPriceService>();
            services.AddScoped(typeof(IRepository<SupplierItemPrice>), typeof(Repository<SupplierItemPrice>));

            services.AddScoped<IClientService, ClientService>();
            services.AddScoped(typeof(IRepository<Client>), typeof(Repository<Client>));

            services.AddScoped<IDealerService, DealerService>();
            services.AddScoped(typeof(IRepository<Dealer>), typeof(Repository<Dealer>));

            services.AddScoped<IClientCategoryService, ClientCategoryService>();
            services.AddScoped(typeof(IRepository<ClientCategory>), typeof(Repository<ClientCategory>));

            services.AddScoped<IContractTypeService, ContractTypeService>();
            services.AddScoped(typeof(IRepository<ContractType>), typeof(Repository<ContractType>));

            services.AddScoped<IContractTypeService, ContractTypeService>();
            services.AddScoped(typeof(IRepository<ContractType>), typeof(Repository<ContractType>));

            services.AddScoped<IClientSuspendedDefService, ClientSuspendedDefService>();
            services.AddScoped(typeof(IRepository<ClientSuspendedDef>), typeof(Repository<ClientSuspendedDef>));

            services.AddScoped<IContractDiscountTypeService, ContractDiscountTypeService>();
            services.AddScoped(typeof(IRepository<ContractDiscountType>), typeof(Repository<ContractDiscountType>));

            services.AddScoped<ITruckService, TruckService>();
            services.AddScoped(typeof(IRepository<Truck>), typeof(Repository<Truck>));


            services.AddScoped<IItemFlagService, ItemFlagService>();


            services.AddScoped(typeof(IRepository<ItemFlagValue>), typeof(Repository<ItemFlagValue>));


            services.AddScoped<IItemFlagMasterService, ItemFlagMasterService>();
            services.AddScoped(typeof(IRepository<ItemFlagMaster>), typeof(Repository<ItemFlagMaster>));


            services.AddScoped<IItemFlagDetailService, ItemFlagDetailService>();
            services.AddScoped(typeof(IRepository<ItemFlagDetail>), typeof(Repository<ItemFlagDetail>));

            services.AddScoped<IItemFlagValueService, ItemFlagValueService>();
            services.AddScoped(typeof(IRepository<ItemFlagValue>), typeof(Repository<ItemFlagValue>));

            services.AddScoped<IDistrictTruckService, DistrictTruckService>();
            services.AddScoped(typeof(IRepository<DistrictTruck>), typeof(Repository<DistrictTruck>));

            services.AddScoped<ISystemUtilityService, SystemUtilityService>();
            services.AddScoped(typeof(IRepository<SystemUtility>), typeof(Repository<SystemUtility>));




            services.AddScoped<IStockInHeaderService, StockInHeaderService>();
            services.AddScoped(typeof(IRepository<StockInHeader>), typeof(Repository<StockInHeader>));

            services.AddScoped<IStockInHeaderBService, StockInHeaderBService>();
            services.AddScoped(typeof(IRepository<StockInHeaderB>), typeof(Repository<StockInHeaderB>));


            services.AddScoped<IStockInDetailService, StockInDetailService>();
            services.AddScoped(typeof(IRepository<StockInDetail>), typeof(Repository<StockInDetail>));

            services.AddScoped<IStockInDetailBService, StockInDetailBService>();
            services.AddScoped(typeof(IRepository<StockInDetailB>), typeof(Repository<StockInDetailB>));


            services.AddScoped<IItemFlagDefService, ItemFlagDefService>();
            services.AddScoped(typeof(IRepository<ItemFlagDef>), typeof(Repository<ItemFlagDef>));

            services.AddScoped<IItemFlagsService, ItemFlagsService>();
            services.AddScoped(typeof(IRepository<ItemFlag>), typeof(Repository<ItemFlag>));


            services.AddScoped<IBranchStockService, BranchStockService>();
            services.AddScoped(typeof(IRepository<BranchStock>), typeof(Repository<BranchStock>));



            services.AddScoped<IRequestService, RequestService>();
            services.AddScoped(typeof(IRepository<Request>), typeof(Repository<Request>));

            services.AddScoped<IRequestDefService, RequestDefService>();
            services.AddScoped(typeof(IRepository<RequestDef>), typeof(Repository<RequestDef>));


            services.AddScoped<ISupplierInvoiceHeaderService, SupplierInvoiceHeaderService>();
            services.AddScoped(typeof(IRepository<SupplierInvoiceHeader>), typeof(Repository<SupplierInvoiceHeader>));

            services.AddScoped<ISupplierInvoiceDetailService, SupplierInvoiceDetailService>();
            services.AddScoped(typeof(IRepository<SupplierInvoiceDetail>), typeof(Repository<SupplierInvoiceDetail>));


            services.AddScoped<IPurchaseOrderReturnHeaderService, PurchaseOrderReturnHeaderService>();
            services.AddScoped(typeof(IRepository<PurchaseOrderReturnHeader>), typeof(Repository<PurchaseOrderReturnHeader>));

            services.AddScoped<IPurchaseOrderReturnDetailService, PurchaseOrderReturnDetailService>();
            services.AddScoped(typeof(IRepository<PurchaseOrderReturnDetail>), typeof(Repository<PurchaseOrderReturnDetail>));

            services.AddScoped<ISupplierClaimHeaderService, SupplierClaimHeaderService>();
            services.AddScoped(typeof(IRepository<SupplierClaimHeader>), typeof(Repository<SupplierClaimHeader>));

            services.AddScoped<ISupplierClaimDetailService, SupplierClaimDetailService>();
            services.AddScoped(typeof(IRepository<SupplierClaimDetail>), typeof(Repository<SupplierClaimDetail>));

            services.AddScoped<ISupplierClaimContentService, SupplierClaimContentService>();
            services.AddScoped(typeof(IRepository<SupplierClaimContent>), typeof(Repository<SupplierClaimContent>));


            services.AddScoped<ISellOrderHeaderService, SellOrderHeaderService>();
            services.AddScoped(typeof(IRepository<SellOrderHeader>), typeof(Repository<SellOrderHeader>));


            services.AddScoped<ISellOrderDetailsService, SellOrderDetailsService>();
            services.AddScoped(typeof(IRepository<SellOrderDetails>), typeof(Repository<SellOrderDetails>));

            services.AddScoped<IItemOpenBalanceService, ItemOpenBalanceService>();
            services.AddScoped(typeof(IRepository<ItemOpenBalance>), typeof(Repository<ItemOpenBalance>));


            services.AddScoped<IClientInvoiceHeaderService, ClientInvoiceHeaderService>();
            services.AddScoped(typeof(IRepository<ClientInvoiceHeader>), typeof(Repository<ClientInvoiceHeader>));

            services.AddScoped<IClientInvoiceDetailService, ClientInvoiceDetailService>();
            services.AddScoped(typeof(IRepository<ClientInvoiceDetail>), typeof(Repository<ClientInvoiceDetail>));

            services.AddScoped<IStockOutReturnHeaderService, StockOutReturnHeaderService>();
            services.AddScoped(typeof(IRepository<StockOutReturnHeader>), typeof(Repository<StockOutReturnHeader>));

            services.AddScoped<IStockOutReturnDetailService, StockOutReturnDetailService>();
            services.AddScoped(typeof(IRepository<StockOutReturnDetail>), typeof(Repository<StockOutReturnDetail>));

            services.AddScoped<IStockOutHeaderService, StockOutHeaderService>();
            services.AddScoped(typeof(IRepository<StockOutHeader>), typeof(Repository<StockOutHeader>));


            services.AddScoped<ITransactionTypeService, TransactionTypeService>();
            services.AddScoped(typeof(IRepository<TransactionType>), typeof(Repository<TransactionType>));

            services.AddScoped<IStockOutDetailService, StockOutDetailService>();
            services.AddScoped(typeof(IRepository<StockOutDetail>), typeof(Repository<StockOutDetail>));

            services.AddScoped<IClientItemService, ClientItemPriceService>();
            services.AddScoped(typeof(IRepository<ClientItemPrice>), typeof(Repository<ClientItemPrice>));

            services.AddScoped<IItemTypeService, ItemTypeService>();
            services.AddScoped(typeof(IRepository<ItemType>), typeof(Repository<ItemType>));

            services.AddScoped<IImportTypeService, ImportTypeService>();
            services.AddScoped(typeof(IRepository<ImportType>), typeof(Repository<ImportType>));




            services.AddScoped<IClientClaimHeaderService, ClientClaimHeaderService>();
            services.AddScoped(typeof(IRepository<ClientClaimHeader>), typeof(Repository<ClientClaimHeader>));


            services.AddScoped<IClientClaimDetailService, ClientClaimDetailService>();
            services.AddScoped(typeof(IRepository<ClientClaimDetail>), typeof(Repository<ClientClaimDetail>));

            services.AddScoped<IClientClaimContentService, ClientClaimContentService>();
            services.AddScoped(typeof(IRepository<ClientClaimContent>), typeof(Repository<ClientClaimContent>));

            services.AddScoped<IItemBalanceService, ItemBalanceService>();



            services.AddScoped<IItemCurrentBalanceService, ItemCurrentBalanceService>();
            services.AddScoped(typeof(IRepository<ItemCurrentBalance>), typeof(Repository<ItemCurrentBalance>));


            services.AddScoped<IStockInReturnHeaderService, StockInReturnHeaderService>();
            services.AddScoped(typeof(IRepository<StockInReturnHeader>), typeof(Repository<StockInReturnHeader>));


            services.AddScoped<IStockInReturnDetailService, StockInReturnDetailService>();
            services.AddScoped(typeof(IRepository<StockInReturnDetail>), typeof(Repository<StockInReturnDetail>));


            services.AddScoped<IApplicationSettingMasterService, ApplicationSettingMasterService>();
            services.AddScoped(typeof(IRepository<ApplicationSettingMaster>), typeof(Repository<ApplicationSettingMaster>));

            services.AddScoped<IApplicationSettingDetailService, ApplicationSettingDetailService>();
            services.AddScoped(typeof(IRepository<ApplicationSettingDetail>), typeof(Repository<ApplicationSettingDetail>));


            services.AddScoped<IApplicationSettingValueService, ApplicationSettingValueService>();
            services.AddScoped(typeof(IRepository<ApplicationSettingValue>), typeof(Repository<ApplicationSettingValue>));


            services.AddScoped<IContactPersonTypeService, ContactPersonTypeService>();
            services.AddScoped(typeof(IRepository<ContactPersonTypes>), typeof(Repository<ContactPersonTypes>));


            services.AddScoped<ISectionTypeService, SectionTypeService>();
            services.AddScoped(typeof(IRepository<SectionType>), typeof(Repository<SectionType>));


            services.AddScoped<IDocHeaderService, DocHeaderService>();
            services.AddScoped(typeof(IRepository<DocHeader>), typeof(Repository<DocHeader>));


            services.AddScoped<IDocDetailService, DocDetailService>();
            services.AddScoped(typeof(IRepository<DocDetail>), typeof(Repository<DocDetail>));


            services.AddScoped<IReturnReasonService, ReturnReasonService>();
            services.AddScoped(typeof(IRepository<ReturnReason>), typeof(Repository<ReturnReason>));


            services.AddScoped<ISectionMainSubItemsService, SectionMainSubItemService>();
            services.AddScoped(typeof(IRepository<SectionMainSubItem>), typeof(Repository<SectionMainSubItem>));


            services.AddScoped<ISectionMainItemsService, SectionMainItemService>();
            services.AddScoped(typeof(IRepository<SectionMainItem>), typeof(Repository<SectionMainItem>));


            services.AddScoped<IFormsTempService, FormsTempService>();
            services.AddScoped(typeof(IRepository<FormsTemp>), typeof(Repository<FormsTemp>));

            services.AddScoped<IItemCostService, ItemCostService>();
            services.AddScoped(typeof(IRepository<ItemCost>), typeof(Repository<ItemCost>));

            services.AddScoped<IMessagePortalTypeService, MessagePortalTypeService>();
            services.AddScoped(typeof(IRepository<MessagePortalType>), typeof(Repository<MessagePortalType>));

            services.AddScoped<IMessagePortalService, MessagePortalService>();
            services.AddScoped(typeof(IRepository<MessagePortal>), typeof(Repository<MessagePortal>));

            services.AddScoped<IOrderStatusDefService, OrderStatusDefService>();
            services.AddScoped(typeof(IRepository<OrdersStatusDef>), typeof(Repository<OrdersStatusDef>));

            services.AddScoped<ITransferOrderHeaderService, TransferOrderHeaderService>();
            services.AddScoped(typeof(IRepository<TransferOrderHeader>), typeof(Repository<TransferOrderHeader>));


            services.AddScoped<ITransferOrderDetailService, TransferOrderDetailService>();
            services.AddScoped(typeof(IRepository<TransferOrderDetail>), typeof(Repository<TransferOrderDetail>));


            services.AddScoped<IDataTempService, DataTempService>();
            services.AddScoped(typeof(IRepository<DataTemp>), typeof(Repository<DataTemp>));


            services.AddScoped<IItemActiveingredService, ItemActiveingredService>();
            services.AddScoped<IItemActiveIngredientsService, ItemActiveIngredientsService>();

            services.AddScoped<IReceiptTypeService, ReceiptTypeService>();
            services.AddScoped(typeof(IRepository<ReceiptType>), typeof(Repository<ReceiptType>));

            services.AddScoped<IStockOutReviewService, StockOutReviewService>();
            services.AddScoped(typeof(IRepository<StockOutReview>), typeof(Repository<StockOutReview>));


            services.AddScoped<ISellOrderBonusLevelsService, SellOrderBonusLevelsService>();
            services.AddScoped(typeof(IRepository<SellOrderBonusLevel>), typeof(Repository<SellOrderBonusLevel>));

            services.AddScoped<IClientItemQuotaService, ClientItemQuotaService>();
            services.AddScoped(typeof(IRepository<ClientItemQuota>), typeof(Repository<ClientItemQuota>));

            services.AddScoped<IClientRequestedItemService, ClientRequestedItemService>();
            services.AddScoped(typeof(IRepository<ClientRequestedItem>), typeof(Repository<ClientRequestedItem>));

            services.AddScoped<IClientSubCategoryService, ClientSubCategoryService>();
            services.AddScoped(typeof(IRepository<ClientSubCategory>), typeof(Repository<ClientSubCategory>));


            services.AddScoped<IBranchClassificationService, BranchClassificationService>();
            services.AddScoped(typeof(IRepository<BranchClassification>), typeof(Repository<BranchClassification>));

            services.AddScoped(typeof(IRepository<ItemActiveingred>), typeof(Repository<ItemActiveingred>));

            services.AddScoped<ILogService, LogService>();
            services.AddScoped(typeof(IRepository<Log>), typeof(Repository<Log>));

            services.AddScoped<IDistributionCycleService, DistributionCycleService>();
            services.AddScoped(typeof(IRepository<DistributionCycle>), typeof(Repository<DistributionCycle>));

            services.AddScoped<IDayService, DayService>();
            services.AddScoped(typeof(IRepository<Day>), typeof(Repository<Day>));

            services.AddScoped<IGlService, GlService>();


            services.AddScoped<IOtherService, OtherService>();


            services.AddScoped<IDatabaseTransaction, DatabaseTransaction>();
            

            services.AddScoped<ITrafficLineService, TrafficLineService>();
            services.AddScoped(typeof(IRepository<TrafficLine>), typeof(Repository<TrafficLine>));

            services.AddScoped<ICarCostDefService, CarCostDefService>();
            services.AddScoped(typeof(IRepository<CarCostDef>), typeof(Repository<CarCostDef>));

            services.AddScoped<ICarCostService, CarCostService>();
            services.AddScoped(typeof(IRepository<CarCost>), typeof(Repository<CarCost>));


            services.AddScoped<ICriticalLogService, CriticalLogService>();
            services.AddScoped(typeof(IRepository<CriticalLog>), typeof(Repository<CriticalLog>));

            services.AddScoped<IPharmaReplenishmentHeaderService, PharmaReplenishmentHeaderService>();
            services.AddScoped(typeof(IRepository<PharmaReplenishmentHeader>), typeof(Repository<PharmaReplenishmentHeader>));

            services.AddScoped<IPharmaReplenishmentDetailService, PharmaReplenishmentDetailService>();
            services.AddScoped(typeof(IRepository<PharmaReplenishmentDetail>), typeof(Repository<PharmaReplenishmentDetail>));
      
            services.AddScoped(typeof(IRepository<PharmacyGlobalTransferOrderDetail>), typeof(Repository<PharmacyGlobalTransferOrderDetail>));

            services.AddScoped<IItemPriceHistoryService, ItemPriceHistoryService>();
            services.AddScoped(typeof(IRepository<ItemPriceHistory>), typeof(Repository<ItemPriceHistory>));


            services.AddScoped<IClientNationalityService, ClientNationalityService>();
            services.AddScoped(typeof(IRepository<ClientNationality>), typeof(Repository<ClientNationality>));

            services.AddScoped<IItemPackageService, ItemPackageService>();
            services.AddScoped(typeof(IRepository<ItemPackage>), typeof(Repository<ItemPackage>));

            services.AddScoped<IPackageTransactionTypeService, PackageTransactionTypeService>();
            services.AddScoped(typeof(IRepository<PackageTransactionType>), typeof(Repository<PackageTransactionType>));

            return services;
        }
    }
}
