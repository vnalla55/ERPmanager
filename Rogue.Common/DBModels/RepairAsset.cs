using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class RepairAsset
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public DateTime ScheduleOn { get; set; }

        public bool IsAssignedToEmp { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RepairCost { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime CompletedOn { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
