using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Rogue.Common.Models
{
    public   class ItemClassesBillComViewModel
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string isActive { get; set; }

        public string name { get; set; }
    }
    public class ItemClassesBillComResponseViewModel : ItemClassesBillComViewModel
    {
      
        public string shortName { get; set; }
        public string parentActgClassId { get; set; }
        public string description { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string mergedIntoId { get; set; }
    }
    public class ActgClassResponseViewModel
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public ItemClassesBillComResponseViewModel response_data { get; set; }
    }

    
}
