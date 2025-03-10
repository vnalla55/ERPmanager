using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class ItemPriceCostInfoViewModel
    {


        public long PriceCostInfoId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public string ItemDescription { get; set; }

        public long VendorId { get; set; }

        public string VendorName { get; set; }  //Disply Only

        public Guid UnitOfMeasureId { get; set; }
        public Guid UOMforCustomerAndVendorId { get; set; }

        public string UnitOfMeasureName { get; set; } //Disply Only

        [Display(Prompt = "$ 0.0")]
        public decimal Price { get; set; }

        public int? ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
        public int PriceCostEditedRecordNotShowed { get; set; }
        public int AddEditAction { get; set; }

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

        public List<SelectListItem> ListOfVendor { get; set; }

        //public List<SelectListItem> ListOfUnitOfMeasure { get; set; }

        public List<SelectListItem> ListOfUOMForCustomerAndVendor { get; set; }

        public Guid UniqueId { get; set; }
        public Guid DataUId { get; set; }
        public string Status { get; set; }

        public Nullable<Guid> ItemId { get; set; }
        public ItemPriceCostInfoViewModel()
        {
            ListOfVendor = new List<SelectListItem>();
            //ListOfUnitOfMeasure = new List<SelectListItem>();
            ListOfUOMForCustomerAndVendor = new List<SelectListItem>();
        }
    }

    public class ItemPriceCostInfoViewModelData
    {
        public List<ItemPriceCostInfoViewModel> Data { get; set; }
        public int Total { get; set; }
    }


    public class ItemUOMFromVendorViewModel
    {
        public long PriceCostInfoId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public string ItemDescription { get; set; }

        public long VendorId { get; set; }

        public string VendorName { get; set; }  //Disply Only

        public Guid UOMforCustomerAndVendorId { get; set; }

        public string UnitOfMeasureName { get; set; } //Disply Only

        [Display(Prompt = "$ 0.0")]
        public decimal Price { get; set; }

        public int? ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
        public int PriceCostEditedRecordNotShowed { get; set; }
        public int AddEditAction { get; set; }

        public Guid UniqueId { get; set; }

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

        public List<SelectListItem> ListOfItem { get; set; }

        public List<SelectListItem> ListOfUOMForCustomerAndVendor { get; set; }

        public List<SelectListItem> ListOfStatus { get; set; }

        public ItemUOMFromVendorViewModel()
        {
            ListOfItem = new List<SelectListItem>();
            ListOfUOMForCustomerAndVendor = new List<SelectListItem>();
            ListOfStatus = new List<SelectListItem>();
        }

    }


    public class ItemPriceCostInfoSearchRequestViewModel
    {
        public SearchRequestModel SearchRequest { get; set; }
        public List<ItemPriceCostInfoViewModel> PriceCostInfoList { get; set; }
        public Guid ItemCodeId { get; set; }

    }


}
