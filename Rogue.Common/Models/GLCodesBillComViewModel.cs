using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class GLCodesBillComViewModel
    {
        public string entity { get; set; } = "ChartOfAccount";
        public string id { get; set; }
        public string name { get; set; }
        public string isActive { get; set; }
        public string accountNumber { get; set; }
        public string ca1099FormType { get; set; }
        public string ca1099Type { get; set; }
        public string accountType { get; set; }
        public string description { get; set; }
        public string parentChartOfAccountId { get; set; }
    }

   

   
    public class GLCodesBillComReponseViewModel: GLCodesBillComViewModel
    {
      public string id { get; set; }
      public string createdTime { get; set; }
      public string updatedTime { get; set; }
      public string mergedIntoId { get; set; }
      public string error_code { get; set; }
      public string error_message { get; set; }
    }
    public class BillComApiResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public GLCodesBillComReponseViewModel response_data { get; set; }
    }
}
