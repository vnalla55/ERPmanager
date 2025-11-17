using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class CustomerInvoiceSummaryViewModel
    {
        public Guid InvoiceId { get; set; }
        public int PaymentStatus { get; set; }
        public string InvoicePdfUrl { get; set; }
        public decimal Balance { get; set; }
        public string InvoiceNo { get; set; }
        public decimal InvoiceAmount { get; set; }
        public DateTime DueDate { get; set; }
        public CompanyDataViewModel CompanyData { get; set; }
        public CustomerInvoiceSummaryViewModel()
        {
            CompanyData = new CompanyDataViewModel();
        }
    }
}
