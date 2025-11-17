using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ItemTaxRatesDetailViewModel
    {
        public Guid Id { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public long VendorId { get; set; }

        public string VendorName { get; set; } //Disply Purpose

        public Guid TaxId { get; set; }

        public string TaxName { get; set; } //Disply Purpose

        public decimal TaxRatePercentage { get; set; }

        public int ApprovedStatus { get; set; }
        public int VendorTextEditedRecordNotShowed { get; set; }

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
        public int AddEditAction { get; set; }

        public List<SelectListItem> ListOfVendor { get; set; }

        public List<SelectListItem> ListOfTax { get; set; }

        public Guid UniqueId { get; set; }

        public ItemTaxRatesDetailViewModel()
        {
            ListOfVendor = new List<SelectListItem>();
            ListOfTax = new List<SelectListItem>();
        }

    }


}
