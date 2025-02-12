using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class UnitOfMeasureMaster
    {
        [Key]
        public Guid UnitOfMeasureId { get; set; }

        public Guid MeasureTypeId { get; set; }

        public Guid BaseUnitOfMeasureId { get; set; }

        public string UnitOfMeasureName { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
