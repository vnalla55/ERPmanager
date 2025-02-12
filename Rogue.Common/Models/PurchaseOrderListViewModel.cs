using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PurchaseOrderListViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public DateTime RequestDate { get; set; }

        public string RequestBy { get; set; }

        public string CustomerName { get; set; }

        public string BillableName { get; set; }

        public string JobTicketNo { get; set; }

        public string GLCode { get; set; }

        public string VendorName { get; set; }

        public string SupervisorName { get; set; }

        public string LeaseLocationName { get; set; }

        public string YardLocationName { get; set; }

        public string POType { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    return CommonString.Draft;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
    }

    public class PurchaseOrderListViewModelData
    {
        public List<PurchaseOrderListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
