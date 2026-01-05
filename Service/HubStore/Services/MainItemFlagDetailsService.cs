using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Service.HubStore.Services
{
    public class MainItemFlagDetailsService : BaseService<MainItemFlagDetail>, IMainItemFlagDetailsService
    {
        private readonly IMapper _mapper;

        public MainItemFlagDetailsService(IRepository<MainItemFlagDetail> repository, IMapper mapper) : base(repository)
        {
            _mapper = mapper;
        }

        public List<MainItemFlagDetailVm> GetMainItemDetail()
        {
            var mainItemsDetails = _repository.GetAll().AsQueryable().Select(x => new MainItemFlagDetailVm()
            {
                BaseId = x.BaseId,
                FlagNatureName = x.FlagNature.FlagNatureName,
                FlagTypeName = x.FlagType.FlagTypeName,
                MainItemFlagDefName = x.MainItemFlagDef.MainItemFlagDefName,
                MainItemFlagDetailsName = x.MainItemFlagDetailsName,
                IsRequired = x.IsRequired,
                FlagTypeCount = x.FlagTypeCount,
                Notes = x.Notes
            }).ToList();
            return mainItemsDetails;
        }

        public SuccessMessageDto AddNewMainItemDetails(MainItemFlagDetailVm mainItemFlagDetailVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            var mainItemMap = _mapper.Map<MainItemFlagDetailVm, MainItemFlagDetail>(mainItemFlagDetailVm);

            if (mainItemMap.BaseId == 0)
            {
                // For Create
                mainItemMap.BaseId = _repository.GetMaxId();
                mainItemMap.FlagNatureId = mainItemFlagDetailVm.MainItemFlagDetail.FlagNatureId;
                mainItemMap.FlagTypeId = mainItemFlagDetailVm.MainItemFlagDetail.FlagTypeId;
                mainItemMap.MainItemFlagDefId = mainItemFlagDetailVm.MainItemFlagDetail.MainItemFlagDefId;
                mainItemMap.ActionType = "I";
                mainItemMap.ActionDate = DateTime.Now;
                mainItemMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                mainItemMap.Hide = false;
                _repository.Insert(mainItemMap);
                _repository.SaveChanges();

                model.Message = " تم اضافة  " + mainItemMap.MainItemFlagDetailsName + " بنجاح ";
                model.Success = true;
            }
            else
            {
                // For Update
                var oldDef = _repository.FindBy(x => x.BaseId == mainItemMap.BaseId).AsNoTracking().FirstOrDefault();
                if (oldDef != null)
                {
                    mainItemMap.FlagNatureId = oldDef.FlagNatureId;
                    mainItemMap.FlagTypeId = oldDef.FlagTypeId;
                    mainItemMap.MainItemFlagDefId = oldDef.MainItemFlagDefId;
                    oldDef.ActionType = "U";
                    oldDef.ActionDate = DateTime.Now;
                    mainItemMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(mainItemMap);
                    _repository.SaveChanges();

                    model.Message = " تم تعديل " + mainItemMap.MainItemFlagDetailsName + " بنجاح ";
                    model.Success = true;
                }
            }
            return model;
        }
    }
}
