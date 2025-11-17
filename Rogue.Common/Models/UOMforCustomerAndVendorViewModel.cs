using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Rogue.Common.Models
{
    public class UOMforCustomerAndVendorViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public Guid MeasureTypeId { get; set; }

        //public string MeasureTypeName { get; set; }

        public Guid BaseUnitOfMeasureId { get; set; }

        //public string BaseUnitOfMeasureName { get; set; }

        //public Guid UnitOfMeasureId { get; set; }
        public string UnitOfMeasureName { get; set; }

        public decimal NoOfBaseUnitOfMeasure { get; set; }

        public int PriceListTypeId { get; set; }

        public Nullable<long> CustomerIdOrVendorId { get; set; }

        public List<long> CustomerIdOrVendorIds { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public List<SelectListItem> ListOfMeasureType { get; set; }

        public List<SelectListItem> ListOfBaseUnitOfMeasure { get; set; }

        //public List<SelectListItem> ListOfUnitOfMeasure { get; set; }

        public List<SelectListItem> ListOfPriceListType { get; set; }

        public List<SelectListItem> ListOfCustomerOrVendor { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }

        public UOMforCustomerAndVendorViewModel()
        {
            ListOfMeasureType = new List<SelectListItem>();
            ListOfBaseUnitOfMeasure = new List<SelectListItem>();
            //ListOfUnitOfMeasure = new List<SelectListItem>();
            ListOfPriceListType = new List<SelectListItem>();
            ListOfCustomerOrVendor = new List<SelectListItem>();
            CustomerIdOrVendorIds = new List<long>();
        }

    }


}
