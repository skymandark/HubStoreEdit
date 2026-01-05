using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class SectionTypeService : BaseService<SectionType>, ISectionTypeService
    {
        public SectionTypeService(IRepository<SectionType> repository) : base(repository)
        {
        }

        public SuccessMessageDto add_EditSectionType(SectionTypeVm sectionType, string userId, string userName, string ipAddress)
        {
            var successModel = new SuccessMessageDto();
            if (sectionType.BaseId == 0)
            {
                var model = new SectionType();
                model.BaseId = _repository.GetMaxId();
                model.NameArab = sectionType.NameArab;
                model.NameEng = sectionType.NameEng;
                model.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                model.ActionDate = DateTime.Now;
                model.ActionType = "I";

                // try to insert in Db
                _repository.Insert(model);
                _repository.SaveChanges();

                // SuccessModel 
                successModel.Success = true;
                successModel.Message = "تم إضافة نوع القسم برقم : " + model.BaseId + " بنجاح ";
            }
            else
            {
                var sectionTypeInDb = _repository.GetAll().AsQueryable().Where(x => x.BaseId == sectionType.BaseId).FirstOrDefault();

                if (sectionTypeInDb != null)
                {
                    sectionTypeInDb.NameArab = sectionType.NameArab;
                    sectionTypeInDb.NameEng = sectionType.NameEng;
                    sectionTypeInDb.ActionType = "U";

                    // try to update
                    _repository.Update(sectionTypeInDb);
                    _repository.SaveChanges();

                    // SuccessModel 
                    successModel.Success = true;
                    successModel.Message = "تم تعديل نوع القسم برقم : " + sectionTypeInDb.BaseId + " بنجاح ";
                }
            }

            return successModel;
        }

        public SuccessMessageDto DeleteSectionType(int id)
        {
            var sectionTypeInDb = _repository.GetAll().AsQueryable().Where(x => x.BaseId == id).FirstOrDefault();

            var successModel = new SuccessMessageDto();

            if (sectionTypeInDb != null)
            {

                // try to delete from db
                _repository.Delete(sectionTypeInDb);
                _repository.SaveChanges();

                // successModel
                successModel.Success = true;
                successModel.Message = "تم حذف نوع القسم رقم : " + id +" بنجاح ";
            }
            else {
                successModel.Success = false;
                successModel.Message = "حدث خطأ اثناء حذف نوع القسم رقم : " + id;
            }

            return successModel;
        }

        public IQueryable<SectionTypeVm> GetAllSectionTypes()
        {
            var data = _repository.GetAll().AsQueryable().Select(x => new SectionTypeVm
            {

                BaseId = x.BaseId,
                NameArab = x.NameArab,
                NameEng = x.NameEng
            });
            return data;
        }

        public SectionTypeVm GetSectionTypeData(int id)
        {
            var sectionType = _repository.GetAll().AsQueryable().Where(x => x.BaseId == id).FirstOrDefault();

            var model = new SectionTypeVm();

            if (sectionType != null)
            {
                model.BaseId = sectionType.BaseId;
                model.NameArab = sectionType.NameArab;
                model.NameEng = sectionType.NameEng;
            }
            return model;
        }
    }
}
