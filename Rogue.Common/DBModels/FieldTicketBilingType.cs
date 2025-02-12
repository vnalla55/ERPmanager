using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class FieldTicketBilingType
    {
        [Key]
        public Guid BilingTypeId { get; set; }

        public string BilingTypeName { get; set; }

        public string CodeName { get; set; }

        public string Note { get; set; }
        public bool IsSystemRecord { get; set; }
        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

    }
}
