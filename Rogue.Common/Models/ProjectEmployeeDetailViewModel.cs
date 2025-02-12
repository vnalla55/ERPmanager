using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectEmployeeDetailViewModel
    {
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public Guid ProjectBidItemDetailId { get; set; }

        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeTitleName { get; set; }

        public decimal Hours { get; set; }

        public Nullable<Guid> UOMForCustomerAndVendorId { get; set; } //new Code
        public string RateTypeName { get; set; }

        public decimal RawUnitCost { get; set; }

        public decimal TotalCost { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal ExtraMarkupPercentage { get; set; }

        public decimal AdditionalMarkupPercentage { get; set; }

        //public string AdditionalMarkup { get; set; }

        public decimal TotalPrice { get; set; }
        public Guid? EmployeeTitleId { get; set; }
        public Nullable<Guid> RefId { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }
        //public List<SelectListItem> ListOfEmployeeTitle { get; set; }
        public List<ProjectEmployeeCustomViewModel> ListOfEmployeeTitle { get; set; }
        public List<SelectListItem> ListOfRateType { get; set; }
        public bool IsRateFromMarkup { get; set; }
        public List<SelectListItem> ListOfEmployeeItemCode { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public string EmployeeItemName { get; set; }//Item Description
        public bool IsTaxApply { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal AdditionalCost { get; set; }
        public bool isPerDiemSetting { get; set; }
        public decimal SubTotal { get; set; }
        public string TaxApplicable { get; set; }
        public string UOMType { get; set; }
        public ProjectEmployeeDetailViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            //ListOfEmployeeTitle = new List<SelectListItem>();
            ListOfEmployeeTitle = new List<ProjectEmployeeCustomViewModel>();
            ListOfRateType = new List<SelectListItem>();
            ListOfEmployeeItemCode = new List<SelectListItem>();
        }

    }

    public class ProjectEmployeeCustomViewModel
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public bool IsPerDiemSetting { get; set; }
    }

}
