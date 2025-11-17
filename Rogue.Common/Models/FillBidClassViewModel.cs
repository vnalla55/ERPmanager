using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class FillBidClassViewModel
    {
        public List<SelectListItem> ListOfBidClass { get; set; }
        public Guid LeaseLocationId { get; set; }
    }

    public class FillChangeOrderViewModel
    {
        public List<SelectListItem> ListOfChangeOrder { get; set; }
        public Guid LeaseLocationId { get; set; }

        public FillChangeOrderViewModel()
        {
            ListOfChangeOrder = new List<SelectListItem>();
        }
    }
}
