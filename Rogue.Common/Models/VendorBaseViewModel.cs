using System;

namespace Rogue.Common.Models
{
    /// <summary>
    /// Vendor Portal Base View Model   
    /// </summary>
    public class VendorBaseViewModel
    {
        public long CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<long> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
