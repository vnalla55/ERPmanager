using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class TimeOffRequestDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Guid TimeOffRequestId { get; set; }

        public DateTime TimeOfDay { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public TimeSpan SubTotal { get; set; }
    }
}
