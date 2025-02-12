using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class POInvoicePaymentInfoViewModel : BaseViewModel
    {
        public Guid PaymentInfoId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid InvoiceDetailId { get; set; }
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
        public List<SelectListItem> ListOfPaymentType { get; set; }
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
        public POInvoicePaymentInfoViewModel()
        {
            ListOfPaymentType = new List<SelectListItem>();
        }
    }

    public class POInvoicePaymentInfoViewModelData
    {
        public List<POInvoicePaymentInfoViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
