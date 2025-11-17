using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class DisposeAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }
        public List<SelectListItem> CustomerList { get; set; }

        public List<SelectListItem> CustomerRepList { get; set; }
        public DisposeAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
            CustomerList = new List<SelectListItem>();
            CustomerRepList = new List<SelectListItem>();
        }

        [Required(ErrorMessage = "Disposed Date is required.")]
        public DateTime DisposedOn { get; set; }

        [Required(ErrorMessage = "CustomerId is required.")]
        public long CustomerId { get; set; }

        [Required(ErrorMessage = "CustomerRepId is required.")]
        public Guid CustomerRepId { get; set; }
    }
}
