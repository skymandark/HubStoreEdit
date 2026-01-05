using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class AlternativeSheetDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public List<ActiveIngredient> ActiveIngredientsList { get; set; }
        public int ActiveIngredientId { get; set; }
        public string ActiveIngredientName { get; set; }
        public string Cautions { get; set; }
        public string Concentration { get; set; }
        public int IsPrint { get; set; }
        public int MedicineFormId { get; set; }
        public string MedicineFormName { get; set; }

        public string CompanyNameArab { get; set; }
        public string CompanyNameEng { get; set; }
        public string CompanyDescAr { get; set; }
        public string CompanyDescEng { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyAddress { get; set; }

        public List<AlternativesDetailsDto> AlternativesReportDetialsList { get; set; }
    }

    public class AlternativesDetailsDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public List<ActiveIngredient> ActiveIngredientsList { get; set; }
        public int ActiveIngredientId { get; set; }
        public string ActiveIngredientName { get; set; }
        public string Cautions { get; set; }

        public string Concentration { get; set; }
        public string MediclalFormName{ get; set; }

    }
}
