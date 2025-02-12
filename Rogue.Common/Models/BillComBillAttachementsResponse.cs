using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Rogue.Common.Models
{
    public class BillComBillAttachementsResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public BillComBillAttachementsData response_data { get; set; }
    }

    public class BillComBillAttachementsData
    {
        public List<BillComDocuments> documents { get; set; }
        public int numPages { get; set; }
    }

    public class BillComDocuments
    {
        //public string entity { get; set; }
        public string id { get; set; }
        public string fileName { get; set; }
        public DateTime createdDate { get; set; }
        //public int numUnprocessed { get; set; }
        //public int firstUnprocessed { get; set; }
        public int numPages { get; set; }
        public string documentRef { get; set; }
        //public string parentDocumentId { get; set; }
        //public string type { get; set; }
        //public string flagPriority { get; set; }
        public string fileUrl { get; set; }
        //public int unprocessedPages { get; set; }
        //public string url { get; set; }
        //public string scanStatus { get; set; }
        //public List<int> associatedPages { get; set; }
        //public List<int> pageNumbers { get; set; }
        //public string thumbNewUrl { get; set; }
        //public string thumbType { get; set; }
       // public List<BillComDocumentsPagesInfo> pagesInfo { get; set; }
    }

    //public class BillComDocumentsPagesInfo
    //{
    //    public int pageNumber { get; set; }
    //    public BillComAssociation association { get; set; }
    //}

    //public class BillComAssociation
    //{
    //    public string type { get; set; }
    //    public string billId { get; set; }
    //    public int associatedPage { get; set; }
    //}
}
