using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class StateAgencyMaster
    {
        [Key]
        public Guid StateAgencyId { get; set; }

        public long StateId { get; set; }

        public string TaxDepartmentName { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public Nullable<int> DueDate { get; set; }
    }
}
