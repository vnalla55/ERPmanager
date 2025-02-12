using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class BrokenAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        public BrokenAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
        }
        [Required(ErrorMessage = "Broken Date is required.")]
        public DateTime BrokenOn { get; set; }

        public string Notes { get; set; }
    }
}
