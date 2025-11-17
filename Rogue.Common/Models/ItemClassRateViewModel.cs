using System;

namespace Rogue.Common.Models
{
    public class ItemClassRateViewModel
    {
        public Guid ItemClassRateId { get; set; }

        public Guid CustomerPriceSheetId { get; set; }

        public long ItemClassId { get; set; }

        public string ItemClassName { get; set; }

        public long ItemCategoryId { get; set; }

        public string ItemCategoryName { get; set; }

        public Guid ItemCodeId { get; set; }

        public string ItemDescription { get; set; }

        public Decimal HourlyRate { get; set; }

        public Decimal DailyRate { get; set; }

        public Decimal WeeklyRate { get; set; }

        public Decimal MonthlyRate { get; set; }

        public Decimal MilesRate { get; set; }

        public Decimal MarkUpPercentage { get; set; }

        public decimal Rate { get; set; }

        public bool IsTaxApply { get; set; }

        public decimal TaxAmount { get; set; }
        public string UOMType { get; set; }


    }
}
