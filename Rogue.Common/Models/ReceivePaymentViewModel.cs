using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ReceivePaymentViewModelData
    {
        public string InvoiceNo { get; set; }
        public string CustomerName { get; set; }
        public Nullable<Guid> InvoiceId { get; set; }
        public long CustomerId { get; set; }
        public Nullable<Decimal> Balance { get; set; }
        public List<ReceivePaymentViewModel> ReceivePayments { get; set; }
        public ReceivePaymentViewModelData()
        {
            ReceivePayments = new List<ReceivePaymentViewModel>();
        }
    }
    public class ReceivePaymentViewModel : BaseViewModel
    {
        public Guid ReceivePaymentId { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }

        public string InvoiceNo { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> PaymentMethodId { get; set; }
        public Nullable<Guid> DepositAccountId { get; set; }

        public DateTime PaymentDate { get; set; }
        public string Note { get; set; }

        public string AFENumberOrRefNo { get; set; }

        public decimal Amount { get; set; }

        public Nullable<DateTime> DueDate { get; set; }

        public string ConfirmationNo { get; set; }
        public string PaymentMethodName { get; set; }
        public string CustomerName { get; set; }
        public Nullable<decimal> CustomerBalance { get; set; }
        public List<ReceivePaymentDetailViewModel> ReceivePaymentDetailViewModels { get; set; }
        public List<SelectListItem> ListOfCustomer { get; set; }

        public List<SelectListItem> ListOfPaymentMethod { get; set; }
        public List<GlCodeSelectListItem> ListDepositAccount { get; set; }

        public ReceivePaymentViewModel()
        {
            ListOfCustomer = new List<SelectListItem>();
            ListOfPaymentMethod = new List<SelectListItem>();
            ListDepositAccount = new List<GlCodeSelectListItem>();
            ReceivePaymentDetailViewModels = new List<ReceivePaymentDetailViewModel>();
        }

    }

    public class ReceivePaymentDetailViewModel
    {
        public long Id { get; set; }

        public Guid? ReceivePaymentId { get; set; }

        public Guid? InvoiceId { get; set; }
        public Nullable<DateTime> InvoiceDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public long CustomerId { get; set; }
        public string InvoiceNo { get; set; }
        public decimal? GrandTotal { get; set; }
        public decimal? OpenAmount { get; set; }

        public decimal? AmountPaid { get; set; }
        public bool? InvoiceSelected { get; set; }
        public Nullable<decimal> CustomerBalance { get; set; }
    }

    public class ReceivePaymentDetailViewModelData
    {
        public List<ReceivePaymentDetailViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
