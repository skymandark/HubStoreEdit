using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.ViewModels
{
    public class SalesReportCategories
    {
     
            public List<BranchNames> Branches { get; set; }
            public List<SectionDto> Sections { get; set; }
            public List<MainItemDto> MainItems { get; set; }
            public List<SubItemDto> SubItems { get; set; }
        }
    
}
