using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISectionTypeService : IBaseService<SectionType>
    {
        IQueryable<SectionTypeVm> GetAllSectionTypes();
        SectionTypeVm GetSectionTypeData(int id);
        SuccessMessageDto add_EditSectionType(SectionTypeVm sectionType, string userId, string userName, string ipAddress);
        SuccessMessageDto DeleteSectionType(int id);
    }
}
