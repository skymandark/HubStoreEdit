using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreOne.HubStore.Domain
{
    public class DocDetail : BaseObject
    {
        public int HeaderId { get; set; }

        public byte[] Doc { get; set; }

        [StringLength(500, ErrorMessage = "لا يمكن أن تتعدي 500 حرف")]
        public string FileName { get; set; }

        [StringLength(100, ErrorMessage = "لا يمكن أن تتعدي 100 حرف")]
        public string FileType { get; set; }

        [ForeignKey("HeaderId")]
        public DocHeader DocHeader { get; set; }
    }
}
