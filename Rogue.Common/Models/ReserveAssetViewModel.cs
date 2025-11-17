using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class ReserveAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds field is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        [Required(ErrorMessage = "ReserveBeginsDate field is required.")]
        public DateTime ReserveBeginsDate { get; set; }

        [Required(ErrorMessage = "ReserveTypeId field is required.")]
        public int ReserveTypeId { get; set; }

        [Required(ErrorMessage = "IsReserveForCustomer field is required.")]
        public bool IsReserveForCustomer { get; set; }

        public Nullable<Guid> CustomerRepresentativeId { get; set; }
        public Nullable<Guid> CustomerLocationId { get; set; }
        public Nullable<Guid> EmployeeId { get; set; }
        public Nullable<Guid> AssetLocationId { get; set; }

        [Required(ErrorMessage = "ReserveEndsDate field is required.")]
        public DateTime ReserveEndsDate { get; set; }
        public string Notes { get; set; }



        #region For Drop Down list
        public List<SelectListItem> ReserveTypeList { get; set; }
        public List<SelectListItem> CustomerRepresentativeList { get; set; }
        public List<SelectListItem> CustomerLocationList { get; set; }
        public List<SelectListItem> EmployeeList { get; set; }
        public List<SelectListItem> AssetLocationList { get; set; }
        #endregion


        public ReserveAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
            ReserveTypeList = new List<SelectListItem>();
            CustomerRepresentativeList = new List<SelectListItem>();
            CustomerLocationList = new List<SelectListItem>();
            EmployeeList = new List<SelectListItem>();
            AssetLocationList = new List<SelectListItem>();
        }
    }
}
