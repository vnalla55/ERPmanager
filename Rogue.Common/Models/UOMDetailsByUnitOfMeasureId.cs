using System;

namespace Rogue.Common.Models
{
    public class UOMDetailsByUnitOfMeasureId
    {
        public Guid UnitOfMeasureId { get; set; }

        public string UnitOfMeasureName { get; set; }

        public Guid MeasureTypeId { get; set; }

        public string MeasureTypeName { get; set; }

        public Guid BaseUnitOfMeasureId { get; set; }

        public string BaseUnitName { get; set; }
    }
}
