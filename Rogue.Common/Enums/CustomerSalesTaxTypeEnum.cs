using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum CustomerSalesTaxTypeEnum : int
    {
        [Description("Customer Location (Pull tax from tax master)")]
        CustomerLocation = 1,
        [Description("Customer Lease Location (Pull tax from tax master)")]
        CustomerLeaseLocation = 2,
        [Description("Branch Location (Pull tax from tax master)")]
        BranchLocation = 3,
        [Description("Custom Tax(%)")]
        CustomTax = 4,


    }
}
