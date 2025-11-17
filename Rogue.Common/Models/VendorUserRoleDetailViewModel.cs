using System;

namespace Rogue.Common.Models
{
    public class VendorUserRoleDetailViewModel
    {
        public Guid Id { get; set; }

        public Guid VendorUserRoleId { get; set; }

        public string AccessPrivileges { get; set; }

        public bool IsRead { get; set; }

        public bool IsCreate { get; set; }

        public bool IsUpdate { get; set; }

        public bool IsDelete { get; set; }
    }
}
