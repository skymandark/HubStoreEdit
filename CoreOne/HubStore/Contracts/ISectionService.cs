using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface ISectionService : IBaseService<Section>
    {
        List<SectionVm> GetSections();


        SuccessMessageDto AddNewSection(SectionVm sectionVm, string userName, string iPAddress);
    }
}
