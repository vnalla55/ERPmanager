using Rogue.Common.Models;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class LoginSuccessResponse
    {
        public string Token { get; set; }

        public UserModel User { get; set; }
        public List<TenantViewModel> Tenants { get; set; }
    }
}