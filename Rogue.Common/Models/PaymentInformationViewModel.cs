using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class PaymentInformationViewModel
    {
        public Guid VendorPaymentId { get; set; }
        public Guid PaymentInfoId { get; set; }
        public Guid InvoiceId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public DateTime PaymentDate { get; set; }
        public Nullable<Guid> PaymentMethodId { get; set; }
        public string PaymentMethod { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public string ConfirmationNo { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string ReferenceNumber { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public string BillNo { get; set; }
        public string PONo { get; set; }
        public string Note { get; set; }
        public long VendorId { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public List<SelectListItem> ListOfVendor { get; set; }

        public List<SelectListItem> ListOfPaymentMethod { get; set; }
        public List<VendorPaymentViewModel> VendorPayments { get; set; }

        public string InvoiceBillId { get; set; }


        public PaymentInformationViewModel()
        {
            ListOfVendor = new List<SelectListItem>();
            ListOfPaymentMethod = new List<SelectListItem>();
            VendorPayments = new List<VendorPaymentViewModel>();
        }
    }

    public class VendorPaymentViewModel
    {
        public Guid? VendorPaymentId { get; set; }
        public Guid? PaymentInfoId { get; set; }
        public Guid? InvoiceId { get; set; }
        public long? VendorId { get; set; }
        public string InvoiceNo { get; set; }
        public Nullable<Decimal> OpenAmount { get; set; }
        public Nullable<Decimal> AmountPaid { get; set; }
        public Nullable<Decimal> GrandTotal { get; set; }
        public Nullable<DateTime> InvoiceDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public Nullable<DateTime> PaymentDate { get; set; }
        public bool? InvoiceSelected { get; set; }

    }


    public class VendorPaymentViewModelViewModelData
    {
        public List<VendorPaymentViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class VendorPaymentBillComViewModel
    {
        public VendorPaymentBillComViewModel()
        {
            billPays = new List<VendorPaymentBillPays>();
        }
        public string vendorId { get; set; }
        public string processDate { get; set; }
        public string description { get; set; }
        public string syncReference { get; set; }
        public bool toPrintCheck { get; set; }
        public List<VendorPaymentBillPays> billPays { get; set; }
    }
    public class VendorPaymentBillPays
    {
        public string billId { get; set; }
        public decimal amount { get; set; }


    }

    public class VendorPaymentBillPay
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string billId { get; set; }
        public string name { get; set; }
        public string paymentStatus { get; set; }
        public decimal amount { get; set; }
        public string description { get; set; }
        public DateTime processDate { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string paymentType { get; set; }
        public string syncReference { get; set; }
        public bool toPrintCheck { get; set; }
        public string chartOfAccountId { get; set; }
        public string sentPayId { get; set; }
        public bool allowExport { get; set; }
    }

    public class VendorPaymentResponseData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public DateTime processDate { get; set; }
        public decimal amount { get; set; }
        public string status { get; set; }
        public string description { get; set; }
        public string txnNumber { get; set; }
        public string name { get; set; }
        public string vendorId { get; set; }
        public bool isOnline { get; set; }
        public bool fasterPayment { get; set; }
        public string paymentType { get; set; }
        public string deliveryTypeRequested { get; set; }
        public string chartOfAccountId { get; set; }
        public string syncReference { get; set; }
        public bool toPrintCheck { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string createdBy { get; set; }
        public string bankAccountId { get; set; }
        public string pt14CardId { get; set; }
        public bool? needAttnReviewed { get; set; }
        public bool? simpleBasicAutoCancel { get; set; }
        public string source { get; set; }
        public bool allowExport { get; set; }
        public decimal? localAmount { get; set; }
        public decimal? exchangeRate { get; set; }
        public string fundingCurrency { get; set; }
        public string paymentPurpose { get; set; }
        public string remittanceEmail { get; set; }
        public DateTime? requestedDeliveryDate { get; set; }
        public string pmtCurrencyInfoId { get; set; }
        public string cardAccountId { get; set; }
        public bool useAltPmtType { get; set; }
        public string creditAccountId { get; set; }
        public DateTime? fundsHeldDate { get; set; }
        public string moneyInId { get; set; }
        public string netReceivedPayId { get; set; }
        public bool? canIssueInstantVcard { get; set; }
        public bool holdDisbursement { get; set; }
        public string intlEPmtType { get; set; }
        public bool? canIssueDivvyVcard { get; set; }
        public bool? cancelRequestSubmitted { get; set; }
        public string fundingType { get; set; }
        public List<VendorPaymentBillPay> billPays { get; set; }
        public List<object> billCredits { get; set; }
        public List<object> voidRequests { get; set; }
        public decimal? apConvFee { get; set; }
    }

    public class VendorPaymentApiResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public VendorPaymentResponseData response_data { get; set; }
    }
}
