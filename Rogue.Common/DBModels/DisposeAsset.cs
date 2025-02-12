using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class DisposeAsset
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public DateTime DisposedOn { get; set; }

        public long CustomerId { get; set; }

        public Guid CustomerRepId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
