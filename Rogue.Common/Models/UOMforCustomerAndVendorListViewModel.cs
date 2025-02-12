using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class UOMforCustomerAndVendorListViewModel
    {
        public Guid Id { get; set; }

        public Guid MeasureTypeId { get; set; }

        public string MeasureTypeName { get; set; }

        public Guid BaseUnitOfMeasureId { get; set; }

        public string BaseUnitName { get; set; }

        public Guid UnitOfMeasureId { get; set; }

        public string UnitOfMeasureName { get; set; }

        public decimal NoOfBaseUnitOfMeasure { get; set; }

        public int PriceListTypeId { get; set; }

        public string PriceListType { get; set; }

        public string CustomerOrVendorName { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; } = string.Empty;
    }

    public class UOMforCustomerAndVendorListViewModelData
    {
        public List<UOMforCustomerAndVendorListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
