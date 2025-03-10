using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class SearchRequestModel
    {
        public string searchText { get; set; }
        [Required]
        public DataSourceRequestModel request { get; set; }
        public Guid UserId { get; set; }
        public long roleId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public Guid ItemId { get; set; }
        public long ItemClassId { get; set; }
        public int ExpiredInDays { get; set; }
        public Guid AssignAssetId { get; set; }
        public Guid Id { get; set; }  //Current Table Primary Key Id 
        public long CustomerId { get; set; }
        public int IsApprovedTickets { get; set; }

        public DateTime DueDateStart { get; set; }
        public DateTime DueDateEnd { get; set; }
        public int TaxStatus { get; set; }
        public long BranchId { get; set; }
        public long VendorId { get; set; }

        // Start TimeSheet Report 3 param.
        public Guid PayScheduleDetailId { get; set; }
        public DateTime TimeSheetDate { get; set; }
        public int UserType { get; set; }

        // End TimeSheet
        public Guid BatchId { get; set; }
        public Guid InvoicePaymentId { get; set; }

        public string FromTime { get; set; } //Duration For Time Off Request
        public string ToTime { get; set; }  //Duration For Time Off Request
    }
}
