using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class ItemActiveIngredientsService : BaseService<ItemActiveingred>, IItemActiveIngredientsService
    {
        public ItemActiveIngredientsService(IRepository<ItemActiveingred> repository) : base(repository)
        {

        }

        public void AddNewActiveIngredients(ItemActiveIngredientVm model, string userName, string ipAddress)
        {
            var activeDb = _repository.GetAll().AsQueryable().Where(x => x.ItemId == model.ItemId).ToList();
            if (activeDb.Count > 0)  //update
            {
                _repository.DeleteRange(activeDb);
                _repository.SaveChanges();
                foreach (var item in model.ItemActiveIngredientList)
                {
                    var modelDb = new ItemActiveingred()
                    {
                        BaseId = _repository.GetMaxId(),
                        ItemId = model.ItemId,
                        ActiveIngId = item.ActiveIngId,
                        ActiveIngredientConcentrate = item.ActiveIngredientConcentrate,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        ActionDate = DateTime.Now,
                        ActionType = "U",
                        Hide = false
                    };
                    _repository.Insert(modelDb);
                    _repository.SaveChanges();
                }
            }
            else  //Create
            {
                foreach (var item in model.ItemActiveIngredientList)
                {
                    var modelDb = new ItemActiveingred()
                    {
                        BaseId = _repository.GetMaxId(),
                        ItemId = model.ItemId,
                        ActiveIngId = item.ActiveIngId,
                        ActiveIngredientConcentrate = item.ActiveIngredientConcentrate,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        Hide = false
                    };
                    _repository.Insert(modelDb);
                    _repository.SaveChanges();
                }
            }

        }

        public List<ItemActiveIngredientDto> GetItemActiveIngredientsByItemId(int itemId)
        {
            var data = _repository.GetAll().AsQueryable().Where(x => x.ItemId == itemId)
                .Select(s =>
                new ItemActiveIngredientDto
                {
                    ItemId = s.ItemId,
                    ActiveIngredientConcentrate = s.ActiveIngredientConcentrate,
                    ActiveIngId = s.ActiveIngId,
                    ActiveIngredientName = s.ActiveIngredient.ActiveIngredientName
                });
            return data.ToList();
        }
    }
}
