using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class JobTicketEmployeeDetailViewModel
    {
        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        [Required(ErrorMessage = "EmployeeId is required.")]
        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public Nullable<Guid> EmployeeTitleId { get; set; }
        public Nullable<Guid> EmployeeItemId { get; set; }
        //public string EmployeeItemName { get; set; }
        public Nullable<Guid> PerDiemRequestId { get; set; }
        public string PerDiemName { get; set; }
        public string Starttime { get; set; }
        public string Endtime { get; set; }
        public string EmployeeTitleName { get; set; }

        public decimal Hours { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }

        public string ChargesTypeName { get; set; }

        public decimal Rate { get; set; }

        public bool IsTaxApply { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal Amount { get; set; }

        public string Note { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public Nullable<Guid> RefId { get; set; }
        public bool IsPrediem { get; set; }
        public string JobClassType { get; set; }
        public string UOMType { get; set; }
        public bool IsProjectMarkup { get; set; }
        public bool IsOverTime { get; set; }
        public decimal TotalHours { get; set; }
        public Nullable<decimal> NoOfHoursDay { get; set; }
        public decimal UsedHours { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }

        public List<SelectListItem> ListOfEmployeeTitle { get; set; }

        public List<SelectListItem> ListOfEmployeeChargesType { get; set; }

        public Nullable<Guid> MileageRequestId { get; set; }

        public string MileageSettingName { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }

        public JobTicketEmployeeDetailViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfEmployeeTitle = new List<SelectListItem>();
            ListOfEmployeeChargesType = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();

        }
    }

    public class EmployeePrediemResponseModel
    {
        public List<SelectListItem> ListOfEmployeePreDiem { get; set; }
        public List<SelectListItem> ListOfMileageRequest { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }
        public Nullable<Guid> EmployeeTitleId { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public decimal TotalHours { get; set; }
        public decimal UsedHours { get; set; }
        public Nullable<decimal> NoOfHoursDay { get; set; }
        public bool IsProjectMarkup { get; set; }
        public bool IsEmpPayroll{ get; set; }
        public EmployeePrediemResponseModel()
        {
            ListOfEmployeePreDiem = new List<SelectListItem>();
            ListOfMileageRequest = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
        }
    }

    public class EmployeeTitleUOM
    {
        public bool IsProjectMarkup { get; set; }
        public List<SelectListItem> ListOfEmployeeChargesType { get; set; }
        public EmployeeTitleUOM()
        {
            ListOfEmployeeChargesType = new List<SelectListItem>();
        }
    }
}
