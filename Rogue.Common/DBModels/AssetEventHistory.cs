using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class AssetEventHistory
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public int AssetEventAndStatusId { get; set; }

        public Nullable<Guid> SupervisorId { get; set; }

        public Nullable<Guid> AssetLocationId { get; set; }

        public Nullable<DateTime> DueDate { get; set; }

        public string Notes { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
