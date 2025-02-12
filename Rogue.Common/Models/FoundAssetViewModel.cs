using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class FoundAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        public FoundAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
        }
        [Required(ErrorMessage = "Found Date is required.")]
        public DateTime FoundDate { get; set; }

        public string Notes { get; set; }
    }
}
