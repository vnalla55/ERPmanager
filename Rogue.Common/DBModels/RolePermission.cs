using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class RolePermission
    {
        [Key]
        public long RolePermissionId { get; set; }
        public long RoleId { get; set; }
        public int MenuItemId { get; set; }
        public int MenuItemActionId { get; set; }
        public bool IsAccess { get; set; }
        public int Status { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
