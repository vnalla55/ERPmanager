using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class LocationsBillComViewModel
    {
        public string id { get; set; } 
        public string entity { get; set; }
        public string name { get; set; }
        public string shortName { get; set; }
        public string description { get; set; }
    }
    public class LocationsBillResponseViewModel
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public LocationsBillComViewModel response_data { get; set; }
    }
}
