using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Rogue.Common.Models
{
    public class AFENumberViewModel : BaseViewModel
    {
        public Guid AFENumberId { get; set; } = Guid.Empty;

        public string AFENumberOrAFEProperty { get; set; }

        public long CustomerId { get; set; }
        public long? SubCustomerId { get; set; }
        public string CustomerName { get; set; }
        public Nullable<Guid> BillingTypeId { get; set; }
        public Nullable<Guid> JobClassTypeId { get; set; }
        public List<string> LeaseLocationIds { get; set; }
        public bool HasSubCustomers { get; set; }
        public string LeaseLocationName { get; set; }

        public string Note { get; set; }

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
        public DateTime? ReceivedDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string ApprovedBy { get; set; }

        public string CreatedByName { get; set; }

        public string UpdatedByName { get; set; }

        public string RejectReason { get; set; } = string.Empty;

        public List<long> BranchIds { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<SelectListItem> ListOfSubCustomer { get; set; }
        public List<LeaseLocationServiceItemViewModel> LeaseLocationServiceItems { get; set; } = new List<LeaseLocationServiceItemViewModel>();
        public List<SelectListItem> ListOfleaselocations { get; set; }

        public List<SelectListItem> ListOfBranch { get; set; }
        public List<SelectListJTItemOption> ListOfJobClassType { get; set; }
        public List<SelectListItem> ListOfBillingType { get; set; }
        public string BranchNames { get; set; }
        public string LeaseLocationNames { get; set; }
        public string JobClassTypeName { get; set; }
        public string BillingTypeName { get; set; }
        public DateTime? UpdatedDate { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }
        public List<JobTicketWithDetailsViewModel> RelatedJobTickets { get; set; } = new List<JobTicketWithDetailsViewModel>();
        public List<ImageCountUpdateViewModel> ImageCounts { get; set; } = new List<ImageCountUpdateViewModel>();
        public bool MinimumRequiredImages { get; set; }
        public bool EnableServiceItems { get; set; }
        public int TotalItemsUploaded { get; set; }
        public int TotalItemsRequired { get; set; }
        public int ProjectTracker { get; set; }


        public AFENumberViewModel()
        {
            ListOfCustomer = new List<SelectListItem>();
            ListOfleaselocations = new List<SelectListItem>();
            ListOfBranch = new List<SelectListItem>();
            BranchIds = new List<long>();
            LeaseLocationIds = new List<string>();
        }
    }
    public class AFENumberViewModelTemp
    {
        public Guid AFENumberId { get; set; }
        public string AFENumberOrAFEProperty { get; set; }
        public long CustomerId { get; set; }
        public Guid? LeaseLocationId { get; set; }
        public long? SubCustomerId { get; set; }
        public string CustomerName { get; set; }
        public Guid? BillingTypeId { get; set; }
        public Guid? JobClassTypeId { get; set; }
        public string LeaseLocationIds { get; set; }
        public string LeaseLocationName { get; set; }
        public string LeaseLocationNames { get; set; }
        public string Note { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }
        public string RejectReason { get; set; }
        public bool MinimumRequiredImages { get; set; }
        public bool EnableServiceItems { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string BranchNames { get; set; }
        public string JobClassTypeName { get; set; }
        public string BillingTypeName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int TotalItemsUploaded { get; set; }
        public int TotalItemsRequired { get; set; }
        public int ProjectTracker { get; set; }

    }

    public class AFENumberViewModelData
    {
        public List<AFENumberViewModel> Data { get; set; }
        public int Total { get; set; }
    }


    public class CustomerBranchsLocationsModel
    {
        public List<SelectListItem> ListOfBranch { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListOfLeaseLocation { get; set; } = new List<SelectListItem>();

    }

    public class JobTicketWithDetailsViewModel
    {
        public Guid JobTicketId { get; set; }
        public string JobTicketNo { get; set; }
        public List<ServiceItemViewModel> ServiceItems { get; set; } = new List<ServiceItemViewModel>();
    }

    public class ServiceItemViewModel
    {
        public string Description { get; set; }
        public int? MinRequiredImageCount { get; set; }
        public Guid ItemCodeId { get; set; }

    }


    public class ImageCountUpdateViewModel
    {
        public Guid ItemCodeId { get; set; }
        public Guid LeaseLocationId { get; set; }
        public string ItemCodeName { get; set; }
        public int ImageCount { get; set; }
        public int? ItemsRequired { get; set; }
        public string Notes { get; set; }
        public decimal? CurrentItemsTotal { get; set; }
        public decimal? ProjectedItemsTotal { get; set; }
        public int? ItemsUploaded { get; set; }
        public int? ImagesUploaded { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class SaveManualImageRequest
    {
        [JsonProperty("afeNumberId")]
        public Guid AfeNumberId { get; set; }
        [JsonProperty("items")]
        public List<ImageCountUpdateViewModel> Items { get; set; }
        [JsonProperty("leaseLocationId")]
        public Guid LeaseLocationId { get; set; }
    }

    public class MinimumRequiredImagesUpdateModel
    {
        public bool MinimumRequiredImages { get; set; }
        public string AfeNumberId { get; set; }
    }
    public class DeleteAfeLineItem
    {
        public string afeNumber { get; set; }
        public string itemCodeId { get; set; }

    }
    public class LeaseLocationServiceItemViewModel
    {
        public Guid LeaseLocationId { get; set; }
        public string LeaseLocationName { get; set; }
        public List<ImageCountUpdateViewModel> ServiceItems { get; set; } = new List<ImageCountUpdateViewModel>();
    }
}
