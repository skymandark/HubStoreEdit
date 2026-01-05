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
    public class SellOrderBonusLevelsService : BaseService<SellOrderBonusLevel>, ISellOrderBonusLevelsService
    {
        private readonly IItemService _itemService;
        public SellOrderBonusLevelsService(IRepository<SellOrderBonusLevel> repository, IItemService itemService) : base(repository)
        {
            _itemService = itemService;
        }

        public IQueryable<SellOrderBonusLevelsDto> GetAllBonusLevels()
        {
            var data = from sellBonus in _repository.GetAll().AsQueryable()
                       join item in _itemService.GetAll().AsQueryable() on sellBonus.ItemId equals item.BaseId
                       select new SellOrderBonusLevelsDto
                       {
                           BaseId = sellBonus.BaseId,
                           ItemId = sellBonus.ItemId,
                           BonusQuantity = sellBonus.BonusQuantity,
                           Quantity = sellBonus.Quantity,
                           FromDate = sellBonus.FromDate,
                           ItemName = item.NameArab,
                           ToDate = sellBonus.ToDate
                       };
            return data;
        }


        public SuccessMessageDto AddNewBonusLevel(string UserId, string UserName, string IpAddress, SellOrderBonusLevelsDto sellOrderBonusLevelsDto)
        {
            var successModel = new SuccessMessageDto();

            if (sellOrderBonusLevelsDto.BaseId == 0)
            {
                foreach (var item in sellOrderBonusLevelsDto.sellOrderBonusLevels)
                {
                    if (item.BaseId == 0)
                    {
                        var itemInDb = _repository.GetAll().AsQueryable().Where(x => x.ItemId == item.ItemId && (
                        (sellOrderBonusLevelsDto.FromDate >= x.FromDate && sellOrderBonusLevelsDto.ToDate <= x.ToDate) || 
                        (sellOrderBonusLevelsDto.FromDate == x.FromDate) || 
                        (sellOrderBonusLevelsDto.FromDate == x.ToDate) || 
                        (sellOrderBonusLevelsDto.ToDate == x.ToDate) || 
                        (sellOrderBonusLevelsDto.ToDate == x.FromDate)) && 
                        x.Quantity == item.Quantity).FirstOrDefault();

                        if (itemInDb != null)
                        {
                            successModel.Success = false;
                            successModel.Message = "نأسف يوجد عرض على هذا الصنف فى تلك الفترة بنفس الكمية و البونص";
                            break;
                        }
                        else
                        {
                            var model = new SellOrderBonusLevel();
                            model.BaseId = _repository.GetMaxId();
                            model.ActionDate = DateTime.Now;
                            model.ActionType = "I";
                            model.BonusQuantity = item.BonusQuantity;
                            model.Quantity = item.Quantity;
                            model.FromDate = sellOrderBonusLevelsDto.FromDate;
                            model.ToDate = sellOrderBonusLevelsDto.ToDate;
                            model.ItemId = item.ItemId;
                            model.Notes = sellOrderBonusLevelsDto.Notes;
                            model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IpAddress, ";");

                            try
                            {
                                _repository.Insert(model);
                                _repository.SaveChanges();
                                successModel.Success = true;
                                successModel.Message = "تم إضافة شريحة/شرائح البونص بنجاح";
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e);
                                successModel.Success = false;
                                successModel.Message = "نأسف لقد حدث خطأ اثناء الإضافة";

                            }
                        }
                    }

                }
            }
            else
            {
                var itemInDb = _repository.GetAll().AsQueryable().Where(x => x.ItemId == sellOrderBonusLevelsDto.ItemId && (
                        (sellOrderBonusLevelsDto.FromDate >= x.FromDate && sellOrderBonusLevelsDto.ToDate <= x.ToDate) ||
                        (sellOrderBonusLevelsDto.FromDate == x.FromDate) ||
                        (sellOrderBonusLevelsDto.FromDate == x.ToDate) ||
                        (sellOrderBonusLevelsDto.ToDate == x.ToDate) ||
                        (sellOrderBonusLevelsDto.ToDate == x.FromDate)) && x.BaseId != sellOrderBonusLevelsDto.BaseId && x.Quantity == sellOrderBonusLevelsDto.Quantity).FirstOrDefault();

                if (itemInDb != null)
                {
                    successModel.Success = false;
                    successModel.Message = "نأسف يوجد شريحة على هذا الصنف فى تلك الفترة بنفس الكمية ";
                }

                else
                {
                    var bonusLevelInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == sellOrderBonusLevelsDto.BaseId);
                    if (bonusLevelInDb != null)
                    {

                        bonusLevelInDb.Quantity = sellOrderBonusLevelsDto.Quantity;
                        bonusLevelInDb.ToDate = sellOrderBonusLevelsDto.ToDate;
                        bonusLevelInDb.FromDate = sellOrderBonusLevelsDto.FromDate;
                        bonusLevelInDb.BonusQuantity = sellOrderBonusLevelsDto.BonusQuantity;
                        bonusLevelInDb.Notes = sellOrderBonusLevelsDto.Notes;

                        try
                        {
                            _repository.Update(bonusLevelInDb);
                            _repository.SaveChanges();
                            successModel.Success = true;
                            successModel.Message = "تم تعديل شريحة البونص بنجاح";
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                            successModel.Success = false;
                            successModel.Message = "نأسف لقد حدث خطأ اثناء التعديل";

                        }

                    }

                }
            }
            return successModel;
        }

        public SuccessMessageDto DeleteBonusLevel(int id)
        {
            var successModel = new SuccessMessageDto();
            var bonusLevelInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            if (bonusLevelInDb != null)
            {

                try
                {
                    _repository.Delete(bonusLevelInDb);
                    _repository.SaveChanges();
                    successModel.Success = true;
                    successModel.Message = "تم الحذف بنجاح";
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    successModel.Success = false;
                    successModel.Message = "نأسف لقد حدث خطأ اثناء الحذف";
                }
            }

            return successModel;
        }

        public decimal GetBonusQty(int Quantity, int ItemId, DateTime DocDate)
        {
            var bonusLevels = _repository.GetAll().AsQueryable().Where(x => x.ItemId == ItemId && DocDate >= x.FromDate && DocDate <= x.ToDate).OrderByDescending(x => x.Quantity).ToList();

            decimal RealQuantity = Quantity;
            decimal BonusQty = 0;
            foreach (var item in bonusLevels)
            {
                BonusQty = BonusQty + (item.BonusQuantity * Math.Floor(Convert.ToDecimal(RealQuantity / item.Quantity)));
                RealQuantity = RealQuantity - (item.Quantity * Math.Floor(Convert.ToDecimal(RealQuantity / item.Quantity)));
            }
            return BonusQty;
        }

        public IQueryable<SellOrderBonusLevelsDto> GetItemPrevBonus(int ItemId)
        {
            var data = from sellBonus in _repository.GetAll().AsQueryable()
                       join item in _itemService.GetAll().AsQueryable() on sellBonus.ItemId equals item.BaseId
                       where item.BaseId == ItemId
                       select new SellOrderBonusLevelsDto
                       {
                           BaseId = sellBonus.BaseId,
                           ItemId = sellBonus.ItemId,
                           BonusQuantity = sellBonus.BonusQuantity,
                           Quantity = sellBonus.Quantity,
                           FromDate = sellBonus.FromDate,
                           ItemName = item.NameArab,
                           ToDate = sellBonus.ToDate
                       };
            return data;
        }
    }
}
