using System;

namespace Rogue.Common.Models
{
    public class EmployeeTitlesRateViewModel
    {
        public Guid EmployeeTitleRateId { get; set; }

        public Guid CustomerPriceSheetId { get; set; }

        public Guid EmployeeTitleId { get; set; }

        public string EmployeeTitleName { get; set; }

        public decimal Rate { get; set; }
        public bool IsTaxApply { get; set; }

        public decimal TaxAmount { get; set; }
        public string UOMType { get; set; }

    }
}
