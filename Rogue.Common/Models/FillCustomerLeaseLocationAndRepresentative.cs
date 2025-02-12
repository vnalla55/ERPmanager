using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class FillCustomerLeaseLocationAndRepresentative
    {
        public List<SelectListItem> ListOfCustomerRepresentative { get; set; }

        public List<SelectListItem> ListOfCustomerLocation { get; set; }

        public FillCustomerLeaseLocationAndRepresentative()
        {
            ListOfCustomerRepresentative = new List<SelectListItem>();
            ListOfCustomerLocation = new List<SelectListItem>();
        }
    }
}
