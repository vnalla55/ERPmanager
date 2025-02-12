using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class LostAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        public LostAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
        }
        [Required(ErrorMessage = "Lost Date is required.")]
        public DateTime LostDate { get; set; }

        public string Notes { get; set; }
    }
}
