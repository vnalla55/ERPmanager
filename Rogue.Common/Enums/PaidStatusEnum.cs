namespace Rogue.Common.Enums
{
    public enum PaidStatusEnum : int
    {
        Paid = 1,
        Unpaid = 2
    }

    public enum BillPaidStatusEnum : int
    {
        Pending = 1,
        Paid = 2,
        PartiallyPaid = 3
    }

    public enum BillComBillPaymentStatusEnum : int
    {
        Scheduled = 1,
        Paid = 2,
        Canceled = 3,
        Void = 4
    }
}
