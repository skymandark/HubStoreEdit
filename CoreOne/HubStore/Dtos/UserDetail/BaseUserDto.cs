using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos.UserDetail
{
    public class BaseUserDto
    {
        public string Id { get; set; }

        public bool IsDefaultId() => string.IsNullOrEmpty(Id);
    }
}
