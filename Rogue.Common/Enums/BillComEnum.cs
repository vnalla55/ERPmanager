using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Rogue.Common.Enums
{
    
    public enum BillComApproverStatus:int
    {
        [Description("Pending")]
        Waiting = 0,

        [Description("Viewed")]
        Viewed = 1,

        [Description("Rerouted")]
        Rerouted = 2,

        [Description("Denied")]
        Denied = 3,

        [Description("Approved")]
        Approved = 4,

        [Description("Pending")]
        Upcoming = 5,

        [Description("Stale")]
        Stale = 6
    }

    //For Bill 
    public enum BillComPaymentStatus : int
    {
        [Description("Paid in full")]
        PaidInFull =0,
        
        [Description("Open")]
        Open =1,
        
        [Description("Partial payment")]
        PartialPayment =2,
        
        [Description("Scheduled")]
        Scheduled =4,

        [Description("In Process")]
        InProgress = 6
    }



        
}
