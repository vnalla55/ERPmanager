using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketListViewModel
    {
        public Guid JobTicketId { get; set; }

        public string JobTicketNo { get; set; }

        public string CustomerName { get; set; }

        public string CreatedByName { get; set; }

        public string UpdatedByName { get; set; }

        public string SupervisorName { get; set; }
        public string CustomerRepresentativeName { get; set; }

        public string LeaseLocationName { get; set; }

        public string AFENumber { get; set; }

        public string BillingTypeName { get; set; }

        public string JobClassTypeName { get; set; }
        public decimal GrandTotal { get; set; }
        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }

        public decimal InvoiceTotal { get; set; }

        //public string InvoiceNo { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceNos { get; set; }

        public int CommentsCount { get; set; }
        public bool IsItemDetailExist { get; set; }
        public string JobTicketFile { get; set; }
        public bool IsJobTicketFileAvailable { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    return CommonString.Draft;
                else
                    return "";
            }
        }
    }

    public class JobTicketListViewModelData
    {
        public List<JobTicketListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
