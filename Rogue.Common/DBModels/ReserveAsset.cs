using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ReserveAsset
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public DateTime ReserveBeginsDate { get; set; }

        public int ReserveTypeId { get; set; }

        public bool IsReserveForCustomer { get; set; }

        public Nullable<Guid> CustomerRepresentativeId { get; set; }

        public Nullable<Guid> CustomerLocationId { get; set; }

        public Nullable<Guid> EmployeeId { get; set; }

        public Nullable<Guid> AssetLocationId { get; set; }

        public DateTime ReserveEndsDate { get; set; }

        public string Notes { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
