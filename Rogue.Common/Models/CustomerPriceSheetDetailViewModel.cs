using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class CustomerPriceSheetDetailViewModelData
    {
        public List<CustomerPriceSheetDetailViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class CustomerPriceSheetDetailViewModel
    {
        public Guid Id { get; set; }

        public Guid CustomerPriceSheetId { get; set; }

        public long CustomerId { get; set; }  //Add Mode Required
        public string CustomerName { get; set; }  //Add Mode Required
        public int AddEditAction { get; set; }

        public Nullable<long> ItemCategoryId { get; set; }

        public string ItemCategoryName { get; set; } //Disply only

        public Nullable<long> ItemClassId { get; set; }

        public string ItemClassName { get; set; } //Disply only

        public Nullable<Guid> ItemCodeId { get; set; }

        public string ItemCodeName { get; set; }  //Disply only

        public string ItemDescription { get; set; } //Disply only

        public Guid UOMForCustomerAndVendorId { get; set; }

        public string UnitOfMeasureName { get; set; }  //Disply only

        public decimal Price { get; set; }
        public decimal? NewPrice { get; set; }

        public string Taxable { get; set; }

        public bool IsDeleted { get; set; }

        public int ApprovedStatus { get; set; }
        public bool IsEmployeeCategory { get; set; }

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
        public Guid DataUId { get; set; }
        public string Status { get; set; }
        public int PriceCostEditedRecordNotShowed { get; set; }

        //public List<SelectListItem> ListOfItemCategory { get; set; }
        public List<CategorySelectListItem> ListOfItemCategory { get; set; }

        public List<SelectListItem> ListOfItemClass { get; set; }

        public List<ItemCodeSelectListData> ListOfItem { get; set; }

        public List<SelectListItem> ListOfUOMForCustomerAndVendor { get; set; }

        public List<SelectListItem> ListOfTaxable { get; set; }

        public List<SelectListItem> ListOfApprovedStatus { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }

        public Nullable<Guid> ItemId { get; set; }

        public CustomerPriceSheetDetailViewModel()
        {
            //ListOfItemCategory = new List<SelectListItem>();
            ListOfItemCategory = new List<CategorySelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfItem = new List<ItemCodeSelectListData>();
            ListOfUOMForCustomerAndVendor = new List<SelectListItem>();
            ListOfTaxable = new List<SelectListItem>();
            ListOfApprovedStatus = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
        }

    }


    public class CustomerPriceSheetDetailListViewModelData
    {
        public List<CustomerPriceSheetDetailListViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class CustomerPriceSheetDetailSearchRequest
    {
        public SearchRequestModel SearchRequest { get; set; }
        public List<CustomerPriceSheetDetailViewModel> CustomerPriceSheet { get; set; }
        public Guid ItemCodeId { get; set; }
    }
    public class CustomerPriceSheetDetailListViewModel
    {
        public Guid Id { get; set; }

        public Guid CustomerPriceSheetId { get; set; }

        public string ItemCategoryName { get; set; } //Exort /Import Excel only
        public string FullyQualifiedCategoryName { get; set; } //Disply only

        public string ItemClassName { get; set; } //Disply only
        public string ItemCode { get; set; } // added to display item code in customer price sheet detail
        public string ItemCodeName { get; set; }  //Disply only
        public Nullable<Guid> ItemCodeId { get; set; }  //Disply only

        public string ItemDescription { get; set; } //Disply only

        public string UnitOfMeasureName { get; set; }  //Disply only

        public decimal Price { get; set; }
        public decimal? NewPrice { get; set; }

        public string Taxable { get; set; }

        public bool IsDeleted { get; set; }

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
        public DateTime CreatedDate { get; set; }

        public Guid ItemId { get; set; }

        public string ItemName { get; set; }
    }
}
