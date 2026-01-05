using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.ViewModels
{
    public class ItemActiveIngredientDto
    {
        public int ItemId { get; set; }
        public int ActiveIngId { get; set; }
        public string ActiveIngredientName { get; set; }
        public string ActiveIngredientConcentrate { get; set; }
    }
    public class ItemActiveIngredientVm
    {
        public int ItemId { get; set; }
        public List<ItemActiveIngredientList> ItemActiveIngredientList { get; set; }
    }
    public class ItemActiveIngredientList
    {
        public int ActiveIngId { get; set; }
        public string ActiveIngredientConcentrate { get; set; }
    }
}
