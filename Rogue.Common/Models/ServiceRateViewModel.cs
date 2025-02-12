using System;

namespace Rogue.Common.Models
{
    public class ServiceRateViewModel
    {
        public Guid ServiceRateId { get; set; }

        public Guid CustomerPriceSheetId { get; set; }

        public Guid ServiceId { get; set; }

        public string ItemDescription { get; set; }

        public decimal HourlyRate { get; set; }

        public decimal DailyRate { get; set; }

        public decimal WeeklyRate { get; set; }

        public decimal MonthlyRate { get; set; }
    }
}
