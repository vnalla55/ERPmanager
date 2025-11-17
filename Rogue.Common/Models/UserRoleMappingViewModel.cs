using System;

namespace Rogue.Common.Models
{
    public class UserRoleMappingViewModel
    {
        public Guid RoleMappingId { get; set; }

        public Guid UserId { get; set; }

        public long RoleId { get; set; }
    }

    public class UserRoleMapingRoleIds
    {
        public long RoleId { get; set; }
    }
}
