using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IItemActiveIngredientsService : IBaseService<ItemActiveingred>
    {
        void AddNewActiveIngredients(ItemActiveIngredientVm model, string userName, string ipAddress);
        List<ItemActiveIngredientDto> GetItemActiveIngredientsByItemId(int itemId);
    }
}
