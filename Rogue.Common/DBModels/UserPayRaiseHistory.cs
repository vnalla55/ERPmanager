using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class UserPayRaiseHistory
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PayRate { get; set; }

        public DateTime DateIssued { get; set; }

        public Nullable<DateTime> DateEnded { get; set; }

        public Guid RequestedUserId { get; set; }

        public string ApprovedBy { get; set; }

        public int Status { get; set; }
        public int RegularPayType { get; set; }
        public int ApprovedStatus { get; set; }
        public string RejectReason { get; set; }

    }
}
