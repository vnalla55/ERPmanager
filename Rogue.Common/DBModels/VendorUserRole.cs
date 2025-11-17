using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class VendorUserRole
    {
        [Key]
        public Guid VendorRoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }

        public bool IsDefaultRole { get; set; }

        public long CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<long> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }


    }
}
