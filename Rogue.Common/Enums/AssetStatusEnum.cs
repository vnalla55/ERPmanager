using System.ComponentModel;

namespace Rogue.Common.Enums
{
    public enum AssetStatusEnum : int
    {
        [Description("Edit")]
        Edit = 0,
        [Description("Check Out")]
        Check_Out = 1,
        [Description("Check In")]
        Check_In = 2,
        [Description("Lost Missing")]
        Lost_Missing = 3,
        [Description("Found Asset")]
        Found_Asset = 4,
        [Description("Repair Asset")]
        Repair_Asset = 5,
        [Description("Broken Asset")]
        Broken_Asset = 6,
        [Description("Dispose Asset")]
        Dispose_Asset = 8,
        [Description("Sell Asset")]
        Sell_Asset = 10,
        [Description("Lease Start")]
        Lease = 11,
        [Description("Lease Return")]
        Lease_Return = 12,
        [Description("Lease Transfer")]
        Transfer = 13,
        [Description("Reserve")]
        Reserve = 14
    }
}
