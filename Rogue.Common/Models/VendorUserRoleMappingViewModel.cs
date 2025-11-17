using System;

namespace Rogue.Common.Models
{
    public class VendorUserRoleMappingViewModel
    {
        public Guid Id { get; set; }

        public Guid VendorUserId { get; set; }

        public Guid VendorRoleId { get; set; }
    }
}
