using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum AmountOrPercentageEnum : int
    {
        [Description("Amount")]
        Amount = 1,
        [Description("Percentage")]
        Percentage = 2
    }

}
