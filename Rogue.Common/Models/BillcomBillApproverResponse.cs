using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class BillcomApprover
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string billId { get; set; }
        public string usersId { get; set; }
        public string actionUsersId { get; set; }
        public string replacedUsersId { get; set; }
        public int sortOrder { get; set; }
        public string status { get; set; }
        public string statusChangedDate { get; set; }
        public string lastReminderDate { get; set; }
        public string isActive { get; set; }
        public string approverSource { get; set; }
        public string denyReason { get; set; }
        public string denyMessage { get; set; }
        public string updatedBy { get; set; }
        public string usersIdType { get; set; }
    }

    public class BillcomBillApproverResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillcomApprover> response_data { get; set; }
    }

}
