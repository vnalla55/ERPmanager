using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class QuickBookSetttingModel
    {
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }
        public string RealmID { get; set; }
        public string RefreshToken { get; set; }
        public string AppEnvironment { get; set; }
        public string BaseUrlSandBox { get; set; }
        public string BaseUrlProduction { get; set; }
        public string RedirectURI { get; set; }
        public string BaseAuthURL { get; set; }
    }
}
