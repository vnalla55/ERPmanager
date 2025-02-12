using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.Models
{
    public class UnitOfMeasureMasterViewModel : BaseViewModel
    {
        [Key]
        public Guid UnitOfMeasureId { get; set; }

        public Guid MeasureTypeId { get; set; }

        public string MeasureTypeName { get; set; } //Disply only

        public Guid BaseUnitOfMeasureId { get; set; }

        public string BaseUnitOfMeasureName { get; set; } //Disply only

        public string UnitOfMeasureName { get; set; }

        public List<SelectListItem> ListOfMeasureType { get; set; }

        public List<SelectListItem> ListOfBaseUnitOfMeasure { get; set; }

        public UnitOfMeasureMasterViewModel()
        {
            ListOfMeasureType = new List<SelectListItem>();
            ListOfBaseUnitOfMeasure = new List<SelectListItem>();
        }
    }

    public class UnitOfMeasureMasterViewModelData
    {
        public List<UnitOfMeasureMasterViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
