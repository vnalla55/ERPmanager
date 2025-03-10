using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class AssignAsset
    {
        [Key]
        public Guid Id { get; set; }
        public string AssignAssetNo { get; set; }

        public Nullable<Guid> PurchaseOrderId { get; set; }

        public Guid ItemCodeId { get; set; }
        public Guid ItemId { get; set; }

        public string Make { get; set; }

        public string Model { get; set; }

        public Nullable<DateTime> PlacedInServiceDate { get; set; }

        public string SerialOrVin { get; set; }

        public string Warranty { get; set; }

        public Nullable<Guid> DepartmentId { get; set; }

        public Nullable<Guid> AssignmentTypeId { get; set; }

        public string IsBillableAsset { get; set; }

        public Nullable<Guid> SupervisorId { get; set; }

        public int SelectedItemCount { get; set; }

        public Guid CreatedBy { get; set; }
        public bool IsAssetLocation { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<DateTime> ReceiveDate { get; set; }

        public Nullable<long> PurchaseOrderDetailId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        public string PurchasedFrom { get; set; }

        public Nullable<long> BranchLocationId { get; set; }

        public Nullable<Guid> AssetCategoryId { get; set; }

        public Nullable<Guid> AssetLocationId { get; set; }

        public int AssetEventAndStatusId { get; set; }

        public Nullable<Guid> ParentAssetId { get; set; }

        public bool IsTransactAsWhole { get; set; }
        public Nullable<Guid> MergedBy { get; set; }

        public Nullable<DateTime> MergedDate { get; set; }

        public bool IsDeleted { get; set; }

        public Nullable<DateTime> PurchaseDate { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
    }
}
