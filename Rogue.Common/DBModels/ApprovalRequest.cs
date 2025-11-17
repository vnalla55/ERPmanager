using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class ApprovalRequest
    {
        [Key]
        public Guid Id { get; set; }

        public int WorkFlowApprovalRequestId { get; set; }
        public int ApprovalTypeId { get; set; }
        public string RedirectURL { get; set; }

        public string UniqueId { get; set; }

        public string UniqueNo { get; set; }

        public Guid Approver1 { get; set; }

        public Guid AlternateApprover1 { get; set; }

        public int ApprovedStatus1 { get; set; }

        public Nullable<DateTime> Approver1Date { get; set; }

        public string Approver1Reason { get; set; }

        public Nullable<Guid> Approver2 { get; set; }

        public Nullable<Guid> AlternateApprover2 { get; set; }

        public int ApprovedStatus2 { get; set; }

        public Nullable<DateTime> Approver2Date { get; set; }

        public string Approver2Reason { get; set; }

        public Nullable<Guid> Approver3 { get; set; }

        public Nullable<Guid> AlternateApprover3 { get; set; }

        public int ApprovedStatus3 { get; set; }

        public Nullable<DateTime> Approver3Date { get; set; }

        public string Approver3Reason { get; set; }

        public int Status { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<Guid> ApprovedBy1 { get; set; }
        public Nullable<Guid> ApprovedBy2 { get; set; }
        public Nullable<Guid> ApprovedBy3 { get; set; }


    }
}
