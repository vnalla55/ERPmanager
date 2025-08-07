using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class Tenant
    {
        public Guid Id { get; set; }
        public string TenantKey { get; set; }
        public string DbName { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? CreatedBy { get; set; }
        public ICollection<UserTenant> UserTenants { get; set; }
        public ICollection<MasterUserRoleMapping> UserRoleMappings { get; set; }
    }
}
