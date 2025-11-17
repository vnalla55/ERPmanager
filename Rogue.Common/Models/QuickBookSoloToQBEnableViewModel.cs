using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class QuickBookSoloToQBEnableViewModel
    {
        public bool SoloToQbInvoiceEnable { get; set; } = false;
        public bool SoloToQbCustomerEnable { get; set; } = false;
        public bool SoloToQbExpenseEnable { get; set; } = false;
        public bool SoloToQbItemClassEnable { get; set; } = false;
        public bool SoloToQbPaymentMethodEnable { get; set; } = false;
        public bool SoloToQbGLCodeEnable { get; set; } = false;
        public bool SoloToQbBranchLocationEnable { get; set; } = false;
        public bool SoloToQbBranchVendorEnable { get; set; } = false;
        public bool SoloToQbItemCodeEnable { get; set; } = false;
        public bool SoloToQbItemCategoryEnable { get; set; } = false;
        public bool SoloToQbInvoicePaymentEnable { get; set; } = false;
        public bool SoloToQbUserEnable { get; set; } = false;
        public bool EnableDeletionOfInvoicesFromSolo { get; set; } = false;
        public bool QuickBookToSoloWebHookEnable { get; set; } = false;
        public bool QuickBookIsConnected { get; set; } = true;
        public string QuickBookAPIToken{ get; set; }
    }
}
