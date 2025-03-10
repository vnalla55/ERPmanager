using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ConvertPOsItemsToAssetViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public long PurchaseOrderDetailId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }
        public Nullable<Guid> ItemId { get; set; }

        public long SrNo { get; set; }

        public decimal Qty { get; set; }

        public string ItemDescription { get; set; }

        public Nullable<DateTime> ReceiveDate { get; set; }

        public decimal Cost { get; set; }

        public string Year { get; set; }

        public string Make { get; set; }

        public string Model { get; set; }

        public string Warranty { get; set; }
    }

    public class ConvertPOsItemsToAssetViewModelData
    {
        public List<ConvertPOsItemsToAssetViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
