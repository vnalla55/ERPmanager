using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorRolePermissionModel
    {
        public VendorRolePermissionModel()
        {
            RolePermissionList = new List<RolePermissionDetails>();
        }

        public List<RolePermissionDetails> RolePermissionList { get; set; }

        public string StrRoleId { get; set; }
        public Guid RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsAdmin { get; set; }
        public Guid ModifyBy { get; set; }
        public Guid? UserId { get; set; }
    }

    public class RolePermissionDetails
    {
        public int MenuId { get; set; }
        public string MenuTitle { get; set; }
        public bool View { get; set; }
        public bool Create { get; set; }
        public bool Modify { get; set; }
        public bool Delete { get; set; }
        public int? ParentId { get; set; }
    }
}
