using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PoToItemViewModel
    {
        public List<Guid> PurchaseOrderId { get; set; }
        public Guid JobTicketId { get; set; }
        public List<Guid> UsedItemIds { get; set; }
        public long JobTicketDetailId { get; set; }
        public long CustomerId { get; set; }
        //public Guid LeaseLocationId { get; set; }
        public Guid JobClassTypeId { get; set; }    // New Field
        public long BranchLocationId { get; set; }  // New Field
        public long? ItemClassId { get; set; }  // New Field
        public long? SubCustomerId { get; set; }
        public Guid ProjectId { get; set; }  // New Field
        public List<long> Categories { get; set; }
        public string AFENumber { get; set; }
        public Guid? LeaseLocationId { get; set; }
        public Guid? ItemCodeId { get; set; }

    }

    public class AssignAssetJobTicketResponseModel
    {
        public SelectListItem ItemList { get; set; }
        public List<SelectListItem> ListOfRateType { get; set; }
    }
}
