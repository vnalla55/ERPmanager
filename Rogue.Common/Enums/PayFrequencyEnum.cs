using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum PayFrequencyEnum : int
    {
        Weekly = 40,
        BiWeekly = 80,
    }

    public enum DiscountType : int
    {
        [Description("Discount Percentage")]
        DiscountPercentage = 0,
        [Description("Discount Value")]
        DiscountValue = 1,
    }
}
