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
    public class MainItemService : BaseService<MainItem>, IMainItemService
    {
        private readonly IMapper _mapper;
        private readonly ISectionMainItemsService _sectionMainItems;
        private readonly ISectionService _sectionService;

        public MainItemService(IRepository<MainItem> repository, IMapper mapper, ISectionMainItemsService sectionMainItems, ISectionService sectionService) : base(repository)
        {
            _sectionService = sectionService;
            _sectionMainItems = sectionMainItems;
            _mapper = mapper;
        }

        public List<MainItemVm> GetMainItems()
        {
            var mainItems = (from mainItem in _repository.GetAll().AsQueryable()
                             join mainSection in _sectionMainItems.GetAll().AsQueryable() on mainItem.BaseId equals mainSection.MainItemId
                             join section in _sectionService.GetAll().AsQueryable() on mainSection.SectionId equals section.BaseId
                             select new MainItemVm()
                             {
                                 BaseId = mainItem.BaseId,
                                 SectionName = section.SectionName,
                                 MainItemName = mainItem.MainItemName,
                                 MainItemDescription = mainItem.MainItemDescription,
                                 Notes = mainItem.Notes
                             }).ToList();
            return mainItems;
        }

        public SuccessMessageDto AddNewMainItem(MainItemVm mainItemVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            var mainItemMap = _mapper.Map<MainItemVm, MainItem>(mainItemVm);

            if (mainItemMap.BaseId == 0)
            {
                // For Create
                mainItemMap.BaseId = _repository.GetMaxId();
                // mainItemMap.SectionId = mainItemVm.MainItem.SectionId;
                mainItemMap.ActionType = "I";
                mainItemMap.ActionDate = DateTime.Now;
                mainItemMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                mainItemMap.Hide = false;
                _repository.Insert(mainItemMap);
                _repository.SaveChanges();


                var sectionMainItem = new SectionMainItem();
                sectionMainItem.BaseId = _sectionMainItems.GetMaxId();
                sectionMainItem.MainItemId = mainItemMap.BaseId;
                sectionMainItem.SectionId = mainItemVm.SectionId;
                //   sectionMainItem.SectionId = 
                _sectionMainItems.Insert(sectionMainItem);

                model.Message = " تم اضافة القسم الفرعى  " + mainItemMap.MainItemName + " بنجاح ";
                model.Success = true;
            }
            else
            {
                // For Update
                var oldSection = _repository.FindBy(x => x.BaseId == mainItemMap.BaseId).AsNoTracking().FirstOrDefault();
                var mainItemInDb = _sectionMainItems.GetAll().AsQueryable().Where(x => x.MainItemId == oldSection.BaseId).FirstOrDefault();

                if (oldSection != null && mainItemInDb != null)
                {
                    // mainItemMap.SectionId = oldSection.SectionId;
                    oldSection.ActionType = "U";
                    oldSection.ActionDate = DateTime.Now;
                    mainItemMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(mainItemMap);
                    _repository.SaveChanges();


                    mainItemInDb.SectionId = mainItemVm.SectionId;
                    mainItemInDb.MainItemId = oldSection.BaseId;

                    _sectionMainItems.Update(mainItemInDb);


                    model.Message = " تم تعديل القسم الفرعى  " + mainItemMap.MainItemName + " بنجاح ";
                    model.Success = true;
                }
            }
            return model;
        }


    }
}
