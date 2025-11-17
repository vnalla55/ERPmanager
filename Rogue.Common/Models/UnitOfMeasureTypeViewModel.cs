using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class UnitOfMeasureTypeViewModel : BaseViewModel
    {
        public Guid MeasureTypeId { get; set; }

        public string MeasureTypeName { get; set; }
        public bool IsSystemRecord { get; set; }
    }

    public class UnitOfMeasureTypeViewModelData
    {
        public List<UnitOfMeasureTypeViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
