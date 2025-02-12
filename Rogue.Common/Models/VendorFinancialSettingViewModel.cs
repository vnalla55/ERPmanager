using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorFinancialSettingViewModel
    {
        public Guid Id { get; set; }

        public string PaymentCycleId { get; set; }

        public string UOMType { get; set; }

        public Nullable<Guid> UnitOfMeasureId { get; set; }

        public int NoOfUOM { get; set; }

        public List<SelectCustomeListItem> ListOfUOM { get; set; }

        public Guid UniqueId { get; set; }

        public VendorFinancialSettingViewModel()
        {
            ListOfUOM = new List<SelectCustomeListItem>();
        }
    }
}
