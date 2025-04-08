using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketFleetDetailViewModel
    {
        public long Id { get; set; }

        public Guid JobTicketId { get; set; }
        public string POName { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public Guid RemovePurchaseOrderId { get; set; }
        public Guid FleetId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public string ItemCategory { get; set; }
        //public Guid AssignAssetId { get; set; }

        public string FleetName { get; set; }
        public long PurchaseOrderDetailId { get; set; }
        public decimal Hours { get; set; }
        public string RateTypeName { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal Rate { get; set; }
        public bool IsMarkUp { get; set; }
        public bool IsMarkUpDisable { get; set; }
        public bool IsTaxApply { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal Amount { get; set; }

        public string Note { get; set; }
        public Nullable<Guid> UOMforCustomerAndVendorId { get; set; }
        public string UOMforCustomerAndVendorName { get; set; }

        public Nullable<Guid> POUOMforCustomerAndVendorId { get; set; }
        public string POUOMforCustomerAndVendorName { get; set; }

        public List<EmployeesFleetListing> EmployeesFleetListing { get; set; }  //Old Code Not Used Currently

        public List<SelectListItem> ListOfEquipment { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }

        public List<SelectListItem> ListOfRateType { get; set; }

        public Nullable<Guid> RefId { get; set; }
        public bool IsPoRemove { get; set; }
        public bool IsRateFromMarkup { get; set; }
        public bool IsAsset { get; set; }
        public string JobClassType { get; set; }
        public string UOMType { get; set; }
        public decimal MarkUpAmount { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public List<SelectListItemCustome> ListOfFleetPurchaseOrder { get; set; }
        public JobTicketFleetDetailViewModel()
        {
            EmployeesFleetListing = new List<EmployeesFleetListing>();
            ListOfEquipment = new List<SelectListItem>();
            ListOfRateType = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfFleetPurchaseOrder = new List<SelectListItemCustome>();
        }
    }

    public class EmployeesFleetListing
    {
        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public long FleetId { get; set; }

        public string FleetName { get; set; }

        public string TruckNo { get; set; }

    }
}
