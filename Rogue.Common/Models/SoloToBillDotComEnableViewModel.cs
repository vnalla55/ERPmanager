using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class SoloToBillDotComEnableViewModel
    {
        public bool SoloToBDCBillEnable { get; set; } = false;
        public bool SoloToBDCBillAttachementsEnable { get; set; } = false;
        public bool SoloToBDCPaymentTermsEnable { get; set; } = false;
        public bool SoloToBDCLocationEnable { get; set; } = false;
        public bool SoloToBDCItemClassEnable { get; set; } = false;    //accounting class
        public bool SoloToBDCGlCodeEnable { get; set; } = false;      //chart of account
        public bool SoloToBDCBillNotesEnable { get; set; } = false;
        public bool SoloToBDCCustomerEnable { get; set; } = false;

        public bool SoloToBDVendorEnable { get; set; } = false;
        public bool SyncVendorPaymentBillEnable { get; set; } = false;
    }
}
