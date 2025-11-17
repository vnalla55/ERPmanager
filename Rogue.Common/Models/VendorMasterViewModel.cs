using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorMasterViewModel
    {
        public long Id { get; set; }

        public string VendorID { get; set; }

        public string VendorName { get; set; }

        public string Note { get; set; }

        public string CompanyName { get; set; }

        public string ContactName { get; set; }

        public string Email { get; set; }

        public string VendorEmail { get; set; }

        public string Password { get; set; }

        public string Web { get; set; }

        public string Phone1 { get; set; }

        public string Phone2 { get; set; }

        public string Fax { get; set; }

        public string AccountReference { get; set; }

        public string BillingAddress { get; set; }

        public string BillingAddressCity { get; set; }

        public string BillingAddressState { get; set; }

        public string BillingAddressCountry { get; set; }

        public string BillingAddressZipCode { get; set; }

        public string PhysicalAddress { get; set; }

        public string PhysicalAddressCity { get; set; }

        public string PhysicalAddressState { get; set; }

        public string PhysicalAddressCountry { get; set; }

        public string PhysicalAddressZipCode { get; set; }

        public string BillingAddressCountyName { get; set; }

        public Nullable<Guid> PaymentCycleId { get; set; }

        public string PaymentTermNote { get; set; }

        public Nullable<Guid> PaymentById { get; set; }

        public Nullable<Guid> PaymentTypeId { get; set; }

        public Nullable<Guid> PaymentMethodId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public decimal TotalBalance { get; set; }

        public decimal PrePaymentBalance { get; set; }

        public List<SelectListItem> ListOfStatus { get; set; }

        public List<SelectListItem> ListOfBillingState { get; set; }

        public List<SelectListItem> ListOfBillingCounty { get; set; }

        public List<SelectListItem> ListOfBillingCity { get; set; }

        public List<SelectListItem> ListOfPhysicalState { get; set; }

        public List<SelectListItem> ListOfPhysicalCounty { get; set; }

        public List<SelectListItem> ListOfPhysicalCity { get; set; }

        public List<SelectListItem> ListOfCountry { get; set; }

        public List<SelectListItem> ListOfItemClass { get; set; }

        public List<SelectListItem> ListOfPaymentCycle { get; set; }

        public List<SelectListItem> ListOfPaymentMethod { get; set; }

        public List<SelectListItem> ListOfPaymentBy { get; set; }

        public List<SelectListItem> ListOfPaymentType { get; set; }

        public List<VendorHistoryViewModel> VendorHistoryViewModels { get; set; }

        public List<VendorContactsViewModel> VendorContactsViewModels { get; set; }

        public List<VendorItemDetailsViewModel> VendorItemDetailsViewModels { get; set; }

        public List<VendorItemPriceCostInfoDetailsViewModel> VendorItemPriceCostInfoDetailsViewModels { get; set; }
        public List<VendorItemTaxDetailsViewModel> VendorItemTaxDetailsViewModels { get; set; }

        public List<VendorDocumentsMappingViewModel> VendorDocumentsMappingViewModels { get; set; }

        public List<ItemPriceCostInfoViewModel> ItemPriceCostInfoViewModels { get; set; }

        public bool IsShowVendorPortal { get; set; }

        public List<string> VendorTypes { get; set; }
        public string StrVendorTypes { get; set; }

        public Nullable<long> BillingAddressCityId { get; set; }
        public Nullable<long> BillingAddressStateId { get; set; }
        public Nullable<long> BillingAddressCountyId { get; set; }
        public Nullable<long> PhysicalAddressCityId { get; set; }
        public Nullable<long> PhysicalAddressStateId { get; set; }
        public Nullable<long> PhysicalAddressCountyId { get; set; }

        public Nullable<bool> IsAddToHauler { get; set; }

        public string NewPaymentTerms { get; set; } // For Add Mode This will be added in to db
        public string PaymentTermSelectedOption { get; set; } // For Add Mode 
        public bool IsAccessVendorPannel { get; set; }

        public List<NewVendorItemDetailsViewModel> NewVendorItemDetailsViewModels { get; set; } //For Display Only

        public List<VendorPOInvoicesViewModelList> VendorPOInvoicesViewModelList { get; set; }

        public List<VendorFinancialSettingViewModel> VendorFinancialSettingViewModel { get; set; }

        public List<VendorFinancialSettingViewModel> DeletedVendorFinancialSettings { get; set; }

        public VendorMasterViewModel()
        {
            ListOfStatus = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfCountry = new List<SelectListItem>();
            ListOfPaymentCycle = new List<SelectListItem>();
            ListOfPaymentMethod = new List<SelectListItem>();
            ListOfPaymentBy = new List<SelectListItem>();
            ListOfPaymentType = new List<SelectListItem>();
            VendorHistoryViewModels = new List<VendorHistoryViewModel>();
            VendorContactsViewModels = new List<VendorContactsViewModel>();
            VendorItemDetailsViewModels = new List<VendorItemDetailsViewModel>();
            VendorItemPriceCostInfoDetailsViewModels = new List<VendorItemPriceCostInfoDetailsViewModel>();
            VendorItemTaxDetailsViewModels = new List<VendorItemTaxDetailsViewModel>();
            VendorDocumentsMappingViewModels = new List<VendorDocumentsMappingViewModel>();
            ItemPriceCostInfoViewModels = new List<ItemPriceCostInfoViewModel>();
            VendorTypes = new List<string>();
            ListOfBillingState = new List<SelectListItem>();
            ListOfBillingCounty = new List<SelectListItem>();
            ListOfBillingCity = new List<SelectListItem>();
            ListOfPhysicalState = new List<SelectListItem>();
            ListOfPhysicalCounty = new List<SelectListItem>();
            ListOfPhysicalCity = new List<SelectListItem>();
            NewVendorItemDetailsViewModels = new List<NewVendorItemDetailsViewModel>();
            VendorPOInvoicesViewModelList = new List<VendorPOInvoicesViewModelList>();
            VendorFinancialSettingViewModel = new List<VendorFinancialSettingViewModel>();
            DeletedVendorFinancialSettings = new List<VendorFinancialSettingViewModel>();
        }

    }
}
