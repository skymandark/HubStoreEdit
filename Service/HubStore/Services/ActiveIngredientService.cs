using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Service.HubStore.Services
{
    public class ActiveIngredientService : BaseService<ActiveIngredient>, IActiveIngredientService
    {
        public ActiveIngredientService(IRepository<ActiveIngredient> repository) : base(repository)
        {
        }

        public List<ActiveIngredient> GetActiveIngredients()
        {
            var activeIngredients = _repository.GetAll().Select(x => new ActiveIngredient()
            {
                BaseId = x.BaseId,
                ActiveIngredientName = x.ActiveIngredientName,
                ManufactureCompanyName = x.ManufactureCompanyName,
                ManufactureCompanyAddress = x.ManufactureCompanyAddress,
                ManufactureCompanyEmail = x.ManufactureCompanyEmail,
                ManufactureCompanyWebsite = x.ManufactureCompanyWebsite,
                SubstituteActiveIngredient = x.SubstituteActiveIngredient,
                Notes = x.Notes
            }).ToList();

            return activeIngredients;
        }

        public SuccessMessageDto AddNewMainItem(ActiveIngredient activeIngredient, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            if (activeIngredient.BaseId == 0)
            {
                // For Create
                activeIngredient.BaseId = _repository.GetMaxId();
                activeIngredient.ActionType = "I";
                activeIngredient.ActionDate = DateTime.Now;
                activeIngredient.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                activeIngredient.Hide = false;
                _repository.Insert(activeIngredient);
                _repository.SaveChanges();

                model.Message = " تم اضافة المادة الفعالة  " + activeIngredient.ActiveIngredientName + " بنجاح ";
                model.Success = true;
            }
            else
            {
                // For Update
                var oldSection = _repository.FindBy(x => x.BaseId == activeIngredient.BaseId).AsNoTracking().FirstOrDefault();
                if (oldSection != null)
                {
                    oldSection.ActionType = "U";
                    oldSection.ActionDate = DateTime.Now;
                    activeIngredient.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(activeIngredient);
                    _repository.SaveChanges();

                    model.Message = " تم تعديل المادة الفعالة  " + activeIngredient.ActiveIngredientName + " بنجاح ";
                    model.Success = true;
                }
            }
            return model;
        }
    }
}
