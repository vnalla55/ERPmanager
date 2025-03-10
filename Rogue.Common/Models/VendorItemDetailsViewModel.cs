using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorItemDetailsViewModel
    {
        public Guid ItemCodeId { get; set; }

        public string ItemDescription { get; set; }

        public string ItemClassName { get; set; }

        public int ExpenseUnitCount { get; set; }

        public int ItemTaxesCount { get; set; }

        public string RentalUnitName { get; set; }

        public string PurchaseUnitName { get; set; }

        public string LeaseUnitName { get; set; }

        public string TaxAndAdditionalCharges { get; set; }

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

        public List<SelectListItem> ListOfItems { get; set; }
        public VendorItemDetailsViewModel()
        {
            ListOfItems = new List<SelectListItem>();
        }

    }

    public class NewVendorItemDetailsViewModel
    {
        public long PriceCostInfoId { get; set; }

        public long VendorId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public string ItemCodeName { get; set; }

        public string ItemDescription { get; set; }

        public string ItemCategoryName { get; set; }

        public string ItemClassName { get; set; }

        public string UnitOfMeasureName { get; set; }

        public Guid UOMId { get; set; }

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

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Guid UniqueId { get; set; }
    }


    public class NewVendorItemDetailsViewModelData
    {
        public List<NewVendorItemDetailsViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class BasicVendorInfoViewModel
    {
        public long Id { get; set; } //VendorId

        public string VendorName { get; set; }
    }

}
