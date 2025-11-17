using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ClockInClockOutModel : BaseViewModel
    {
        public long Id { get; set; }
        public DateTime JobDate { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string SupervisorName { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string BreakStartTime { get; set; }
        public string BreakEndTime { get; set; }
        public string Description { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }

        public ClockInClockOutModel()
        {
            ListOfEmployee = new List<SelectListItem>();
        }
    }

}
