using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectListViewModel
    {
        public Guid ProjectId { get; set; }

        public string ProjectOrQuoteName { get; set; }

        public string CustomerName { get; set; }

        public decimal TotalCost { get; set; }

        public decimal TotalQuote { get; set; }

        public DateTime CreatedDate { get; set; }

        public int ApprovedStatus { get; set; }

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

        public string ApprovedBy { get; set; }
        public string InvoiceType { get; set; }

        public string ContactPersonName { get; set; }

        public string RejectReason { get; set; } = string.Empty;

        public Nullable<DateTime> CustomerReceivedDate { get; set; }

        public int CustomerApprovedStatus { get; set; }

        public string CustomerApprovedStatusText
        {
            get
            {
                if (CustomerApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (CustomerApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (CustomerApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string CustomerRejectReason { get; set; } = string.Empty;

        public string CustomerQuoteApproverName { get; set; }
        public string ProjectType { get; set; }

    }

    public class ProjectListViewModelData
    {
        public List<ProjectListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
