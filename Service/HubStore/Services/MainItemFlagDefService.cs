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
    public class MainItemFlagDefService : BaseService<MainItemFlagDef>, IMainItemFlagDefService
    {
        private readonly IMapper _mapper;

        public MainItemFlagDefService(IRepository<MainItemFlagDef> repository, IMapper mapper) : base(repository)
        {
            _mapper = mapper;
        }

        public List<MainItemFlagDefVm> GetMainItemDef()
        {
            var mainItems = _repository.GetAll().AsQueryable().Select(x => new MainItemFlagDefVm()
            {
                BaseId = x.BaseId,
                MainItemFlagDefName = x.MainItemFlagDefName,
                FlagNatureName = x.FlagNature.FlagNatureName,
                FlagTypeName = x.FlagType.FlagTypeName,
                Notes = x.Notes
            }).ToList();
            return mainItems;
        }

        public SuccessMessageDto AddNewMainItemDef(MainItemFlagDefVm mainItemFlagDefVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            var mainItemMap = _mapper.Map<MainItemFlagDefVm, MainItemFlagDef>(mainItemFlagDefVm);

            if (mainItemMap.BaseId == 0)
            {
                // For Create
                mainItemMap.BaseId = _repository.GetMaxId();
                mainItemMap.FlagNatureId = mainItemFlagDefVm.MainItemFlagDef.FlagNatureId;
                mainItemMap.FlagTypeId = mainItemFlagDefVm.MainItemFlagDef.FlagTypeId;
                mainItemMap.ActionType = "I";
                mainItemMap.ActionDate = DateTime.Now;
                mainItemMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                mainItemMap.Hide = false;
                _repository.Insert(mainItemMap);
                _repository.SaveChanges();

                model.Message = " تم اضافة  " + mainItemMap.MainItemFlagDefName + " بنجاح ";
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
                    oldDef.ActionType = "U";
                    oldDef.ActionDate = DateTime.Now;
                    mainItemMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(mainItemMap);
                    _repository.SaveChanges();

                    model.Message = " تم تعديل " + mainItemMap.MainItemFlagDefName + " بنجاح ";
                    model.Success = true;
                }
            }
            return model;
        }
    }
}
