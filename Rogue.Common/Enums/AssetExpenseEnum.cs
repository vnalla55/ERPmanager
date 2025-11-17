using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum AssetExpenseEnum : int
    {
        [Description("Fuel")]
        Fuel = 1,
        [Description("Maintenance")]
        Maintenance = 2
    }
}
