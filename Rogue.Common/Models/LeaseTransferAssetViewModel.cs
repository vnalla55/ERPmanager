using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class LeaseTransferAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        public DateTime LeaseBeginsDate { get; set; }

        public DateTime LeaseEndDate { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> CustomerRepresentativeId { get; set; }

        public Nullable<Guid> CustomerLocationId { get; set; } //LeaseLocationId

        public Guid SupervisorId { get; set; }

        public string Notes { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }

        public List<SelectListItem> ListOfCustomerRepresentative { get; set; }  //Customer Foreman

        public List<SelectListItem> ListOfCustomerLocation { get; set; }  //Lease Location

        public List<SelectListItem> ListOfEmployee { get; set; }

        public LeaseTransferAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfCustomerRepresentative = new List<SelectListItem>();
            ListOfCustomerLocation = new List<SelectListItem>();
            ListOfEmployee = new List<SelectListItem>();
        }
    }
}
