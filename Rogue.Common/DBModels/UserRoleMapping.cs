using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class UserRoleMapping
    {
        [Key]
        public Guid RoleMappingId { get; set; }

        public Guid UserId { get; set; }

        public long RoleId { get; set; }

    }
}
