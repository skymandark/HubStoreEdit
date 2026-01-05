using AutoMapper;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace Service.Extensions
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<MainItem, MainItemVm>();
            CreateMap<MainItemVm, MainItem>();

            CreateMap<SubItem, SubItemVm>();
            CreateMap<SubItemVm, SubItem>();

            CreateMap<Branch, BranchVM>();
            CreateMap<BranchVM, Branch>();

            CreateMap<Country, CountryVM>();
            CreateMap<CountryVM, Country>();

            CreateMap<City, CityVM>();
            CreateMap<CityVM, City>();

            CreateMap<District, DistrictVM>();
            CreateMap<DistrictVM, District>();

            CreateMap<Branch, BranchVM>();
            CreateMap<BranchVM, Branch>();

            CreateMap<MainItemFlagDef, MainItemFlagDefVm>();
            CreateMap<MainItemFlagDefVm, MainItemFlagDef>();

            CreateMap<MainItemFlagDetail, MainItemFlagDetailVm>();
            CreateMap<MainItemFlagDetailVm, MainItemFlagDetail>();

            CreateMap<MainItemFlagType, MainItemFlagTypeVm>();
            CreateMap<MainItemFlagTypeVm, MainItemFlagType>();

            CreateMap<Supplier, SupplierVM>();
            CreateMap<SupplierVM, Supplier>();

            CreateMap<Item, ItemVm>();
            CreateMap<ItemVm, Item>();

            CreateMap<PurchaseOrderVm, PurchaseOrderHeader>();
            CreateMap<PurchaseOrderHeader, PurchaseOrderVm>();

            CreateMap<PurchaseOrderBVm, PurchaseOrderHeaderB>();
            CreateMap<PurchaseOrderHeaderB, PurchaseOrderBVm>();

            CreateMap<PurchaseOrderVm, PurchaseOrderDetail>();
            CreateMap<PurchaseOrderDetail, PurchaseOrderVm>();

            CreateMap<PurchaseOrderBVm, PurchaseOrderDetailB>();
            CreateMap<PurchaseOrderDetailB, PurchaseOrderBVm>();

            CreateMap<PurchaseOrderDetailVm, PurchaseOrderDetail>();
            CreateMap<PurchaseOrderDetail, PurchaseOrderDetailVm>();

            CreateMap<SupplierItemPriceVm, SupplierItemPrice>();
            CreateMap<SupplierItemPrice, SupplierItemPriceVm>();

            CreateMap<Client, ClientVm>();
            CreateMap<ClientVm, Client>();

            CreateMap<ItemFlagMaster, ItemFlagsVm>();
            CreateMap<ItemFlagsVm, ItemFlagMaster>();

            CreateMap<DistrictTruck, DistrictTruckVm>();
            CreateMap<DistrictTruckVm, DistrictTruck>();

        }
    }
}
