using System;
using System.Collections.Generic;
using System.Text;

namespace CoreOne.HubStore.Dtos.UserDetail
{
    public interface IBaseUserRolesDto
    {
        object UserId { get; }
        object RoleId { get; }
    }
}
