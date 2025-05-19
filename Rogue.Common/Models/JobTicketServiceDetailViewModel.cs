using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketServiceDetailViewModel
    {
        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid PurchaseOrderId { get; set; }
        public Guid RemovePurchaseOrderId { get; set; }
        public long PurchaseOrderDetailId { get; set; }
        public string POName { get; set; }
        public Guid ServiceId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }

        public string ServiceName { get; set; }
        public string ItemCategory { get; set; }

        public decimal Quantity { get; set; }
        public bool IsMarkUp { get; set; }

        public Nullable<Guid> UOMforCustomerAndVendorId { get; set; }
        public string UOMforCustomerAndVendorName { get; set; }
        public Nullable<Guid> POUOMforCustomerAndVendorId { get; set; }
        public string POUOMforCustomerAndVendorName { get; set; }

        public string RateTypeName { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Rate { get; set; }

        public bool IsTaxApply { get; set; }

        public decimal TaxAmount { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public decimal Amount { get; set; }

        public string Note { get; set; }
        public bool IsPoRemove { get; set; }
        public bool IsRateFromMarkup { get; set; }
        public bool IsAsset { get; set; }
        public string JobClassType { get; set; }
        public string UOMType { get; set; }

        public decimal MarkUpAmount { get; set; }
        public bool IsMarkUpDisable { get; set; }
        public int RequiredImageCount { get; set; } = 0;
        public int UploadedImageCount { get; set; } = 0;
        public int RemainingImageCount => Math.Max(RequiredImageCount - UploadedImageCount, 0);
        public int MinImageCount { get; set; }    // from the Item’s Min Required Image Count  
        public int MaxImageCount { get; set; }    // from the AFE or Purchase Order setting  
        public List<IFormFile> ImageFiles { get; set; }
        public List<ImageDto> ExistingImages { get; set; } = new List<ImageDto>();
        public List<string> DisplayNames { get; set; }
        public List<JobTicketDocumentsViewModel> UploadedImages { get; set; } = new List<JobTicketDocumentsViewModel>();

        public List<SelectListItem> ListOfService { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }

        public List<SelectListItem> ListOfEquipmentChargesType { get; set; }
        public List<SelectListItemCustome> ListOfServicePurchaseOrder { get; set; }

        public JobTicketServiceDetailViewModel()
        {
            ListOfService = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfEquipmentChargesType = new List<SelectListItem>();
            ListOfServicePurchaseOrder = new List<SelectListItemCustome>();
        }
    }

    public class JobTicketServiceDetailDTO
    {
        public long Id { get; set; }
        public Guid JobTicketId { get; set; }
        public Guid? ItemCodeId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public long PurchaseOrderDetailId { get; set; }
        public Guid ServiceId { get; set; }
        public string ServiceName { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public bool IsAsset { get; set; }

        public List<JobTicketDocumentsMetadata> UploadedImages { get; set; }
    }

    public class JobTicketDocumentsMetadata
    {
        public string DisplayName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public Guid? ItemCodeId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public long RowId { get; set; }
        // NO file
    }

    public class EffectiveImageCountDto
    {
        public int Required { get; set; }       // Final required = AFE override or Item default
        public int Uploaded { get; set; }       // Global uploaded count
        public int Remaining { get; set; }      // Remaining allowed
        public int MinRequired { get; set; }    // Always from ItemCode.RequiredImageCount

    }

}
