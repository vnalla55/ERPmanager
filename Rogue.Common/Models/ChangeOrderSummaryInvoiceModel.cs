using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{

    public class ChangeOrderSummaryInvoiceModelViewModelData
    {
        public ChangeOrderSummaryInvoiceModel FTSummaryInvoice { get; set; }
        public List<FieldTicketInvoiceModel> JobTicketDetail { get; set; }

        public CompanyDataViewModel CompanyDetail { get; set; }
    }



    // Project Summary Invoice Model

    public class ChangeOrderSummaryInvoiceModel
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
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public List<ChangeOrderInvItem> ListOfInvItem { get; set; }

        public ChangeOrderSummaryInvoiceModel()
        {
            ListOfInvItem = new List<ChangeOrderInvItem>();
        }

    }

    // Change Order Invoice Item
    public class ChangeOrderInvItem
    {
        public Nullable<Guid> BidId { get; set; }
        public DateTime Date { get; set; }
        public string Activity { get; set; }
        public string ItemName { get; set; }
        public string Description { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
    }
}
