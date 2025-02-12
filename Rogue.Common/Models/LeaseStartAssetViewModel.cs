using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class LeaseStartAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        public DateTime LeaseBeginsDate { get; set; }

        public DateTime LeaseEndDate { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> CustomerRepresentativeId { get; set; }

        public Guid CustomerLocationId { get; set; } //Lease Location

        public List<SelectListItem> ListOfCustomer { get; set; }

        public List<SelectListItem> ListOfCustomerRepresentative { get; set; }

        public List<SelectListItem> ListOfCustomerLocation { get; set; }

        public string Notes { get; set; }

        public LeaseStartAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfCustomerRepresentative = new List<SelectListItem>();
            ListOfCustomerLocation = new List<SelectListItem>();
        }
    }
}
