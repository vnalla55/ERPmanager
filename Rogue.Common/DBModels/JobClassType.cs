using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobClassType
    {
        [Key]
        public Guid JobClassTypeId { get; set; }

        public string JobClassTypeName { get; set; }

        public string TaxApplicable { get; set; }

        public string Note { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }

    }
}
