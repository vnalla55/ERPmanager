using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class MasterRoles
    {
        [Key]
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int Status { get; set; }
        public bool IsSystemRecord { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }

        // Navigation
        public ICollection<MasterUserRoleMapping> UserRoleMappings { get; set; }
    }
}
