using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeePayRaiseHistory
    {
        [Key]
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        public decimal PayRate { get; set; }

        public DateTime DateIssued { get; set; }

        public DateTime? DateEnded { get; set; }

        public Guid RequestedEmployeeId { get; set; }

        public string ApprovedBy { get; set; }

        public int Status { get; set; }

        public int RegularPayType { get; set; }

        public int ApprovedStatus { get; set; }

        public string RejectReason { get; set; }

    }
}
