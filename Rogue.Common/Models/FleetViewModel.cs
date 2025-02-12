using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class FleetViewModel : BaseViewModel
    {
        public long FleetId { get; set; }

        public string FleetName { get; set; }

        public Guid UserId { get; set; }

        public List<SelectListItem> ListOfEmployee { get; set; } // Supervisor

        public string EmployeeName { get; set; }

        public FleetViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
        }

    }
    public class FleetViewModelData
    {
        public List<FleetViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
