using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;

namespace Rogue.Common.Models
{
    public class VendorItemPriceCostInfoDetailsViewModel
    {
        public long PriceCostInfoId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public string ItemDescription { get; set; }
        public string UnitOfMeasureName { get; set; } //Disply Only
        public decimal Price { get; set; }
        public int? ApprovedStatus { get; set; }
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
    }
}
