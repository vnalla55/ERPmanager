using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComAttachementUploadResponseDetailV3
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedTime { get; set; }
        public string DownloadLink { get; set; }
    }

    public class BillComAttachementUploadResponseV3
    {
        public string uploadId { get; set; }
    }

    public class BillComAttachementUploadStatusV3
    {
        public string documentId { get; set; }
        public string uploadId { get; set; }
        public string status { get; set; }
    }

    public class BilComAttachementOurUseFieds: BillComAttachementUploadResponseDetailV3
    {
        public string documentId { get; set; }
    }


    public class BillComErrorResponseV3 //v3
    {
        public DateTime Timestamp { get; set; }
        public string Code { get; set; }
        public string Severity { get; set; }
        public string Category { get; set; }
        public string Message { get; set; }
        public List<BillComErrorParamV3> Params { get; set; } = new List<BillComErrorParamV3>();
        public string Detail { get; set; }
        public string Help { get; set; }
    }

    public class BillComErrorParamV3   //v3
    {
        public Dictionary<string, string> Additional { get; set; }=new Dictionary<string, string>();
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
