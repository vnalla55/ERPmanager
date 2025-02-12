using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class PaymentTermBillComViewModel
    {
        public string id { get; set; }
        public string name { get; set; }
        public string entity { get; set; }
        public int netDue { get; set; }
    }
    public class PaymentTermResponseViewModel
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public PaymentTermBillComViewModel response_data { get; set; }
    }
}
