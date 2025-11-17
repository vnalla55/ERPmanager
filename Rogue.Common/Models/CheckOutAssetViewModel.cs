using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class CheckOutAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public DateTime CheckOutDate { get; set; }

        public bool IsCheckedOutToEmployee { get; set; }

        public Nullable<Guid> EmployeeId { get; set; }

        public Nullable<long> BranchLocationId { get; set; }

        public Guid AssetLocationId { get; set; }

        public string Notes { get; set; }

        public List<SelectListItem> ListOfEmployee { get; set; }

        public List<SelectListItem> ListOfBranchLocation { get; set; }

        public List<SelectListItem> ListOfAssetLocation { get; set; }

        public CheckOutAssetViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfAssetLocation = new List<SelectListItem>();
        }

    }
}
