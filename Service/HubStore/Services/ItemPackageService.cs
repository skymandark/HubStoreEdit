using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.HubStore.Services
{
    public class ItemPackageService : BaseService<ItemPackage>, IItemPackageService
    {
        public ItemPackageService(IRepository<ItemPackage> repository) : base(repository)
        {
        }

        public SuccessMessageDto AddNewItemPackage(ItemPackageVm itemPackageVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();
            if (itemPackageVm.ItemPackageVmList.Any())
            {
                var lastId = _repository.GetMaxId();
                foreach (var item in itemPackageVm.ItemPackageVmList)
                {

                    if (item.BaseId == 0)
                    {
                        _repository.Insert(new ItemPackage {
                            //BaseId = ++lastId,
                            BaseId = itemPackageVm.ItemId,
                            ItemId = itemPackageVm.ItemId,
                            PackageId = item.PackageId,
                            LevelId = item.LevelId,
                            PackageCount = item.PackageCount,
                            PackageTransactionTypeId = item.PackageTransactionTypeId,
                            IsDefault = item.IsDefault,

                            ActionType = "I",
                            UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                            Hide = false,
                            ActionDate = DateTime.Now,
                        });
                        lastId++;
                    }
                    else
                    {
                        var dbModel = _repository.Get(item.BaseId);
                        if (dbModel != null)
                        {
                            dbModel.PackageId = item.PackageId;
                            dbModel.LevelId = item.LevelId;
                            dbModel.PackageCount = item.PackageCount;
                            dbModel.PackageTransactionTypeId = item.PackageTransactionTypeId;
                            dbModel.IsDefault = item.IsDefault;
                            dbModel.ActionType = "U";
                            dbModel.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                            dbModel.Hide = false;
                            dbModel.ActionDate = DateTime.Now;
                        }
                    }
                }
            }
            _repository.SaveChanges();

            model.Message = "تم اضافه الوحدات بنجاح";
            model.Success = true;

            return model;
        }

        public int QuantityOfItemPackageInLevel1(int itemPackageId , int itemId)
        {
            var selectedLevel = _repository.Get(itemPackageId).LevelId;

            var list = _repository.GetAll().AsQueryable().Where(n => n.ItemId == itemId && n.LevelId < selectedLevel).ToList();

            var result = list.OrderBy(n => n.LevelId).Aggregate(1, (x, y) => x * y.PackageCount);
            return result;
        }

        public decimal GetPriceOfLevel1(int itemPackageIdInBalance, decimal priceInBalance , int itemId)
        {
            var result = QuantityOfItemPackageInLevel1(itemPackageIdInBalance, itemId) * priceInBalance;
            return result;
        }

        public int ToLowestPackage(int itemid, int quantity, int fromItemPackageId)
        {
            var selectedLevelId = _repository.Get(fromItemPackageId).LevelId;
            var list = _repository.GetAll().AsQueryable().Where(n => n.ItemId == itemid && n.LevelId >= selectedLevelId).ToList().OrderBy(n => n.LevelId);

            var quanityOfLowestPackage = list.Aggregate(1, (x, y) => x * y.PackageCount);

            var result = quantity * quanityOfLowestPackage;

            return result;
        }

        public int FromLowestPackage(int itemid, int quantity, int ToItemPackageId)
        {
            var selectedLevelId = _repository.Get(ToItemPackageId).LevelId;
            var list = _repository.GetAll().AsQueryable().Where(n => n.ItemId == itemid && n.LevelId >= selectedLevelId).ToList().OrderBy(n => n.LevelId);

            var quanityOfLowestPackage = list.Aggregate(1, (x, y) => x * y.PackageCount);

            var result = quantity / quanityOfLowestPackage;

            return result;
        }
    }
}
