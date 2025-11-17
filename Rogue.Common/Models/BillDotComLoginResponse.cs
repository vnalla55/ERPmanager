using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillDotComLoginResponse
    {
        public string sessionId { get; set; }
        public string organizationId { get; set; }
        public string userId { get; set; }
        public bool trusted { get; set; }
    }


    public class BillDotComLoginResponseV2Data
    {
        public string sessionId { get; set; }
        public string orgId { get; set; }
        public string apiEndPoint { get; set; }
        public string usersId { get; set; }
        public string error_code { get; set; }
        public string error_message { get; set; }
    }

    public class BillDotComLoginResponseV2
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public BillDotComLoginResponseV2Data response_data { get; set; }
    }


    public class BillComListFilter
    {
        public string field { get; set; }
        public string op { get; set; }
        public string value { get; set; }
    }

    public class BillComSort
    {
        public string field { get; set; }
        public string asc { get; set; }
    }

    public class BillComListOperation
    {
        public int start { get; set; }
        public int max { get; set; }
        public List<BillComListFilter> filters { get; set; }
        public List<BillComSort> sort { get; set; }
        public bool nested { get; set; }
        public string id { get; set; }
        public string objectId { get; set; }
        public bool showAudit { get; set; }

    }

    public class BillComApprover
    {
        public string objectId { get; set; }
        public string entity { get; set; }
    }



        //public class BillDotComErorResponse
        //{
        //    public DateTime timestamp { get; set; }
        //    public string code { get; set; }
        //    public string severity { get; set; }
        //    public string category { get; set; }
        //    public string message { get; set; }
        //    //public List<Param> @params { get; set; }
        //    //public string detail { get; set; }
        //    //public string help { get; set; }
        //}

        //public class Param
        //{
        //    public Additional additional { get; set; }
        //    public string name { get; set; }
        //    public string value { get; set; }
        //}

        //public class Additional
        //{
        //    public string additionalProp { get; set; }
        //}


    }
