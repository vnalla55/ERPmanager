using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class HaulerViewModel
    {
        public Guid Id { get; set; }

        public string HaulerName { get; set; }

        public Nullable<long> VendorId { get; set; }


        public Nullable<Guid> CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
        public int Status { get; set; }

    }

    public class HaulerViewModelData
    {
        public List<HaulerViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
