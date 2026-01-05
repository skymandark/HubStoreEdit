using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Service.Extensions
{
    public static class IEnumerableExtension
    {
        public static IEnumerable<SelectListItem> ToSelectListItemSection<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("SectionName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }
        public static IEnumerable<SelectListItem> ToSelectListItemImportType<T>(this IEnumerable<T> items, int? selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("NameArab"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }
        public static IEnumerable<SelectListItem> ToSelectListItemMainItem<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("MainItemName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }
        public static IEnumerable<SelectListItem> ToSelectListItemSubItem<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("SubItemName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }
        public static IEnumerable<SelectListItem> ToSelectListItemName<T>(this IEnumerable<T> items, int? selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("NameArab"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }


        public static IEnumerable<SelectListItem> ToSelectListDriverName<T>(this IEnumerable<T> items, long? selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("NameArab"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }


        public static IEnumerable<SelectListItem> ToSelectListItem_Name<T>(this IEnumerable<T> items, int? selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("Name_Arab"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListItemFlagNature<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("FlagNatureName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListVendors<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("VendorName"),
                       Value = item.GetPropertyValue("VendorId"),
                       Selected = item.GetPropertyValue("VendorId").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListItemFlagType<T>(this IEnumerable<T> items, int? selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("FlagTypeName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListItemFlagMiDef<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("MainItemFlagDefName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListRequestDef<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("RequestName_Arab"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListApproveDef<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("ApprovName"),
                       Value = item.GetPropertyValue("Id"),
                       Selected = item.GetPropertyValue("Id").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListItemFlagMiDetail<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("MainItemFlagDetailsName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListItemMainItems<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("MainItemName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }

        public static IEnumerable<SelectListItem> ToSelectListActiveIngredient<T>(this IEnumerable<T> items, int selectedValue)
        {
            return from item in items
                   select new SelectListItem
                   {
                       Text = item.GetPropertyValue("ActiveIngredientName"),
                       Value = item.GetPropertyValue("BaseId"),
                       Selected = item.GetPropertyValue("BaseId").Equals(selectedValue.ToString())
                   };
        }

        public static string GetPropertyValue<T>(this T item, string propertyName)
        {
            return item.GetType().GetProperty(propertyName)
                ?.GetValue(item, null).ToString();
        }
    }
}
