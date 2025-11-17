using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class EmployeeTransferHistory
    {
        [Key]
        public long Id { get; set; }

        public Guid UserId { get; set; }

        public Guid AssignToId { get; set; }

        public Nullable<Guid> CreatedBy { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }
        public string ApprovedBy { get; set; }
        public int ApprovedStatus { get; set; }
        public string RejectReason { get; set; }

    }
}
