using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class UserTenant
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public DateTime CreatedDate { get; set; }

        public MasterUsers User { get; set; }
        public Tenant Tenant { get; set; }
        public UserTenantDetails UserTenantDetails { get; set; }
    }
}
