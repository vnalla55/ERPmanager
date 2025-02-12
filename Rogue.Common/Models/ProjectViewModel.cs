using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectViewModel
    {
        public Guid ProjectId { get; set; }

        public string ProjectNumber { get; set; }

        public string ProjectName { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> LeaseLocationId { get; set; }
        public List<Guid> SupervisorIds { get; set; }
        public Nullable<Guid> CustomerRepresentativeId { get; set; }

        //public Guid EmployeeTitleId { get; set; }
        public List<Guid> EmployeeTitleId { get; set; }

        public bool IsMarkupRate { get; set; }

        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string StreetAddress { get; set; }

        public string AepartmentNoOrSiteNo { get; set; }

        public string FaxNo { get; set; }

        //public string CityName { get; set; }

        //public string StateName { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }

        public string ZipCode { get; set; }

        public string ContactPersonName { get; set; }

        public string ContactPersonFaxNumber { get; set; }

        public string ContactPersonEmail { get; set; }

        public string ContactPersonPhoneNumer { get; set; }

        public Nullable<DateTime> StartDate { get; set; }

        public Nullable<DateTime> TargetCompleteDate { get; set; }

        public Decimal ProfitMarginPercentage { get; set; }

        public Decimal TaxRatePercentage { get; set; }

        public Decimal OverHeadRatePercentage { get; set; }

        public Decimal BondRatePercentage { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Nullable<DateTime> CustomerReceiveDate { get; set; }

        public int CustomerApprovedSatus { get; set; }

        public string CustomerRejectReason { get; set; }

        public string CustomerQuoteApproverName { get; set; }

        public Nullable<Guid> JobClassTypeId { get; set; }

        public Nullable<long> BranchLocationId { get; set; }


        public List<SelectListItem> ListOfEmployee { get; set; }

        public List<string> Employees { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }

        public List<SelectListItem> ListOfLeaseLocation { get; set; }

        public List<SelectListItem> ListOfCustomerRepresentative { get; set; }

        public List<SelectListItem> ListOfSupervisor { get; set; }

        public List<SelectListItem> ListOfEmployeeTitle { get; set; }

        public List<ProjectHistoryViewModel> ProjectHistoryViewModels { get; set; }

        public List<ProjectEmployeeMappingViewModel> ProjectEmployeeMappingViewModels { get; set; }
        public List<SelectListItem> ListOfState { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }

        public List<SelectListItem> ListOfJobClassType { get; set; }
        public List<SelectListItem> ListOfBranchLocation { get; set; }



        public Nullable<int> CustomerSalesTaxTypeId { get; set; }
        public Nullable<Guid> CustomTaxRatesId { get; set; }
        public List<SelectListItem> ListOfCustomTaxRates { get; set; }
        public decimal TaxPercentage { get; set; }
        public string TaxApplicable { get; set; }
        public ProjectViewModel()
        {
            ProjectHistoryViewModels = new List<ProjectHistoryViewModel>();
            ProjectEmployeeMappingViewModels = new List<ProjectEmployeeMappingViewModel>();
            ListOfEmployee = new List<SelectListItem>();
            ListOfLeaseLocation = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfCustomerRepresentative = new List<SelectListItem>();
            ListOfEmployeeTitle = new List<SelectListItem>();
            Employees = new List<string>();
            ListOfState = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
            ListOfJobClassType = new List<SelectListItem>();
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfCustomTaxRates = new List<SelectListItem>();
        }

    }
}
