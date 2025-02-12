using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderRequestItem
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public string ChangeOrderNo { get; set; }
        public Guid BidClassId { get; set; }
        public Guid BidItemId { get; set; }
        public int BidItemQty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetProfitMargin { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetProfitMarkup { get; set; }

        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public int Status { get; set; }
        public string RejectReason { get; set; }
    }
}
