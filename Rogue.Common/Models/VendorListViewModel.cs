using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorListViewModel
    {
        public long Id { get; set; }

        public string VendorId { get; set; }

        public string VendorName { get; set; }
        public string Note { get; set; }
        public string CompanyName { get; set; }
        public string ContactName { get; set; }
        public string ContactEmail { get; set; }
        public string ContactWeb { get; set; }
        public string ContactPhone1 { get; set; }
        public string ContactPhone2 { get; set; }
        public string Fax { get; set; }
        public string AccountRef { get; set; }
        public string BillingAddress { get; set; }
        public string BillingState { get; set; }
        public string BillingCounty { get; set; }
        public string BillingCity { get; set; }
        public string BillingZipcode { get; set; }
        public string PhysicalAddress { get; set; }
        public string PhysicalCounty { get; set; }
        public string PhysicalZipcode { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentTerm { get; set; }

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

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public int Status { get; set; }

        public string LastUpdatedByName { get; set; }

        public string PhysicalAddressState { get; set; }

        public string PhysicalAddressCity { get; set; }

        public string PaymentCycleName { get; set; }

        public string PaymentTermNote { get; set; }

        public List<long> VendorTypeIds { get; set; }

        public List<string> VendorTypeNames { get; set; }
        public string VendorTypeClass { get; set; }

        public string ItemClassName
        {
            get
            {
                if (VendorTypeNames != null)
                    return string.Join(",", VendorTypeNames);
                else
                    return string.Empty;
            }
        }


    }

    public class VendorListViewModelData
    {
        public List<VendorListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
