using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BaseUnitOfMeasureMaster
    {
        [Key]
        public Guid BaseUnitOfMeasureId { get; set; }

        public Guid MeasureTypeId { get; set; }
        public bool IsSystemRecord { get; set; }
        public string BaseUnitName { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
