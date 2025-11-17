using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComUsersListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComUserData> response_data { get; set; }
    }

    public class BillComUserData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string isActive { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string loginId { get; set; }
        public string profileId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string timezoneId { get; set; }
        public string partnerUserGroupType { get; set; }
        public bool isVeridVerified { get; set; }
    }

}
