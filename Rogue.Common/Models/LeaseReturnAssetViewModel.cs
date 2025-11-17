using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class LeaseReturnAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        [Required(ErrorMessage = "Lease End Date is required.")]
        public DateTime LeaseEndDate { get; set; }

        public Nullable<long> BranchLocationId { get; set; }
        public Nullable<Guid> AssetLocationId { get; set; }
        public string Notes { get; set; }


        #region For Drop Down list
        public List<SelectListItem> BranchLocationList { get; set; }
        public List<SelectListItem> AssetLocationList { get; set; }
        #endregion


        public LeaseReturnAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
            BranchLocationList = new List<SelectListItem>();
            AssetLocationList = new List<SelectListItem>();
        }
    }
}
