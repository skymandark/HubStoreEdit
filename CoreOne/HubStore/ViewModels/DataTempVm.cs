using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.ViewModels
{
    public class DataTempVm
    {
        public string Header { get; set; }
        public List<DataTempDto> DetailList { get; set; }
    }
    public class DataTempDto
    {
        public int TempOrder { get; set; }
        public string TempContent { get; set; }
    }
    public class DataTempSend
    {
        public string Header { get; set; }
        public string Detail { get; set; }
        public int TempOrder { get; set; }
        public bool IsUpdate { get; set; }
    }
}
