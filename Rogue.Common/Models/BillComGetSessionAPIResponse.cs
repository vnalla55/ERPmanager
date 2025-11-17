using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComGetSessionAPIResponse

    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public BillComSessionDetail response_data { get; set; }

    }

    public class BillComSessionDetail
    {
        public string organizationId { get; set; }
        public string userId { get; set; }
        public string userName { get; set; }
        public List<string> modules { get; set; } = new List<string>();
        public bool csEmulation { get; set; }
        public bool isAppUser { get; set; }
        public bool isOpsUser { get; set; }

        public string error_code { get; set; }
        public string error_message { get; set; }

    }



    //For V3 
    public class BillComGetSessionAPIResponseV3
    {
        public string organizationId { get; set; }
        public string userId { get; set; }
        public string mfaStatus { get; set; }
        public bool mfaBypass { get; set; }

    }

    



}
