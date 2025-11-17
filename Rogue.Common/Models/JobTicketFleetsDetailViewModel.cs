using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketFleetsDetailViewModel
    {
        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid PurchaseOrderId { get; set; }
        public Guid RemovePurchaseOrderId { get; set; }
        public long PurchaseOrderDetailId { get; set; }

        public Nullable<Guid> EquipmentId { get; set; }

        public string EquipmentName { get; set; }

        public int Quantity { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; } //new Unit Column

        public string ChargesTypeName { get; set; }
        public bool IsMarkUp { get; set; }

        public decimal Rate { get; set; }

        public bool IsTaxApply { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal Amount { get; set; }

        public string Note { get; set; }
        public bool IsPoRemove { get; set; }
        public bool IsRateFromMarkup { get; set; }
        public List<SelectListItem> ListOfEquipment { get; set; }

        public List<SelectListItem> ListOfEquipmentChargesType { get; set; }

        public JobTicketFleetsDetailViewModel()
        {
            ListOfEquipment = new List<SelectListItem>();
            ListOfEquipmentChargesType = new List<SelectListItem>();
        }
    }
}
