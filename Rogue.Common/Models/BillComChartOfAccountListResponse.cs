using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComChartOfAccountListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComChartOfAccount> response_data { get; set; }
    }

    public class BillComChartOfAccount
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string isActive { get; set; }
        public string accountNumber { get; set; }
        public string accountType { get; set; }
        public string description { get; set; }
        public string parentChartOfAccountId { get; set; }
        public string ca1099FormType { get; set; }
        public string ca1099Type { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string mergedIntoId { get; set; }
    }
}
