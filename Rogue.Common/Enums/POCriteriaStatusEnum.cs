namespace Rogue.Common.Enums
{
    public enum POCriteriaStatusEnum : int
    {
        NoError = 0,
        MarkUpError = 1,
        BillingError = 2,
        OrderNotReceived = 3,
        MissingInvoice = 4,
        PricingError = 5
    }
}
