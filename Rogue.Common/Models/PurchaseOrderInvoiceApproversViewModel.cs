using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.Models
{
    public class PurchaseOrderInvoiceApproversViewModel
    {
        public Guid Id { get; set; }
        public Guid POInvoiceId { get; set; }
        public string BillComId { get; set; }

        public string BillcomEntity { get; set; }

        public string BillcomBillid { get; set; }
        public string BillcomUserId { get; set; }
        public string BillcomActionUsersId { get; set; }
        public string BillcomReplacedUsersId { get; set; }
        public int? BillcomSortOrder { get; set; }
        public int? BillcomStatus { get; set; }

        public Nullable<DateTime> BillcomStatusChangeDate { get; set; }

        public Nullable<DateTime> BillcomLastReminderDate { get; set; }

        public int? BillcomIsActive { get; set; }
        public string BillcomUsersIdType { get; set; }
        public string BillcomApproverSource { get; set; }
        public string BillcomDenyReason { get; set; }
        public string BillcomDenyMessage { get; set; }
        public string BillcomUpdatedBy { get; set; }

        public string UserName { get; set; }

        public string BillComStatusText => CommonMethods.GetEnumDescription<BillComApproverStatus>(BillcomStatus);

        public string BillcomStatusChangeDateStr
        {
            get
            {
                return BillcomStatusChangeDate.HasValue? BillcomStatusChangeDate.Value.ToLocalTime().ToString("MMM d, yyyy") : string.Empty;
            }
        }

    }
}
