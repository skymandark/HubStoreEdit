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
using Microsoft.EntityFrameworkCore;

namespace Service.HubStore.Services
{
    public class ApplicationSettingDetailService : BaseService<ApplicationSettingDetail>, IApplicationSettingDetailService
    {
        private readonly IApplicationSettingMasterService _applicationSettingMasterService;

        public ApplicationSettingDetailService(IRepository<ApplicationSettingDetail> repository, IApplicationSettingMasterService applicationSettingMasterService) : base(repository)
        {
            _applicationSettingMasterService = applicationSettingMasterService;
        }

        public SuccessMessageDto AddNewFlag(ApplicationSettingVm applicationSettingVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            var isMoreValues = OneSelectionHasMoreValue(applicationSettingVm);
            if (isMoreValues)
            {
                model.Success = false;
                model.Message = "برجاء إدخال قيمة واحدة فقط";
            }
            else
            {
                if (applicationSettingVm.BaseId == 0)
                {
                    // For Create
                    var newMasterId = _applicationSettingMasterService.GetMaxId();

                    var orderHeader = new ApplicationSettingMaster()
                    {
                        BaseId = newMasterId,
                        FlagMasterName = applicationSettingVm.FlagMasterName,
                        FlagCount = applicationSettingVm.FlagCount,
                        OneSelection = applicationSettingVm.OneSelection,
                        Notes = applicationSettingVm.Notes,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        Hide = false,
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                    };
                    _applicationSettingMasterService.Insert(orderHeader);

                    var flagDetail = new ApplicationSettingDetail();
                    foreach (var detail in applicationSettingVm.ApplicationSettingDetailList)
                    {
                        flagDetail.BaseId = _repository.GetMaxId();
                        flagDetail.FlagMasterId = newMasterId;
                        flagDetail.FlagDetailName = detail.FlagDetailName;
                        flagDetail.FlagTypeId = detail.FlagTypeId;
                        flagDetail.IsRequired = detail.IsRequired;
                        flagDetail.FlagValue = detail.FlagValue;
                        flagDetail.Notes = detail.Notes;
                        flagDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                        flagDetail.Hide = false;
                        flagDetail.ActionDate = DateTime.Now;
                        flagDetail.ActionType = "I";
                        _repository.Insert(flagDetail);
                        _repository.SaveChanges();
                    }
                    model.Message = " تم اضافة الخاصية بنجاح";
                    model.Success = true;
                }
                else
                {
                    // For Update
                    var oldMaster = _applicationSettingMasterService.FindBy(x => x.BaseId == applicationSettingVm.BaseId).AsNoTracking().FirstOrDefault();
                    if (oldMaster != null)
                    {
                        oldMaster.FlagCount = applicationSettingVm.FlagCount;
                        oldMaster.FlagMasterName = applicationSettingVm.FlagMasterName;
                        oldMaster.OneSelection = applicationSettingVm.OneSelection;

                        _applicationSettingMasterService.Update(oldMaster);

                        var oldDetailDb = _repository.FindBy(x => x.FlagMasterId == applicationSettingVm.BaseId).ToList();
                        _repository.DeleteRange(oldDetailDb);
                        _repository.SaveChanges();

                        var flagDetail = new ApplicationSettingDetail();
                        foreach (var detail in applicationSettingVm.ApplicationSettingDetailList)
                        {
                            flagDetail.BaseId = _repository.GetMaxId();
                            flagDetail.FlagDetailName = detail.FlagDetailName;
                            flagDetail.FlagTypeId = detail.FlagTypeId;
                            flagDetail.IsRequired = detail.IsRequired;
                            flagDetail.FlagValue = detail.FlagValue;
                            flagDetail.FlagMasterId = applicationSettingVm.BaseId;
                            flagDetail.Notes = detail.Notes;
                            flagDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                            flagDetail.Hide = false;
                            flagDetail.ActionDate = DateTime.Now;
                            flagDetail.ActionType = "I";
                            _repository.Insert(flagDetail);
                            _repository.SaveChanges();
                        }

                        model.Success = true;
                        model.Message = " تم تعديل الخاصية بنجاح";
                    }
                }
            }

            return model;
        }

        public bool OneSelectionHasMoreValue(ApplicationSettingVm applicationSettingVm)
        {
            var count = 0;
            if (applicationSettingVm.OneSelection == true)
            {
                foreach (var item in applicationSettingVm.ApplicationSettingDetailList)
                {
                    if (count <= 2)
                    {
                        if (item.FlagValue != null)
                        {
                            count++;
                        }
                    }
                }
            }

            if (count >= 2)
            {
                return true;
            }
            return false;
        }

        public SuccessMessageDto AddFlagValues(List<FlagDetailVm> flagDetailList, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            var masterId = flagDetailList.Select(x => x.FlagMasterId).FirstOrDefault();
            if (masterId != 0)
            {
                var flagDetailData = _repository.GetAll().AsQueryable().Where(x => x.FlagMasterId == masterId).ToList();
                _repository.DeleteRange(flagDetailData);
                _repository.SaveChanges();

                var flagDetail = new ApplicationSettingDetail();
                foreach (var detail in flagDetailList)
                {
                    flagDetail.BaseId = _repository.GetMaxId();
                    flagDetail.FlagDetailName = detail.FlagDetailName;
                    flagDetail.FlagTypeId = detail.FlagTypeId;
                    flagDetail.IsRequired = detail.IsRequired;
                    flagDetail.FlagValue = detail.FlagValue;
                    flagDetail.FlagMasterId = masterId;
                    flagDetail.Notes = null;
                    flagDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    flagDetail.Hide = false;
                    flagDetail.ActionDate = DateTime.Now;
                    flagDetail.ActionType = "I";
                    _repository.Insert(flagDetail);
                    _repository.SaveChanges();
                }

                model.Success = true;
                model.Message = " تمت العملية بنجاج";
            }
            return model;
        }
    }
}
