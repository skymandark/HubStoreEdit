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
    public class SubItemService : BaseService<SubItem>, ISubItemService
    {
        private readonly IMapper _mapper;
        private readonly ISectionMainSubItemsService _sectionMainSubItems;
        private readonly ISectionService _sectionService;
        private readonly IMainItemService _mainItemService;

        public SubItemService(IRepository<SubItem> repository, IMapper mapper, ISectionMainSubItemsService sectionMainSubItems, ISectionService sectionService, IMainItemService mainItemService) : base(repository)
        {
            _sectionService = sectionService;
            _mainItemService = mainItemService;
            _sectionMainSubItems = sectionMainSubItems;
            _mapper = mapper;
        }

        public List<SubItemVm> GetSubItems()
        {
            var mainItems = (from subitem in _repository.GetAll().AsQueryable()
                             join subMainsection in _sectionMainSubItems.GetAll().AsQueryable() on subitem.BaseId equals subMainsection.SubItemId
                             join section in _sectionService.GetAll().AsQueryable() on subMainsection.SectionId equals section.BaseId
                             join mainItem in _mainItemService.GetAll().AsQueryable() on subMainsection.MainItemId equals mainItem.BaseId
                             select new SubItemVm()
                             {
                                 BaseId = subitem.BaseId,
                                 SectionName = section.SectionName,
                                 MainItemName = mainItem.MainItemName,
                                 SubItemName = subitem.SubItemName,
                                 SubItemDescription = subitem.SubItemDescription,
                                 Notes = subitem.Notes
                             }).ToList();
            return mainItems;
        }

        public SuccessMessageDto AddNewSubItem(SubItemVm subItemVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            var subItemMap = _mapper.Map<SubItemVm, SubItem>(subItemVm);

            if (subItemMap.BaseId == 0)
            {
                // For Create
                subItemMap.BaseId = _repository.GetMaxId();



                subItemMap.ActionType = "I";
                subItemMap.ActionDate = DateTime.Now;
                subItemMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                subItemMap.Hide = false;
                _repository.Insert(subItemMap);
                _repository.SaveChanges();



                var sectionMainSubItem = new SectionMainSubItem();
                sectionMainSubItem.BaseId = _sectionMainSubItems.GetMaxId();
                sectionMainSubItem.MainItemId = subItemVm.MainItemId;
                sectionMainSubItem.SectionId = subItemVm.SectionId;
                sectionMainSubItem.SubItemId = subItemMap.BaseId;

                _sectionMainSubItems.Insert(sectionMainSubItem);


                model.Message = " تم اضافة مجموعة الصنف  " + subItemMap.SubItemName + " بنجاح ";
                model.Success = true;
            }
            else
            {
                // For Update
                var oldSection = _repository.FindBy(x => x.BaseId == subItemMap.BaseId).AsNoTracking().FirstOrDefault();
                var OldSubItem = _sectionMainSubItems.GetAll().AsQueryable().Where(x => x.SubItemId == oldSection.BaseId).FirstOrDefault();

                if (oldSection != null && OldSubItem != null)
                {

                    oldSection.ActionType = "U";
                    oldSection.ActionDate = DateTime.Now;
                    subItemMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(subItemMap);
                    _repository.SaveChanges();


                    OldSubItem.SectionId = subItemVm.SectionId;
                    OldSubItem.MainItemId = subItemVm.MainItemId;
                    OldSubItem.SubItemId = subItemVm.SectionId;

                    _sectionMainSubItems.Update(OldSubItem);

                    model.Message = " تم تعديل مجموعة الصنف  " + subItemMap.SubItemName + " بنجاح ";
                    model.Success = true;
                }
            }
            return model;
        }


    }
}
