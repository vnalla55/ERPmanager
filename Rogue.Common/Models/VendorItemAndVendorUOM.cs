using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorItemAndVendorUOM
    {
        public List<SelectListItem> ListOfItem { get; set; }

        public List<SelectListItem> ListOfVendorUOM { get; set; }

        public VendorItemAndVendorUOM()
        {
            ListOfItem = new List<SelectListItem>();
            ListOfVendorUOM = new List<SelectListItem>();
        }

    }
}
