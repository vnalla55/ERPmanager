using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComBillPayListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComBillPayData> response_data { get; set; }
    }

    public class BillComBillPayData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string billId { get; set; }
        public string name { get; set; }
        public string paymentStatus { get; set; }
        public decimal amount { get; set; }
        public string description { get; set; }
        public string processDate { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string paymentType { get; set; }
        public string syncReference { get; set; }
        public bool toPrintCheck { get; set; }
        public string chartOfAccountId { get; set; }
        public string sentPayId { get; set; }
        public bool allowExport { get; set; }

        public string error_code { get; set; }
        public string error_message { get; set; }

    }
}
