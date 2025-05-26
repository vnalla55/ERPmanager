using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum ApprovedStatusEnum : int
    {
        Draft = 0,
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Void = 4,
        Closed = 5,
        //UnApproved=4
    }

    public enum ProjectInvoiceTypeEnum : int
    {
        [Description("Based on Bid Class")]
        BasedonBidClass = 1,
        [Description("Based on Bid Item")]
        BasedonBidItem = 2,
    }

}
