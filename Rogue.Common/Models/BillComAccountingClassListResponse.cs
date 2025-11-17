using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComAccountingClassListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComAccountingClass> response_data { get; set; }
    }

    public class BillComAccountingClass
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string shortName { get; set; }
        public string isActive { get; set; }
        public string name { get; set; }
        public string parentActgClassId { get; set; }
        public string description { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string mergedIntoId { get; set; }

        public string error_code { get; set; }
        public string error_message { get; set; }
    }
}
