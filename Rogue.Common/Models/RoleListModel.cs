using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class RoleListModel
    {
        public string SearchText { get; set; }

        public long RoleId { get; set; }

        public List<SelectListItem> listOfRole { get; set; }

    }
}
