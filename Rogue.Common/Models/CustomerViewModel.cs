using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Security.Policy;

namespace Rogue.Common.Models
{
    public class CustomerViewModel : BaseViewModel
    {
        public long CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string FaxNumber { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public Nullable<long> CityId { get; set; }

        public string State { get; set; }

        public Nullable<long> StateId { get; set; }

        public string Country { get; set; }

        public string County { get; set; }

        public Nullable<long> CountyId { get; set; }

        public string ZipCode { get; set; }

        public bool OvertimeRateEnabled { get; set; }

        public decimal OvertimeRate { get; set; }

        public int CustomerSalesTaxTypeId { get; set; }

        public Nullable<Guid> CustomTaxRatesId { get; set; }
        public string CustomTaxRate { get; set; }
        public Nullable<int> InvoiceFileTypeId { get; set; }

        public decimal TaxPercentage { get; set; } //Custom Tax Rate Percentage
        public bool IsShowUOMStartEndDateInInvoice { get; set; }
        public Nullable<Guid> PaymentCycleId { get; set; }
        public string PaymentCycle { get; set; }

        public List<SelectListItem> ListofStates { get; set; }

        public List<SelectListItem> ListOfCounty { get; set; }

        public List<SelectListItem> ListOfCity { get; set; }

        public List<SelectListItem> ListofCountries { get; set; }

        public List<SelectListItem> ListOfCustomTaxRates { get; set; }

        public List<CustomerHistoryViewModel> CustomerHistoryViewModels { get; set; }
        public List<SelectListItem> ListInvoiceFileType { get; set; }
        public List<SelectListItem> ListOfPaymentCycle { get; set; } //is now payment Terms



        public List<SelectListItem> ListOfBranches { get; set; } = new List<SelectListItem>();
        public List<long> BranchIds { get; set; }

        public List<string> BranchNameList { get; set; }
        public CustomerPriceSheetViewModel CustomerPriceSheetDetail { get; set; } = new CustomerPriceSheetViewModel();
        public AFENumberViewModelData AFENumber { get; set; } = new AFENumberViewModelData();
        public LeaseLocationViewModelData LeaseLocation { get; set; } = new LeaseLocationViewModelData();
        public CustomerForemanViewModelData CustomerForeman { get; set; } = new CustomerForemanViewModelData();

        public string BranchNames
        {
            get
            {
                if (BranchNameList != null)
                    return string.Join("#", BranchNameList);
                else
                    return string.Empty;
            }
        }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }


        public bool IsSubCustomer { get; set; }

        public Nullable<long> ParentCustomerId { get; set; }

        public List<CustomerSelectListItem> ListOfCustomer { get; set; }

        public string ParentCustomerName { get; set; }

        public List<CustomerAttachmentViewModel> Attachments { get; set; }

        public CustomerViewModel()
        {
            ListofStates = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
            ListofCountries = new List<SelectListItem>();
            CustomerHistoryViewModels = new List<CustomerHistoryViewModel>();
            ListOfCustomTaxRates = new List<SelectListItem>();
            ListInvoiceFileType = new List<SelectListItem>();
            ListOfPaymentCycle = new List<SelectListItem>();
            ListOfCustomer = new List<CustomerSelectListItem>();
            Attachments = new List<CustomerAttachmentViewModel>();


        }

    }

    public class CustomerAttachmentViewModel
    {
        public string AttachmentName { get; set; }
        public string AttachmentPath { get; set; }
        public DateTime AttachmentDate { get; set; }
        public Guid AttachmentId { get; set; }
        public long CustomerId { get; set; }
        public IFormFile Attachment { get; set; }
        public string ImageBase64 { get; set; }
        public string DisplayName { get; set; }



    }
    public class CustomerViewModelData
    {
        public List<CustomerViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class CustomerSelectListItem
    {
        public long Id { get; set; }
        public string CustomeName { get; set; }
        public long? ParentId { get; set; }
        public string ParentCustomerName { get; set; }
        public bool Selected { get; set; }
    }

    public class CustomerViewModelExcelViewModel
    {
        public long Id { get; set; }
        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
        public string Description { get; set; }

        public string Address { get; set; }

        public string City { get; set; }
        public string State { get; set; }
        public string County { get; set; }
        public string ZipCode { get; set; }

        public string OvertimeRateEnabled { get; set; }
        public Nullable<decimal> OvertimeRate { get; set; }

        public string CustomerSalesTaxType { get; set; }

        public string CustomTaxRates { get; set; }
        public string InvoiceFileType { get; set; }

        public Nullable<decimal> TaxPercentage { get; set; }
        public string IsShowUOMStartEndDateInInvoice { get; set; }
        public string PaymentCycle { get; set; }
        public string RejectReason { get; set; }
    }
    public class CustomerTreeViewModel
    {
        public long CustomerId { get; set; }
        public long? ParentCustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
