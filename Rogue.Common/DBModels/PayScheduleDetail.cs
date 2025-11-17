using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PayScheduleDetail
    {
        [Key]
        public Guid Id { get; set; }
        public Guid PayScheduleId { get; set; }
        public DateTime PayScheduleStartDate { get; set; }
        public DateTime PayScheduleEndDate { get; set; }
    }
}
