using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillDotComSettingModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string OrganizationId { get; set; }
        public string DeveloperKey { get; set; }

        public string AppEnvironment { get; set; }

        // V3 API - Single base URL property (environment-aware)
        public string BaseApiUrl { get; set; }

        // Legacy V2 properties (kept for backward compatibility during migration)
        public string BaseApiUrlSandBox { get; set; }
        public string BaseApiUrlProduction { get; set; }

        public string SessionId { get; set; }

        public bool SoloToBDCBillEnable { get; set; } = false;
        public bool SoloToBDCBillAttachmentsEnable { get; set; } = false;
        public bool SoloToBDCPaymentTermsEnable { get; set; } = false;
        public bool SoloToBDCLocationEnable { get; set; } = false;
        public bool SoloToBDCItemClassEnable { get; set; } = false;    //accounting class
        public bool SoloToBDCGlCodeEnable { get; set; } = false;      //chart of account



        public string BaseApiUrlSandBoxV3 { get; set; }
        public string BaseApiUrlProductionV3 { get; set; }

    }
}
