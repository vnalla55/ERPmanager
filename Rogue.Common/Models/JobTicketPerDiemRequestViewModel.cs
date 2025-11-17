using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class JobTicketPerDiemRequestViewModel
    {
        public Guid Id { get; set; }
        public Guid JobTicketId { get; set; }

        [Required(ErrorMessage = "EmployeeId is required.")]
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Date { get; set; }
        public Guid PerDiemRequestId { get; set; }
        public string PerDiemName { get; set; }
        public decimal BillableRate { get; set; }
        public string UOM { get; set; }
        public decimal PayDiemRate { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }

        public List<SelectListItem> ListOfDate { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }

        public JobTicketPerDiemRequestViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfDate = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
        }
    }
}
