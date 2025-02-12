using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class AzureEmailSetting
    {
        public string TenantId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string AccountsReceivablesEmail { get; set; }
        public string AccountsPayablesEmail { get; set; }
    }
}
