namespace Rogue.Common.Models
{
    public class UserDashboardViewModel
    {
        public long TotalRevenue { get; set; }
        public long ExpenseCount { get; set; }
        public long TotalCustomersCount { get; set; }
        public long OutstandingInvoicesCount { get; set; }
        public long UnbilledPurchaseOrders { get; set; }
        public long TicketsPendingForInvoice { get; set; }
    }
}
