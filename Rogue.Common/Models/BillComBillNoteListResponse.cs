using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComBillNoteListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComeNoteData> response_data { get; set; }
    }

    public class BillComeNoteData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string objectId { get; set; }
        public string message { get; set; }
        public bool isPublic { get; set; }
        public DateTime createdDate { get; set; }
        public string usersId { get; set; }
        public BillComFrom from { get; set; }
        public string error_code { get; set; }
        public string error_message { get; set; }
    }

    public class BillComFrom
    {
        public string usersOrgName { get; set; }
        public string usersLastName { get; set; }
        public string usersFirstName { get; set; }
    }

    public class BillComBillAddNoteRequest
    {
        public string objectId { get; set; }
        public string message { get; set; }
        public bool isPublic { get; set; } = false;
    }

    public class BillComBillAddNoteResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public BillComeNoteData response_data { get; set; }
    }

}
