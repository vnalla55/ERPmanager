using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class POsToAssetViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public string TransactionBranch { get; set; }

        public Nullable<DateTime> RequestDate { get; set; }

        public string LeaseLocationName { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string TranscationType { get; set; }

        public Guid ItemCodeId { get; set; }
        public Guid ItemId { get; set; }

        public string ItemDescription { get; set; }

        public string AssetType { get; set; }

        public string UnitOfMeasureName { get; set; }

        public decimal OriginalQuantity { get; set; }

        public decimal OpenQuantity { get; set; }

        public decimal OpenAmount { get; set; }

        public decimal OriginalAmount { get; set; }

    }

    public class POsToAssetViewModelData
    {
        public List<POsToAssetViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
