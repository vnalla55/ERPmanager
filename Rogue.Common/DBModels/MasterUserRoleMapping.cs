using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class MasterUserRoleMapping
    {
        [Key]
        public Guid RoleMappingId { get; set; } 
        public Guid UserId { get; set; }        
        public Guid TenantId { get; set; }      
        public int RoleId { get; set; }         
        public DateTime CreatedDate { get; set; }

        // Navigation
        public MasterUsers User { get; set; }
        public Tenant Tenant { get; set; }
        public MasterRoles Role { get; set; }
    }
}
