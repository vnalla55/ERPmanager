using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class TimeSheetViewModel
    {
        public Guid PayScheduleId { get; set; }
        public Guid PayRollPeriodId { get; set; }
        public bool IsWithPay { get; set; }
        public List<SelectListItem> ListOfPayRollPeriod { get; set; }
        public DateTime Date { get; set; }
        public List<SelectListItem> ListOfUserType { get; set; }
        public int UserTypeId { get; set; }
        public TimeSheetViewModel()
        {
            ListOfPayRollPeriod = new List<SelectListItem>();
            ListOfUserType = new List<SelectListItem>();
        }
    }
}
