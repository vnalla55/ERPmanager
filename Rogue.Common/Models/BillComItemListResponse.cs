using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComItemListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComItemData> response_data { get; set; }
    }

    public class BillComItemData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string isActive { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string description { get; set; }
        public double price { get; set; }
        public double percentage { get; set; }
        public string parentItemId { get; set; }
        public bool hasPurInfo { get; set; }
        public string expenseAccount { get; set; }
        public string purDescription { get; set; }
        public double purCost { get; set; }
        public string chartOfAccountId { get; set; }
        public bool taxable { get; set; }
        public string shortName { get; set; }
        public string mergedIntoId { get; set; }
    }

}
