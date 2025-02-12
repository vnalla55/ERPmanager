using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class SendNotificationViewModel
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string MessageHtml { get; set; } 
        public Nullable<int> Type { get; set; }
        public string TypeId { get; set; }
        public Nullable<int> WorkFlowRequestId { get; set; }
    }
}
