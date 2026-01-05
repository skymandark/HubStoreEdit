using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Service.HubStore.Services
{
    public class SectionService : BaseService<Section>, ISectionService
    {
        private readonly IRepository<Section> _repository;


        public SectionService(IRepository<Section> repository) : base(repository)
        {
            _repository = repository;

        }

        public List<SectionVm> GetSections()
        {
            var sections = _repository.GetAll().AsQueryable().Select(x => new SectionVm()
            {
                BaseId = x.BaseId,
                SectionName = x.SectionName,
                SectionDescription = x.SectionDescription,
                SectionTypeId = x.SectionTypeId,
                SectionTypeName = x.SectionType.NameArab
            }).ToList();
            return sections;
        }


        public SuccessMessageDto AddNewSection(SectionVm sectionVm, string userName, string iPAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;
            var section = new Section();

            if (sectionVm.BaseId == 0)
            {
                // For Create
                section.BaseId = _repository.GetMaxId();
                section.SectionName = sectionVm.SectionName;
                section.SectionTypeId = sectionVm.SectionType.BaseId;
                section.SectionDescription = sectionVm.SectionDescription;
                section.ActionType = "I";
                section.ActionDate = DateTime.Now;
                section.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";");
                section.Hide = false;
                _repository.Insert(section);
                _repository.SaveChanges();

                model.Message = " تم اضافة قسم رئيسي  " + section.SectionName + " بنجاح ";
                model.Success = true;
            }
            else
            {
                // For Update
                var oldSection = _repository.FindBy(x => x.BaseId == sectionVm.BaseId).AsNoTracking().FirstOrDefault();
                if (oldSection != null)
                {
                    oldSection.SectionName = sectionVm.SectionName;
                    oldSection.SectionTypeId = sectionVm.SectionType.BaseId;
                    oldSection.SectionDescription = sectionVm.SectionDescription;
                    oldSection.ActionType = "U";
                    oldSection.ActionDate = DateTime.Now;
                    section.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", iPAddress, ";");

                    _repository.Update(oldSection);
                    _repository.SaveChanges();

                    model.Message = " تم تعديل قسم رئيسي  " + sectionVm.SectionName + " بنجاح ";
                    model.Success = true;
                }
            }
            return model;
        }
    }
}
