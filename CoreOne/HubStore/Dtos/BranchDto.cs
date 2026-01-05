using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos
{
    public class BranchDto
    {
        public long BaseId { get; set; }        // بدل Id
        public string NameArab { get; set; }    // بدل Name_Arab
        public string NameEng { get; set; }     // بدل Name_Eng
        public int BranchTypeId { get; set; }
        public int CityId { get; set; }
        public int DistrictId { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool NoReplenishment { get; set; }
        public int? DeliveryHour { get; set; }
        public bool Expire { get; set; }
        public int? BranchClassificationId { get; set; }
        public int? MainBranchId { get; set; }


    }
}
