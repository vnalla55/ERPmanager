using System;

namespace Rogue.Common.DBModels
{
    public class PORecurringType
    {
        public long PORecurringTypeId { get; set; }

        public string PORecurringTypeName { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

    }
}
