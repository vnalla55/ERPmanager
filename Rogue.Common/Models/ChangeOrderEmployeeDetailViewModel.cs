using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ChangeOrderEmployeeDetailViewModel
    {
        public Guid Id { get; set; }
        public Guid ChangeOrderRequestId { get; set; }
        public Guid EmployeeId { get; set; }
        public decimal Hours { get; set; }
        public decimal TotalCost { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal AdditionalMarkupPercentage { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal RawUnitCost { get; set; }
        public decimal ExtraMarkupPercentage { get; set; }
        public Nullable<Guid> UOMforCustomerAndVendorId { get; set; }
        public Nullable<Guid> EmployeeTitleId { get; set; }
        public Nullable<Guid> RefId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public bool IsTaxApply { get; set; }
        public Nullable<decimal> TaxAmount { get; set; }
        public decimal AdditionalCost { get; set; }
        public Nullable<Guid> PerDiemSettingId { get; set; }
        public decimal SubTotal { get; set; }
        public Nullable<Guid> ChangeOrderBidItemDetailId { get; set; }

        public Guid ProjectId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeTitleName { get; set; }
        public Nullable<Guid> UOMForCustomerAndVendorId { get; set; } //new Code
        public string RateTypeName { get; set; }
        public List<ProjectEmployeeCustomViewModel> ListOfEmployeeTitle { get; set; }
        public List<SelectListItem> ListOfRateType { get; set; }
        public bool IsRateFromMarkup { get; set; }
        public List<SelectListItem> ListOfEmployeeItemCode { get; set; }
        public string EmployeeItemName { get; set; }//Item Description
        public bool isPerDiemSetting { get; set; }
        public string TaxApplicable { get; set; }
        public string UOMType { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }
        public ChangeOrderEmployeeDetailViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfEmployeeTitle = new List<ProjectEmployeeCustomViewModel>();
            ListOfRateType = new List<SelectListItem>();
            ListOfEmployeeItemCode = new List<SelectListItem>();
        }
    }
}
