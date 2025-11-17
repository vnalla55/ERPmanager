using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class CheckInAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public DateTime CheckInDate { get; set; }

        public string Notes { get; set; }

        public string CheckedInToEmployeeOrBranchLocation { get; set; }  //Disply Only

        public string EmployeeName { get; set; } //Disply Only

        public string BranchLocationName { get; set; } //Disply Only

        public string AssetLocationName { get; set; }   //Disply Only

        public bool IsCheckedOutToEmployee { get; set; }

        public Nullable<Guid> EmployeeId { get; set; }

        public Nullable<long> BranchLocationId { get; set; }

        public Guid AssetLocationId { get; set; }

        public List<SelectListItem> ListOfEmployee { get; set; }

        public List<SelectListItem> ListOfBranchLocation { get; set; }

        public List<SelectListItem> ListOfAssetLocation { get; set; }

        public CheckInAssetViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfAssetLocation = new List<SelectListItem>();
        }
    }
}
