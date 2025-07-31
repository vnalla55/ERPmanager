using System;
using System.Collections.Generic;
using System.Text;
using Rogue.Common.DBModels;

namespace Rogue.Common.Models
{
    public class TenantViewModel
    {
        public Guid Id { get; set; }
        public string TenantKey { get; set; }
        public string DbName { get; set; }

        public ICollection<UserTenant> UserTenants { get; set; }
    }

    public class TenantModelData
    {
        public List<TenantViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
