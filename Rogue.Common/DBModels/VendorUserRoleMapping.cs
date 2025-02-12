using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class VendorUserRoleMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid VendorUserId { get; set; }

        public Guid VendorRoleId { get; set; }
    }
}
