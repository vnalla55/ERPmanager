using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketCommonPOViewModel
    {
        public List<SelectListItem> ListOfPOs { get; set; }

        public List<SelectListItem> ListOfPOsChargesType { get; set; }

        public JobTicketCommonPOViewModel()
        {
            ListOfPOs = new List<SelectListItem>();
            ListOfPOsChargesType = new List<SelectListItem>();
        }
    }
}
