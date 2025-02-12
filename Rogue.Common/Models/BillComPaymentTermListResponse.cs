using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComPaymentTermListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComPaymentTermListData> response_data { get; set; }
    }

    public class BillComPaymentTermListData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string name { get; set; }
        public int netDue { get; set; }
    }

}
