using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ChangeOrderInvoiceViewModel :BaseViewModel
    {
        public Guid Id { get; set; }
        public Guid ChangeOrderId { get; set; }

        public long CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string CustomerEmail { get; set; }

        public Guid TermId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public DateTime DueDate { get; set; }

        public string BillingAddress { get; set; }

        public string Description { get; set; }

        public decimal SubTotal { get; set; }

        public decimal Tax { get; set; }

        public decimal Total { get; set; }

        public int DiscountType { get; set; }

        public decimal DiscountValue { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal GrandTotal { get; set; }
        public decimal RemainingTotal { get; set; }
        public decimal ChangeOrderAmounts { get; set; }
        public decimal ChangeOrderAmount { get; set; }
        public decimal ChangeOrderInvoiceAmount { get; set; }

        public decimal ChangeOrderRemainingAmount { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int Status { get; set; }

        public List<Guid> JobTicketIds { get; set; }
        public List<Guid> hdnJobTicketIds { get; set; }
        public int ChangeOrderInvoiceType { get; set; }
        public List<SelectListItem> ListOfJobTicketNo { get; set; } // Selected

        public List<SelectListItem> ListOfTerms { get; set; }
        public List<SelectListItem> ListOfDiscountType { get; set; }

        public List<ChangeOrderInvoiceDetailViewModel> ChangeOrderInvoiceDetailViewModels { get; set; }

        public ChangeOrderInvoiceViewModel()
        {
            ChangeOrderInvoiceDetailViewModels = new List<ChangeOrderInvoiceDetailViewModel>();
            ListOfJobTicketNo = new List<SelectListItem>();
            ListOfTerms = new List<SelectListItem>();
            ListOfDiscountType = new List<SelectListItem>();
        }
    }
}
