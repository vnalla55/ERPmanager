using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class POBranchBasedDropdownData
    {
        public List<SelectListItem> ListOfBillingType { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListOfSupervisor { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListOfCustomer { get; set; } = new List<SelectListItem>();
    }
}
