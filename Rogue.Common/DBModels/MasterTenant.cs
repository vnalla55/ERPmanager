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

        public ICollection<UserTenant> UserTenants { get; set; }
    }
}
