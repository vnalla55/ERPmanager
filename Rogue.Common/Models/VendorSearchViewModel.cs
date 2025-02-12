using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorSearchViewModel
    {
        public string SearchText { get; set; }

        public List<SelectListItem> ListOfVendorType { get; set; }

        public List<VendorListViewModel> VendorListViewModels { get; set; }

    }
}
