using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class CheckInAsset
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CheckOutAssetId { get; set; }

        public DateTime CheckInDate { get; set; }

        public bool IsCheckedOutToEmployee { get; set; }

        public Nullable<Guid> EmployeeId { get; set; }

        public Nullable<long> BranchLocationId { get; set; }

        public Guid AssetLocationId { get; set; }

        public string Notes { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
