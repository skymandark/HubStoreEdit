using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CoreOne.HubStore.Dtos.UserDetail
{
    public class MenuDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public int? MainMenu { get; set; }
        public int? Section { get; set; }
        public bool? Show { get; set; }
        public int? ApplicationId { get; set; }
        public string Icon { get; set; }
        public string HeaderName { get; set; }
        public bool IsFavorite { get; set; }
        public int MenuOrder { get; set; }
        public string MenuUrl { get; set; }
        public bool IsMain { get; set; }

        public List<MenuDto> items { get; set; }
    }
}
