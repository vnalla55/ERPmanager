using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectContractEmployeeDetailViewModel
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid ProjectBidItemDetailId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeTitleName { get; set; }
        public int Hours { get; set; }
        public Nullable<Guid> EmployeeTitleId { get; set; }
        public Nullable<Guid> UOMForCustomerAndVendorId { get; set; }
        public string RateTypeName { get; set; }
        public decimal RawUnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal ExtraMarkupPercentage { get; set; }
        public decimal AdditionalMarkupPercentage { get; set; }
        //public string AdditionalMarkup { get; set; }
        public decimal TotalPrice { get; set; }
        public Nullable<Guid> RefId { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }

        public List<SelectListItem> ListOfEmployeeTitle { get; set; }
        public List<SelectListItem> ListOfRateType { get; set; }
        public bool IsRateFromMarkup { get; set; }

        public ProjectContractEmployeeDetailViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfRateType = new List<SelectListItem>();
        }

    }
}
