using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum InvoiceFileTypeEnum : int
    {
        [Description("Field Ticket Summary")]
        FieldTicketSummary = 1,
        [Description("Combined Item Summary")]
        CombinedItemSummary = 2,
        [Description("Item Detail Summary")]
        ItemDetailSummary = 3,
    }
}
