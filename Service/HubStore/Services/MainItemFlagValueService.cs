using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class MainItemFlagTypeService : BaseService<MainItemFlagType>, IMainItemFlagTypeService
    {
        public MainItemFlagTypeService(IRepository<MainItemFlagType> repository) : base(repository)
        {
        }

        public List<MainItemFlagTypeVm> GetMainItemDetailValue()
        {
            var mainItemsDetails = _repository.GetAll().AsQueryable().Select(x => new MainItemFlagTypeVm()
            {
                BaseId = x.BaseId,
                MainItemName = x.MainItem.MainItemName,
                FlagNatureName = x.FlagNature.FlagNatureName,
                FlagTypeName = x.FlagType.FlagTypeName,
                MainItemFlagDefName = x.MainItemFlagDef.MainItemFlagDefName,
                MainItemFlagDetailName = x.MainItemFlagDetail.MainItemFlagDetailsName,
                FlagText = x.FlagText,
                FlagTextValue = x.FlagTextValue,
                Notes = x.Notes
            }).ToList();
            return mainItemsDetails;
        }

        public SuccessMessageDto AddNewMainItemDetails(MainItemFlagTypeVm mainItemFlagTypeVm, string userName, string ipAddress)
        {
            throw new NotImplementedException();
        }
    }
}
