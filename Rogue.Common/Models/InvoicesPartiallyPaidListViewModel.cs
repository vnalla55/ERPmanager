using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class InvoicesPartiallyPaidListViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public Guid InvoiceId { get; set; }

        public string InvoiceNo { get; set; }

        public string PurchaseOrderNo { get; set; }

        public decimal InvoiceAmount { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string VendorName { get; set; }

        public DateTime DueDate { get; set; }

        public string Action { get; set; }
        public int InvoiceApprovedStatus { get; set; }
        public string InvoiceApprovedBy { get; set; }
        public string InvoiceRejectReason { get; set; }
        public int BillPaymentStatus { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }

        public decimal DueAmount
        {
            get
            {
                if (PaidAmount != null)
                    return this.InvoiceAmount - PaidAmount.Value;
                else return 0;
            }
        }
    }

    public class InvoicesPartiallyPaidListViewModelData
    {
        public int Total { get; set; }
        public List<InvoicesPartiallyPaidListViewModel> Data { get; set; }

        public InvoicesPartiallyPaidListViewModelData()
        {
            Data = new List<InvoicesPartiallyPaidListViewModel>();
        }
    }
}
