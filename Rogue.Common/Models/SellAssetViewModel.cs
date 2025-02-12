using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class SellAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        public DateTime SaleDate { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> CustomerRepresentativeId { get; set; }

        public Decimal SaleAmount { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }

        public List<SelectListItem> ListOfCustomerRepresentative { get; set; }

        public SellAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfCustomerRepresentative = new List<SelectListItem>();
        }

    }
}
