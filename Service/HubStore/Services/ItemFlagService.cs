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
    public class ItemFlagService : BaseService<ItemFlagDetail>, IItemFlagService
    {
        private readonly IMapper _mapper;
        private readonly IItemFlagMasterService _itemFlagMasterService;
        private readonly IItemFlagDetailService _itemFlagDetailService;
        private readonly IItemFlagValueService _itemFlagValueService;
        private readonly IRepository<ItemFlagValue> _itemFlagValueRepository;

        public ItemFlagService(IRepository<ItemFlagDetail> repository, IMapper mapper, IItemFlagMasterService itemFlagMasterService, IItemFlagDetailService itemFlagDetailService, IItemFlagValueService itemFlagValueService, IRepository<ItemFlagValue> itemFlagValueRepository) : base(repository)
        {
            _mapper = mapper;
            _itemFlagMasterService = itemFlagMasterService;
            _itemFlagDetailService = itemFlagDetailService;
            _itemFlagValueService = itemFlagValueService;
            _itemFlagValueRepository = itemFlagValueRepository;
        }

        public List<ItemFlagsVm> GetItemFlags()
        {
            var flags = _itemFlagMasterService.GetAll().AsQueryable().Select(x => new ItemFlagsVm()
            {
                BaseId = x.BaseId,
                FlagMasterName = x.FlagMasterName,
                FlagNatureName = x.FlagNature.FlagNatureName,
            }).ToList();

            return flags;
        }

        public void AddNewDetail(ItemFlagsVm itemFlagsVm, string userName, string ipAddress)
        {
            var detailMap = _mapper.Map<ItemFlagsVm, ItemFlagDetail>(itemFlagsVm);

            if (detailMap.BaseId == 0)
            {
                // For Create
                detailMap.BaseId = _repository.GetMaxId();
                detailMap.FlagDetailName = itemFlagsVm.FlagDetailName;
                detailMap.ItemFlagMasterId = itemFlagsVm.ItemFlagMasterId;
                detailMap.FlagTypeId = itemFlagsVm.FlagTypeId;
                detailMap.IsRequired = itemFlagsVm.IsRequired;
                detailMap.Notes = itemFlagsVm.Notes;
                detailMap.ActionType = "I";
                detailMap.ActionDate = DateTime.Now;
                detailMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                detailMap.Hide = false;
                _repository.Insert(detailMap);
                _repository.SaveChanges();
            }
            else
            {
                // For Update
                var oldDetail = _repository.FindBy(x => x.BaseId == detailMap.BaseId).AsNoTracking().FirstOrDefault();
                if (oldDetail != null)
                {
                    detailMap.FlagDetailName = oldDetail.FlagDetailName;
                    detailMap.ItemFlagMasterId = oldDetail.ItemFlagMasterId;
                    detailMap.FlagTypeId = oldDetail.FlagTypeId;
                    detailMap.IsRequired = oldDetail.IsRequired;
                    detailMap.Notes = oldDetail.Notes;
                    oldDetail.ActionType = "U";
                    oldDetail.ActionDate = DateTime.Now;
                    detailMap.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    _repository.Update(detailMap);
                    _repository.SaveChanges();
                }

            }
        }

        public SuccessMessageDto AddNewFlag(ItemFlagsVm itemFlagsVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            if (itemFlagsVm.BaseId == 0)
            {
                // For Create
                var newMasterId = _itemFlagMasterService.GetMaxId();

                var orderHeader = new ItemFlagMaster()
                {
                    BaseId = newMasterId,
                    FlagMasterName = itemFlagsVm.FlagMasterName,
                    FlagNatureId = itemFlagsVm.FlagNatureId,
                    FlagCount = itemFlagsVm.FlagCount,
                    Notes = itemFlagsVm.Notes,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                    Hide = false,
                    ActionDate = DateTime.Now,
                    ActionType = "I",
                };

                _itemFlagMasterService.Insert(orderHeader);

                var flagDetail = new ItemFlagDetail();

                if (itemFlagsVm.FlagNatureId == 1)
                {
                    flagDetail.BaseId = _repository.GetMaxId();
                    flagDetail.FlagDetailName = itemFlagsVm.FlagMasterName;
                    flagDetail.ItemFlagMasterId = newMasterId;
                    flagDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    flagDetail.Hide = false;
                    flagDetail.ActionDate = DateTime.Now;
                    flagDetail.ActionType = "I";

                    _repository.Insert(flagDetail);
                    _repository.SaveChanges();

                }
                if (itemFlagsVm.FlagNatureId == 2)
                {
                    foreach (var item in itemFlagsVm.ItemFlagDetailList)
                    {
                        flagDetail.BaseId = _repository.GetMaxId();
                        flagDetail.ItemFlagMasterId = newMasterId;
                        flagDetail.FlagDetailName = item.FlagDetailName;
                        flagDetail.FlagTypeId = item.FlagTypeId;
                        flagDetail.IsRequired = item.IsRequired;
                        flagDetail.Notes = item.Notes;
                        flagDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                        flagDetail.Hide = false;
                        flagDetail.ActionDate = DateTime.Now;
                        flagDetail.ActionType = "I";
                        _repository.Insert(flagDetail);
                        _repository.SaveChanges();
                    }
                }


                model.Message = " تم اضافة الخاصية بنجاح";
                model.Success = true;
            }
            else
            {
                // For Update
                var oldMaster = _itemFlagMasterService.FindBy(x => x.BaseId == itemFlagsVm.BaseId).AsNoTracking().FirstOrDefault();
                var oldDetail = _repository.FindBy(x => x.ItemFlagMasterId == oldMaster.BaseId).AsNoTracking().ToList();
                var detail = new ItemFlagDetail();

                if (oldMaster != null)
                {
                    oldMaster.FlagNatureId = itemFlagsVm.FlagNatureId;
                    oldMaster.FlagCount = itemFlagsVm.FlagCount;
                    oldMaster.FlagMasterName = itemFlagsVm.FlagMasterName;

                    _itemFlagMasterService.Update(oldMaster);

                    var oldDetailDb = _repository.FindBy(x => x.ItemFlagMasterId == itemFlagsVm.BaseId).ToList();

                    if (oldDetailDb != null) _repository.DeleteRange(oldDetailDb);
                    _repository.SaveChanges();

                    var flagDetail = new ItemFlagDetail();
                    foreach (var item in itemFlagsVm.ItemFlagDetailList)
                    {
                        flagDetail.BaseId = _repository.GetMaxId();
                        flagDetail.FlagDetailName = item.FlagDetailName;
                        flagDetail.FlagTypeId = item.FlagTypeId;
                        flagDetail.IsRequired = item.IsRequired;
                        flagDetail.ItemFlagMasterId = itemFlagsVm.BaseId;
                        flagDetail.Notes = item.Notes;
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
            return model;
        }

        public SuccessMessageDto AddMasterFlag(ItemFlagsVm itemFlagsVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;

            var flagValues = new ItemFlagValue();
            var oldFlag = _itemFlagValueService.GetAll().AsQueryable().Where(x => x.ItemId == itemFlagsVm.BaseId)
                .ToList();

            if (oldFlag.Any())
            {
                _itemFlagValueRepository.DeleteRange(oldFlag);
                _itemFlagValueRepository.SaveChanges();
            }



            foreach (var item in itemFlagsVm.SelectedValues)
            {
                flagValues.BaseId = _itemFlagValueService.GetMaxId();
                flagValues.ItemId = itemFlagsVm.BaseId;
                flagValues.ItemFlagDetailId = item;
                flagValues.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                flagValues.Hide = false;
                flagValues.ActionDate = DateTime.Now;
                flagValues.ActionType = "I";
                _itemFlagValueService.Insert(flagValues);
            }

            var flagDetailIds = itemFlagsVm.ItemFlagDetailList.Select(x => new { BaseId = x.BaseId });

            var loop = 0;
            foreach (var value in itemFlagsVm.ItemFlagValueList)
            {
                flagValues.BaseId = _itemFlagValueService.GetMaxId();
                flagValues.ItemId = itemFlagsVm.BaseId;
                flagValues.ItemFlagDetailId = flagDetailIds.Select(x => x.BaseId).ElementAt(loop);
                flagValues.FlagValue = value.FlagValue;
                _itemFlagValueService.Insert(flagValues);
                loop++;
            }

            model.Success = true;
            model.Message = " تم إضافة الخاصية بنجاح";

            return model;
        }

    }
}
