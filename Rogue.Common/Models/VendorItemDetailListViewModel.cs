using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;

namespace Rogue.Common.Models
{
    public class VendorItemDetailListViewModel
    {
        public long PriceCostInfoId { get; set; }

        public decimal Price { get; set; }

        public string UnitOfMeasureName { get; set; }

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

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
    }

    public class VendorItemTaxDetailListViewModel
    {
        public Guid Id { get; set; }

        public string TaxName { get; set; } //Disply Purpose

        public decimal TaxRatePercentage { get; set; }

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

        public string RejectReason { get; set; }

    }
}
