using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketContractEmployeeViewModel
    {
        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public Nullable<Guid> EmployeeTitleId { get; set; }

        public string EmployeeTitleName { get; set; }

        public int Hours { get; set; }

        public long EmployeeChargesTypeId { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }

        public string ChargesTypeName { get; set; }

        public decimal Rate { get; set; }

        public bool IsTaxApply { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal Amount { get; set; }

        public string Note { get; set; }
        public Nullable<Guid> RefId { get; set; }
        public List<SelectListItem> ListOfContractEmployee { get; set; }

        public List<SelectListItem> ListOfEmployeeTitle { get; set; }

        public List<SelectListItem> ListOfEmployeeChargesType { get; set; }


        public JobTicketContractEmployeeViewModel()
        {
            ListOfContractEmployee = new List<SelectListItem>();
            ListOfEmployeeChargesType = new List<SelectListItem>();
            ListOfEmployeeTitle = new List<SelectListItem>();
        }


    }
}
