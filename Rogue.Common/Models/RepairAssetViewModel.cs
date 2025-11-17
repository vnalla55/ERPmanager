using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class RepairAssetViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "AssignAssetIds is required.")]
        public List<Guid> AssignAssetIds { get; set; }

        public RepairAssetViewModel()
        {
            AssignAssetIds = new List<Guid>();
        }
        [Required(ErrorMessage = "Schedule Date is required.")]
        public DateTime ScheduleOn { get; set; }

        [Required(ErrorMessage = "IsAssignedToEmp is required.")]
        public bool IsAssignedToEmp { get; set; }

        [Required(ErrorMessage = "RepairCost is required.")]
        public decimal RepairCost { get; set; }

        [Required(ErrorMessage = "IsCompleted is required.")]
        public bool IsCompleted { get; set; }

        [Required(ErrorMessage = "Completed Date is required.")]
        public DateTime CompletedOn { get; set; }

    }
}
