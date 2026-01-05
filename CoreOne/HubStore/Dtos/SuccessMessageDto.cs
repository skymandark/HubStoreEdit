using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos
{
    public class SuccessMessageDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int BaseId { get; set; }
    }
}
