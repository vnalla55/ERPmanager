using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public static class StateAgencyTaxEnum
    {
        public enum Status
        {
            Open = 1,
            Due = 2,
            OverDue = 3,
            Paid = 4
        }

        public enum TaxPeriod
        {
            [Description("This Month")]
            ThisMonth = 1,
            [Description("This Quarter")]
            ThisQuarter = 2,
            [Description("This Year")]
            ThisYear = 3,
            [Description("Last Month")]
            LastMonth = 4,
            [Description("Last Quarter")]
            LastQuarter = 5,
            [Description("Last Year")]
            LastYear = 6
        }
    }
}
