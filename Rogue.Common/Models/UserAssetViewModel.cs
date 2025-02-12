using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class UserAssetViewModel
    {
        public Nullable<Guid> UserId { get; set; }

        public Nullable<Guid> PurchaseOrderId { get; set; }

        public Guid ItemCodeId { get; set; }

        public Guid AssetId { get; set; }
        public string AssignAssetNo { get; set; }
        public string AssetName { get; set; }

        public int Year { get; set; }

        public string Make { get; set; }

        public string Model { get; set; }

        public string SerialOrVin { get; set; }

        public int Quantity { get; set; }

        public decimal TotalCost { get; set; }
    }

    public class AddUserAssetViewModel
    {
        public Guid UserId { get; set; }
        public List<Guid> AssignAssetIds { get; set; }
    }
}
