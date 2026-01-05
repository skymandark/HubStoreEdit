using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;

namespace CoreOne.HubStore.Contracts
{
    public interface IActiveIngredientService : IBaseService<ActiveIngredient>
    {
        List<ActiveIngredient> GetActiveIngredients();
        SuccessMessageDto AddNewMainItem(ActiveIngredient activeIngredient, string userName, string ipAddress);
    }
}
