using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BaseUnitOfMeasureViewModel : BaseViewModel
    {
        public Guid BaseUnitOfMeasureId { get; set; }

        public Guid MeasureTypeId { get; set; }

        public string MeasureTypeName { get; set; } //Disply Only 

        public string BaseUnitName { get; set; }
        public bool IsSystemRecord { get; set; }

        public List<SelectListItem> ListOfUnitOfMeasureType { get; set; }

        public BaseUnitOfMeasureViewModel()
        {
            ListOfUnitOfMeasureType = new List<SelectListItem>();
        }
    }

    public class BaseUnitOfMeasureViewModelData
    {
        public List<BaseUnitOfMeasureViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
