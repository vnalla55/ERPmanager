using Rogue.Common.Enums;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class InvoiceTrackerListViewModel
    {
        public Guid InvoiceId { get; set; }

        public DateTime ServiceDate { get; set; }

        public int InvoiceNo { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime InvoiceDate { get; set; }

        public Nullable<DateTime> OpenTicketDate { get; set; }

        public Nullable<DateTime> OpenInvoiceDate { get; set; }

        public Nullable<DateTime> DueDate { get; set; }

        public int PaidStatus { get; set; }

        public Nullable<DateTime> PaymentDate { get; set; }

        public string CustomerName { get; set; }

        public List<string> CustomerForemanName { get; set; }

        public string CustomerForemanNames
        {
            get
            {
                if (CustomerForemanName != null)
                    return string.Join(",", CustomerForemanName);
                else
                    return string.Empty;
            }
        }

        public string PaidStatusText
        {
            get
            {
                if (PaidStatus == (int)PaidStatusEnum.Paid)
                    return "Paid";
                else if (PaidStatus == (int)PaidStatusEnum.Unpaid)
                    return "Unpaid";
                else
                    return "";
            }
        }

        public string StrPaymentDate
        {
            get
            {
                if (PaymentDate != null)
                    return PaymentDate.Value.ToString("MM-dd-yyyy");
                else
                    return string.Empty;
            }
        }
        public DateTime CreatedDate { get; set; }
    }

    public class InvoiceTrackerListViewModelData
    {
        public List<InvoiceTrackerListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
