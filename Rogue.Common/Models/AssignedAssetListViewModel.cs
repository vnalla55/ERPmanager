using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AssignedAssetListViewModel
    {
        public Guid Id { get; set; }
        public Guid PurchaseOrderId { get; set; }

        public Guid ItemCodeId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string ItemDescription { get; set; }

        public string AssignAssetNo { get; set; }
        public string AssignmentType { get; set; }
        public string AssetCategory { get; set; }

        public Nullable<DateTime> ReceiveDate { get; set; }

        public Nullable<DateTime> PlacedInServiceDate { get; set; }

        public string DepartmentName { get; set; }

        public string AssignmentTypeName { get; set; }

        public string AssignedTo { get; set; }

        public int AssignedQty { get; set; }

        public string CurrentAdmin { get; set; }

        public string IsBillableAsset { get; set; }
    }

    public class AssignedAssetListViewModelData
    {
        public List<AssignedAssetListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
