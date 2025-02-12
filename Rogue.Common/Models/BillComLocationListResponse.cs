using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public  class BillComLocationListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComLocationListData> response_data { get; set; }
    }

    public class BillComLocationListData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public object shortName { get; set; }
        public string isActive { get; set; }
        public object description { get; set; }
        public string parentLocationId { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string mergedIntoId { get; set; }
    }
}
