//using System.Collections.Generic;

//namespace CoreOne.HubStore.Dtos.UserDetail
//{
//    public class UserDetailDto
//    {
//        public string UserName { get; set; }
//        public string UserId { get; set; }
//        public int? UserSerial { get; set; }
//        public string PinCode { get; set; }
//        public string Menus { get; set; }
//        public string Flags { get; set; }
//        public string Apps { get; set; }
//        public string Branches { get; set; }
//    }

//    public class UserDto
//    {
//        public string UserId { get; set; }
//        public string UserName { get; set; }
//        public int? UserSerial { get; set; }
//        public int? EmployeeId { get; set; }
//        public string PinCode { get; set; }
//        public string Email { get; set; }
//        public string PhoneNumber { get; set; }
//    }

//    public class UserDataDto
//    {
//        public string UserName { get; set; }
//        public string UserId { get; set; }
//        public int? UserSerial { get; set; }
//        public string PinCode { get; set; }

//        public List<MenusDto> Menus { get; set; }
//        public List<int> Flags { get; set; }
//        public List<int> Apps { get; set; }
//        public List<int> Branches { get; set; }
//    }


//    public class UserInfoDto
//    {
//        public string UserId { get; set; }
//        public string UserName { get; set; }
//        public int UserSerial { get; set; }
//        public string PinCode { get; set; }
//        public int? EmployeeId { get; set; }
//        public bool IsAdmin { get; set; }
//        public List<MenuDto> Menus { get; set; }
//        public List<int> Flags { get; set; }
//        public List<int> Apps { get; set; }
//        public List<int> Branches { get; set; }
//    }

//    public class MenuDto
//    {
//        public int MenuId { get; set; }
//        public string MenuName { get; set; }
//        public int? MainMenu { get; set; }
//        public int? Section { get; set; }
//        public bool? Show { get; set; }
//        public int? ApplicationId { get; set; }
//        public string Icon { get; set; }
//        public string HeaderName { get; set; }
//        public bool IsFavorite { get; set; }
//        public int MenuOrder { get; set; }
//        public string MenuUrl { get; set; }
//        public bool IsMain { get; set; }

//        public List<MenuDto> items { get; set; }
//    }
//}