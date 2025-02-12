using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{

    public class FieldTicketSummaryInvoiceModelViewModelData
    {
        public FieldTicketSummaryInvoiceModel FTSummaryInvoice { get; set; }
        public List<FieldTicketInvoiceModel> JobTicketDetail { get; set; }

        public CompanyDataViewModel CompanyDetail { get; set; }
    }

    public class FieldTicketSummaryInvoiceModel
    {
        public Guid Id { get; set; }
        public string CompanyName { get; set; }
        public string BillingAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string Terms { get; set; }
        public string OrderBy { get; set; }
        public string Lease { get; set; }
        public string AFENo { get; set; }
        public decimal InvTotal { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public List<InvItem> ListOfInvItem { get; set; }
        public string OrderByLableText { get; set; }
        public string LeaseLableText { get; set; }
        public string AFELableText { get; set; }

        public FieldTicketSummaryInvoiceModel()
        {
            ListOfInvItem = new List<InvItem>();
        }

    }

    public class InvItem
    {
        public Nullable<Guid> JTId { get; set; }
        public DateTime Date { get; set; }
        public string Activity { get; set; }
        public string ItemName { get; set; }
        public string Description { get; set; }
        public string UOMName { get; set; }
        public Nullable<DateTime> ServiceDate { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public bool IsBundleItem { get; set; }
        public Guid? ParentId { get; set; } 
    }
}
